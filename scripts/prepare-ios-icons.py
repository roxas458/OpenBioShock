#!/usr/bin/env python3
"""Generate original opaque preview icons in the isolated export snapshot.
No retail art, external dependencies or network access."""
import pathlib
import struct
import sys
import zlib

SIZES={
    "settings_58x58":58,"settings_87x87":87,"notification_40x40":40,
    "notification_60x60":60,"notification_76x76":76,"notification_114x114":114,
    "spotlight_80x80":80,"spotlight_120x120":120,"iphone_120x120":120,
    "iphone_180x180":180,"ipad_167x167":167,"ipad_152x152":152,
    "ios_128x128":128,"ios_192x192":192,"ios_136x136":136,
    "app_store_1024x1024":1024,
}

def chunk(kind,data):
    return struct.pack(">I",len(data))+kind+data+struct.pack(">I",zlib.crc32(kind+data)&0xffffffff)

def png(size):
    # RGB, deliberately no alpha. Original geometric brass arch on dark teal.
    rows=bytearray()
    for y in range(size):
        rows.append(0)
        py=(y+.5)/size
        for x in range(size):
            px=(x+.5)/size
            dx=px-.5
            dy=py-.39
            r2=dx*dx+dy*dy
            arch=py<.39 and .17**2<=r2<=.27**2
            pillars=.39<=py<=.73 and .17<=abs(dx)<=.27
            crossbar=.70<=py<=.76 and abs(dx)<=.27
            center=abs(dx)<=.025 and .32<=py<=.70
            border=.075<=px<=.925 and .075<=py<=.925 and (min(px,py,1-px,1-py)<.09)
            if arch or pillars or crossbar or center: rgb=(205,174,108)
            elif border: rgb=(104,96,66)
            else: rgb=(12,35+int(16*(1-py)),43+int(20*(1-py)))
            rows.extend(rgb)
    return b"\x89PNG\r\n\x1a\n"+chunk(b"IHDR",struct.pack(">IIBBBBB",size,size,8,2,0,0,0))+chunk(b"IDAT",zlib.compress(rows,9))+chunk(b"IEND",b"")

def prepare(game):
    dest=game/"ios-preview-icons"
    dest.mkdir(exist_ok=True)
    for size in set(SIZES.values()):
        (dest/f"icon-{size}.png").write_bytes(png(size))
    preset=game/"export_presets.cfg"
    text=preset.read_text()
    marker="[preset.3.options]"
    if text.count(marker)!=1: raise RuntimeError("iOS preset missing")
    if "\nicons/settings_58x58=" in text: raise RuntimeError("iOS icons already configured")
    values="\n".join(f'icons/{key}="res://ios-preview-icons/icon-{size}.png"' for key,size in SIZES.items())
    preset.write_text(text.replace(marker,marker+"\n\n"+values,1))
    project=game/"project.godot"
    text=project.read_text()
    if "\nconfig/icon=" not in text:
        text=text.replace("[application]","[application]\n\nconfig/icon=\"res://ios-preview-icons/icon-1024.png\"",1)
    project.write_text(text)
    print("Prepared",len(SIZES),"explicit iOS icon slots and an opaque app icon")

if __name__=="__main__":
    prepare(pathlib.Path(sys.argv[1]))
