// SPDX-License-Identifier: GPL-3.0-only
use std::io::Cursor;
use obs_packages::{compact_index,inspect,read_metadata,MAGIC,FLAG_COMPRESSED};

fn set(b:&mut [u8],offset:usize,value:u32){b[offset..offset+4].copy_from_slice(&value.to_le_bytes());}
fn header(length:usize)->Vec<u8>{
    let mut b=vec![0;length];
    set(&mut b,0,MAGIC);
    b[4..6].copy_from_slice(&141u16.to_le_bytes());
    b[6..8].copy_from_slice(&56u16.to_le_bytes());
    b
}
fn plain()->Vec<u8>{
    let mut b=header(128);
    // Name "A" in two UTF-16 units, plus 8 flag bytes. One FName per field.
    set(&mut b,12,1);set(&mut b,16,64);
    set(&mut b,28,1);set(&mut b,32,77);
    set(&mut b,20,1);set(&mut b,24,96);
    b[64]=2;b[65]=65;
    // Import FNames reference index zero, instance zero; remaining data is zero.
    // Export has zero class/super, zero outer, one FName, zero flags/size, unknown.
    b
}
fn compressed()->Vec<u8>{
    let mut b=header(80);
    set(&mut b,8,FLAG_COMPRESSED);
    set(&mut b,56,1);set(&mut b,60,64);set(&mut b,64,12);
    b
}
#[test] fn compact_positive(){assert_eq!(compact_index(&mut Cursor::new([0x41,0x01])).unwrap(),65);}
#[test] fn compact_negative(){assert_eq!(compact_index(&mut Cursor::new([0xc1,0x01])).unwrap(),-65);}
#[test] fn compact_truncated(){assert!(compact_index(&mut Cursor::new([0x40])).is_err());}
#[test] fn compact_overflow(){assert!(compact_index(&mut Cursor::new([0x40,0xff,0xff,0xff,0xff])).is_err());}
#[test] fn header_version(){let h=inspect(&mut Cursor::new(plain())).unwrap();assert_eq!((h.version,h.licensee),(141,56));}
#[test] fn version_142(){let mut b=plain();b[4]=142;assert!(inspect(&mut Cursor::new(b)).is_ok());}
#[test] fn bad_magic(){let mut b=plain();b[0]=0;assert!(inspect(&mut Cursor::new(b)).is_err());}
#[test] fn bad_version(){let mut b=plain();b[4]=140;assert!(inspect(&mut Cursor::new(b)).is_err());}
#[test] fn bad_count(){let mut b=plain();set(&mut b,12,u32::MAX);assert!(inspect(&mut Cursor::new(b)).is_err());}
#[test] fn bad_offset(){let mut b=plain();set(&mut b,16,127);assert!(inspect(&mut Cursor::new(b)).is_err());}
#[test] fn bad_generation(){let mut b=plain();set(&mut b,52,100);assert!(inspect(&mut Cursor::new(b)).is_err());}
#[test] fn metadata(){let m=read_metadata(&mut Cursor::new(plain())).unwrap();assert_eq!(m.names,vec!["A"]);assert_eq!(m.imports[0].name,"A");assert_eq!(m.exports[0].name,"A");}
#[test] fn malformed_name(){let mut b=plain();b[64]=0;assert!(read_metadata(&mut Cursor::new(b)).is_err());}
#[test] fn malformed_reference(){let mut b=plain();b[77]=1;assert!(read_metadata(&mut Cursor::new(b)).is_err());}
#[test] fn compressed_header(){let h=inspect(&mut Cursor::new(compressed())).unwrap();assert!(h.compressed());assert_eq!(h.chunks,1);assert_eq!(h.virtual_upper_bound,56+32768);}
#[test] fn compressed_not_yet_decoded(){assert!(read_metadata(&mut Cursor::new(compressed())).is_err());}
#[test] fn compressed_bad_size(){let mut b=compressed();set(&mut b,64,1000);assert!(inspect(&mut Cursor::new(b)).is_err());}
#[test] fn compressed_bad_offset(){let mut b=compressed();set(&mut b,60,60);assert!(inspect(&mut Cursor::new(b)).is_err());}
