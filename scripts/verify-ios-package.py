#!/usr/bin/env python3
"""Verify unsigned device IPA structure; no claim of signing or device execution."""
import plistlib
import struct
import sys
import zipfile

def check_macho(data):
    if len(data)<32 or data[:4]!=b"\xcf\xfa\xed\xfe": raise ValueError("Expected thin 64-bit Mach-O")
    cpu,_,filetype,ncmds,sizeofcmds=struct.unpack_from("<5I",data,4)
    if cpu!=0x0100000c or filetype!=2: raise ValueError("Expected ARM64 executable")
    if ncmds>4096 or sizeofcmds>8*1024*1024 or len(data)<32+sizeofcmds: raise ValueError("Invalid load commands")
    offset=32
    platforms=[]
    for _ in range(ncmds):
        if offset+8>32+sizeofcmds: raise ValueError("Truncated load command")
        cmd,size=struct.unpack_from("<II",data,offset)
        if size<8 or offset+size>32+sizeofcmds: raise ValueError("Invalid load command size")
        if cmd==0x32:
            if size<24: raise ValueError("Invalid LC_BUILD_VERSION")
            platforms.append(struct.unpack_from("<I",data,offset+8)[0])
        offset+=size
    if offset!=32+sizeofcmds or platforms!=[2]: raise ValueError("Expected device iOS LC_BUILD_VERSION")

def verify(path,version=None):
    with zipfile.ZipFile(path) as z:
        names=z.namelist()
        if len(names)!=len(set(names)): raise ValueError("Duplicate IPA entries")
        prefix="Payload/OpenBioShock.app/"
        plist=plistlib.loads(z.read(prefix+"Info.plist"))
        exe=plist["CFBundleExecutable"]
        if not isinstance(exe,str) or not exe or "/" in exe or "\\" in exe or exe in (".",".."): raise ValueError("Invalid executable")
        if plist.get("CFBundlePackageType")!="APPL": raise ValueError("Expected application bundle")
        if "iPhoneOS" not in plist.get("CFBundleSupportedPlatforms",[]): raise ValueError("Expected device iOS")
        if version and plist.get("CFBundleShortVersionString")!=version.split("-")[0]: raise ValueError("Bundle version mismatch")
        with z.open(prefix+exe) as s:
            header=s.read(32)
            if len(header)!=32: raise ValueError("Truncated Mach-O")
            size=struct.unpack_from("<I",header,20)[0]
            if size>8*1024*1024: raise ValueError("Excessive load commands")
            check_macho(header+s.read(size))
        if not any(n.startswith(prefix) and n.endswith(".pck") for n in names): raise ValueError("Missing Godot PCK")
        if any(n.lower().endswith((".bsm",".bdc",".fsb",".bik",".ibf")) for n in names): raise ValueError("Unexpected loose retail assets")
        print("IPA structure OK: ARM64 iOS executable, version and PCK. Signing, AOT correctness and device execution not verified.")

if __name__=="__main__": verify(sys.argv[1],sys.argv[2] if len(sys.argv)>2 else None)
