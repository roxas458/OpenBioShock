#!/usr/bin/env python3
"""Basic IPA structure check; not a signing or device compatibility test."""
import plistlib
import struct
import sys
import zipfile

def verify(path):
    with zipfile.ZipFile(path) as z:
        names=z.namelist()
        if len(names)!=len(set(names)): raise ValueError("Duplicate IPA entries")
        info="Payload/OpenBioShock.app/Info.plist"
        plist=plistlib.loads(z.read(info))
        exe=plist["CFBundleExecutable"]
        if not isinstance(exe,str) or not exe or "/" in exe: raise ValueError("Invalid executable")
        with z.open("Payload/OpenBioShock.app/"+exe) as s: head=s.read(32)
        if len(head)<32 or head[:4]!=b"\xcf\xfa\xed\xfe" or struct.unpack_from("<I",head,4)[0]!=0x0100000c:
            raise ValueError("Expected thin ARM64 Mach-O executable")
        if "iPhoneOS" not in plist.get("CFBundleSupportedPlatforms",[]): raise ValueError("Expected device iOS, not simulator")
        if any(n.lower().endswith((".bsm",".bdc",".fsb",".bik",".ibf")) for n in names):
            raise ValueError("Unexpected loose retail assets")
        print("IPA structure OK; signing, AOT correctness and device execution not verified")

if __name__=="__main__": verify(sys.argv[1])
