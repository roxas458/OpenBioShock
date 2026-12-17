// SPDX-License-Identifier: GPL-3.0-only
// Format and reference behavior derived from Deep Sea Runtime and OpenBioShock:
// src/DeepSea.Packages/UnrealPackage.cs, UnrealReader.cs, InstallPreflight.cs.
// Copyright and attribution retained in root AUTHORS.md and THIRD_PARTY.md.
#![forbid(unsafe_code)]

use std::io::{self, Read, Seek, SeekFrom};

pub const MAGIC: u32 = 0x9e2a83c1;
pub const FLAG_COMPRESSED: u32 = 0x0002_0000;
pub const CHUNK_SIZE: u64 = 32768;
const MAX_FILE: u64 = i32::MAX as u64;
const MAX_TABLE_ENTRIES: u32 = 1_000_000;
const MAX_TABLE_BYTES: u64 = 64 * 1024 * 1024;
const MAX_CHUNKS: u32 = 65536;

fn invalid(msg: &'static str) -> io::Error {
    io::Error::new(io::ErrorKind::InvalidData, msg)
}
fn unsupported(msg: &'static str) -> io::Error {
    io::Error::new(io::ErrorKind::Unsupported, msg)
}

fn u16le(b: &[u8], i: usize) -> u16 {
    u16::from_le_bytes([b[i], b[i+1]])
}
fn u32le(b: &[u8], i: usize) -> u32 {
    u32::from_le_bytes([b[i], b[i+1], b[i+2], b[i+3]])
}
fn positive(v: u32) -> io::Result<u32> {
    if v > i32::MAX as u32 { Err(invalid("negative signed package field")) } else { Ok(v) }
}
fn read_u32(r: &mut impl Read) -> io::Result<u32> {
    let mut b=[0;4]; r.read_exact(&mut b)?; Ok(u32::from_le_bytes(b))
}
fn read_i32(r: &mut impl Read) -> io::Result<i32> { Ok(read_u32(r)? as i32) }

/// UE1/2 signed compact index. Reject truncation and signed overflow.
pub fn compact_index(r: &mut impl Read) -> io::Result<i32> {
    let mut b=[0]; r.read_exact(&mut b)?;
    let negative=b[0]&0x80!=0;
    let mut magnitude=u64::from(b[0]&0x3f);
    let mut more=b[0]&0x40!=0;
    for shift in [6,13,20,27] {
        if !more { break; }
        r.read_exact(&mut b)?;
        magnitude |= u64::from(b[0]&0x7f)<<shift;
        more=b[0]&0x80!=0;
    }
    if more || magnitude>i32::MAX as u64 { return Err(invalid("compact index overflow")); }
    let value=magnitude as i32;
    Ok(if negative {-value} else {value})
}

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub struct Table { pub count: u32, pub offset: u32 }

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct Header {
    pub version: u16,
    pub licensee: u16,
    pub flags: u32,
    pub names: Table,
    pub imports: Table,
    pub exports: Table,
    pub physical_bytes: u64,
    pub header_end: u64,
    /// Exact for plain files; upper bound for compressed until final chunk is decoded.
    pub virtual_upper_bound: u64,
    pub chunks: u32,
}

impl Header {
    pub fn compressed(&self) -> bool { self.flags & FLAG_COMPRESSED != 0 }
}

fn table(count:u32, offset:u32)->io::Result<Table>{
    let count=positive(count)?;
    if count>MAX_TABLE_ENTRIES { return Err(invalid("table count exceeds safety limit")); }
    Ok(Table{count,offset:positive(offset)?})
}

pub fn inspect<R: Read+Seek>(r: &mut R) -> io::Result<Header> {
    let length=r.seek(SeekFrom::End(0))?;
    if !(64..=MAX_FILE).contains(&length) {return Err(invalid("package size outside supported range"));}
    r.seek(SeekFrom::Start(0))?;
    let mut b=[0;64];
    r.read_exact(&mut b)?;
    if u32le(&b,0)!=MAGIC {return Err(invalid("invalid Unreal package magic"));}
    let version=u16le(&b,4);
    let licensee=u16le(&b,6);
    if !matches!(version,141|142)||licensee!=56 {return Err(unsupported("not a supported BioShock original 141/56 or 142/56 package"));}
    let flags=u32le(&b,8);
    let names=table(u32le(&b,12),u32le(&b,16))?;
    let exports=table(u32le(&b,20),u32le(&b,24))?;
    let imports=table(u32le(&b,28),u32le(&b,32))?;
    let header_end=56+8*u64::from(positive(u32le(&b,52))?);
    if header_end>length {return Err(invalid("generation table exceeds package"));}
    let mut chunks=0;
    let mut limit=length;
    if flags&FLAG_COMPRESSED!=0 {
        r.seek(SeekFrom::Start(header_end))?;
        chunks=positive(read_u32(r)?)?;
        if chunks==0||chunks>MAX_CHUNKS {return Err(invalid("invalid chunk count"));}
        let end=header_end+4+4*u64::from(chunks);
        if end>length {return Err(invalid("truncated chunk directory"));}
        limit=header_end+CHUNK_SIZE*u64::from(chunks);
        if limit>MAX_FILE {return Err(invalid("virtual package exceeds supported range"));}
        // Validate every physical chunk, not just the final one. Keep memory bounded.
        let mut previous_end=end;
        for i in 0..chunks {
            r.seek(SeekFrom::Start(header_end+4+4*u64::from(i)))?;
            let offset=u64::from(positive(read_u32(r)?)?);
            if offset<previous_end||offset+4>length {return Err(invalid("overlapping or invalid chunk offset"));}
            r.seek(SeekFrom::Start(offset))?;
            let compressed=u64::from(positive(read_u32(r)?)?);
            if compressed==0||compressed>length-offset-4 {return Err(invalid("invalid compressed chunk length"));}
            previous_end=offset+4+compressed;
        }
    }
    // Same minimum encoded sizes as the C# preflight, without allocating from counts.
    for (t, minimum) in [(names,11u64),(imports,19),(exports,28)] {
        let start=u64::from(t.offset);
        if start>limit || (t.count>0 && start<header_end) ||
            u64::from(t.count)*minimum>limit-start {
            return Err(invalid("invalid package table bounds"));
        }
    }
    if names.count>0 && u64::from(names.offset)+u64::from(names.count)*11>u64::from(imports.offset)
        || imports.count>0 && u64::from(imports.offset)+u64::from(imports.count)*19>u64::from(exports.offset) {
        return Err(invalid("invalid package table order"));
    }
    Ok(Header{version,licensee,flags,names,imports,exports,physical_bytes:length,header_end,virtual_upper_bound:limit,chunks})
}

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct Import { pub class_package:String, pub class_name:String, pub outer:i32, pub name:String }
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct Export { pub class:i32, pub super_class:i32, pub outer:i32, pub name:String,
    pub flags:u32, pub flags2:u32, pub size:u32, pub offset:u32 }
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct Metadata { pub header:Header, pub names:Vec<String>, pub imports:Vec<Import>, pub exports:Vec<Export> }

