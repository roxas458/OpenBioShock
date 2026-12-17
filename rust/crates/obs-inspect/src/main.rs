// SPDX-License-Identifier: GPL-3.0-only
#![forbid(unsafe_code)]
use std::{env,fs::{self,File},io,path::Path,process::ExitCode};

fn inspect_file(path:&Path,metadata:bool)->io::Result<()>{
    let mut file=File::open(path)?;
    let h=obs_packages::inspect(&mut file)?;
    println!("{:?}: version={}/{} compressed={} chunks={} bytes={} names={} imports={} exports={}",
        path.file_name().unwrap_or(path.as_os_str()),h.version,h.licensee,h.compressed(),h.chunks,h.physical_bytes,h.names.count,h.imports.count,h.exports.count);
    if metadata {
        let m=obs_packages::read_metadata(&mut file)?;
        println!("  metadata parsed: {} names, {} imports, {} exports",m.names.len(),m.imports.len(),m.exports.len());
    }
    Ok(())
}
fn scan(root:&Path)->io::Result<()>{
    let mut files=Vec::new();
    for entry in fs::read_dir(root.join("Content").join("Maps"))?{
        let entry=entry?;
        let path=entry.path();
        if entry.file_type()?.is_file() && path.extension().and_then(|s|s.to_str()).is_some_and(|s|s.eq_ignore_ascii_case("bsm")){
            files.push(path);
        }
        if files.len()>10000{return Err(io::Error::new(io::ErrorKind::InvalidData,"too many maps"));}
    }
    files.sort();
    if files.is_empty(){return Err(io::Error::new(io::ErrorKind::NotFound,"no original BSM maps found"));}
    let mut failed=0;
    for path in &files{
        if let Err(e)=inspect_file(path,false){
            eprintln!("{:?}: {e}",path.file_name().unwrap_or(path.as_os_str()));
            failed+=1;
        }
    }
    println!("Header checks: {} passed, {} failed (not campaign execution)",files.len()-failed,failed);
    if failed>0{Err(io::Error::new(io::ErrorKind::InvalidData,"one or more map headers failed"))}else{Ok(())}
}
fn main()->ExitCode{
    let args:Vec<_>=env::args_os().skip(1).collect();
    if args.len()!=2 {
        eprintln!("Usage: obs-inspect <header|metadata|scan> <package or original game root>");
        return ExitCode::from(2);
    }
    let path=Path::new(&args[1]);
    let result=match args[0].to_str(){
        Some("header")=>inspect_file(path,false),
        Some("metadata")=>inspect_file(path,true),
        Some("scan")=>scan(path),
        _=>{eprintln!("Unknown command");return ExitCode::from(2);}
    };
    match result {Ok(())=>ExitCode::SUCCESS,Err(e)=>{eprintln!("OpenBS: {e}");ExitCode::FAILURE}}
}