fn reserve<T>(count:u32)->io::Result<Vec<T>>{
    let mut v=Vec::new();
    v.try_reserve_exact(count as usize).map_err(|_|invalid("table allocation refused"))?;
    Ok(v)
}
fn name(r:&mut impl Read)->io::Result<String>{
    let n=compact_index(r)?;
    if !(1..=4096).contains(&n) {return Err(invalid("invalid UTF-16 name length"));}
    let mut data=vec![0; n as usize*2];
    r.read_exact(&mut data)?;
    let words:Vec<u16>=data.chunks_exact(2).map(|p|u16::from_le_bytes([p[0],p[1]])).collect();
    if words.last()!=Some(&0){return Err(invalid("unterminated name"));}
    let s=String::from_utf16_lossy(&words);
    Ok(s.trim_end_matches('\0').to_owned())
}
fn fname(r:&mut impl Read,names:&[String])->io::Result<String>{
    let index=compact_index(r)?;
    let instance=read_i32(r)?;
    let base=names.get(index as usize).ok_or_else(||invalid("invalid FName index"))?;
    if instance<0{return Err(invalid("negative FName instance"));}
    Ok(if instance==0 {base.clone()} else {format!("{base}{}",instance-1)})
}
fn section<R:Read+Seek>(r:&mut R,start:u64,end:u64)->io::Result<io::Take<&mut R>>{
    let len=end.checked_sub(start).ok_or_else(||invalid("reversed table section"))?;
    if len>MAX_TABLE_BYTES {return Err(invalid("table section exceeds memory/read budget"));}
    r.seek(SeekFrom::Start(start))?;
    Ok(r.take(len))
}

/// Parse plain package metadata only. Compressed packages are recognized by inspect().
/// No payload execution, textures, game objects or renderer are initialized.
pub fn read_metadata<R:Read+Seek>(r:&mut R)->io::Result<Metadata>{
    let header=inspect(r)?;
    if header.compressed(){return Err(unsupported("compressed metadata requires a future zlib virtual reader"));}
    let mut names=reserve(header.names.count)?;
    if header.names.count>0 {
        let mut reader=section(r,header.names.offset.into(),header.imports.offset.into())?;
        for _ in 0..header.names.count{
            names.push(name(&mut reader)?);
            let mut flags=[0;8]; reader.read_exact(&mut flags)?;
        }
    }
    let mut imports=reserve(header.imports.count)?;
    if header.imports.count>0{
        let mut reader=section(r,header.imports.offset.into(),header.exports.offset.into())?;
        for _ in 0..header.imports.count{
            let class_package=fname(&mut reader,&names)?;
            let class_name=fname(&mut reader,&names)?;
            let outer=read_i32(&mut reader)?;
            let name=fname(&mut reader,&names)?;
            imports.push(Import{class_package,class_name,outer,name});
        }
    }
    let mut exports=reserve(header.exports.count)?;
    if header.exports.count>0{
        let start=u64::from(header.exports.offset);
        let budget=MAX_TABLE_BYTES.min(header.physical_bytes-start);
        let mut reader=section(r,start,start+budget)?;
        for _ in 0..header.exports.count{
            let class=compact_index(&mut reader)?;
            let super_class=compact_index(&mut reader)?;
            let outer=read_i32(&mut reader)?;
            let _unknown=read_i32(&mut reader)?;
            let name=fname(&mut reader,&names)?;
            let flags=read_u32(&mut reader)?;
            let flags2=read_u32(&mut reader)?;
            let size=positive(compact_index(&mut reader)? as u32)?;
            let offset=if size>0 {positive(compact_index(&mut reader)? as u32)?}else{0};
            let _unknown=read_i32(&mut reader)?;
            if u64::from(offset)+u64::from(size)>header.physical_bytes {
                return Err(invalid("export payload exceeds package"));
            }
            exports.push(Export{class,super_class,outer,name,flags,flags2,size,offset});
        }
    }
    Ok(Metadata{header,names,imports,exports})
}
