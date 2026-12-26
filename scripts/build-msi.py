"""Build a per-machine x64 preview MSI with CPython 3.12 on Windows.
Only standard Windows Installer actions. No device installation or startup entries.
"""
from pathlib import Path
import os, sys, uuid, hashlib, tempfile, subprocess
from msilib import (AMD64, CAB, init_database, schema, sequence, add_data,
                    OpenDatabase, MSIDBOPEN_READONLY, gen_uuid, FCICreate, add_stream)

NAME = "RemoteMate Community"
EXE = "RemoteMate.Community.exe"
VERSION = "0.1.1"  # Windows Installer numeric version for 0.1.0-preview.1
FAMILY = uuid.UUID("6f06837d-92ce-4ed5-a06b-395e774dbfa5")

def guid(key):
    return "{" + str(uuid.uuid5(FAMILY,key)).upper() + "}"

def rows(db, sql):
    view=db.OpenView(sql)
    view.Execute(None)
    out=[]
    while True:
        row=view.Fetch()
        if row is None:
            break
        out.append(tuple(row.GetString(i+1) for i in range(row.GetFieldCount())))
    view.Close()
    return out

def build(root, target):
    if not AMD64 or not (root/EXE).is_file() or not (root/'LICENSE').is_file():
        raise ValueError("Use Windows x64 Python 3.12 with a prepared release folder")
    if target.exists():
        raise FileExistsError(target)
    files=sorted(p for p in root.rglob("*") if p.is_file())
    if any(p.is_symlink() or p.suffix.lower() not in ("", ".txt", ".md", ".exe", ".dll", ".png") for p in files):
        raise ValueError("Unexpected package contents")
    if {p.name for p in files if p.suffix.lower() in (".dll",".exe")} != {EXE,"RemoteBuddyHidTap.dll"}:
        raise ValueError("Unexpected executable payload")
    db=init_database(str(target),schema,NAME,guid("product-"+VERSION),VERSION,"RemoteMate Community contributors")
    for table in sequence.tables:
        # Basic installer UI. The setup wizard runs at first application launch.
        add_data(db,table,[r for r in getattr(sequence,table) if r[-1] > 0])
    add_data(db,"Property",[("ALLUSERS","1"),("INSTALLLEVEL","1"),
        ("ARPNOMODIFY","1"),("UpgradeCode",guid("upgrade")),("SecureCustomProperties","OLDVERSION;NEWVERSION")])
    add_data(db,"Upgrade",[(guid("upgrade"),None,VERSION,None,1,None,"OLDVERSION"),
        (guid("upgrade"),VERSION,None,None,2,None,"NEWVERSION")])
    add_data(db,"LaunchCondition",[("Installed OR (VersionNT64 AND VersionNT >= 603)","Windows 10 or 11 x64 is required.")])
    add_data(db,"Directory",[("TARGETDIR",None,"SourceDir"),("ProgramFiles64Folder","TARGETDIR","."),
        ("ProgramMenuFolder","TARGETDIR","."),("INSTALLDIR","ProgramFiles64Folder","RMCOMM|RemoteMate Community"),
        ("LIC","INSTALLDIR","licenses"),("DOTNET","LIC","dotnet"),("GUIDE","INSTALLDIR","guide")])
    add_data(db,"Feature",[("Main",None,NAME,"Desktop app, notices and guides",1,1,"INSTALLDIR",0)])
    dirs={".":"INSTALLDIR","licenses":"LIC","licenses/dotnet":"DOTNET","guide":"GUIDE"}
    cab=CAB("community.cab")
    content={}
    for index,p in enumerate(files,1):
        rel=p.relative_to(root).as_posix()
        folder=dirs[p.parent.relative_to(root).as_posix()]
        comp="C"+str(index)
        fileid="F"+str(index)
        short=f"RM{index:05}"+(p.suffix[:4].upper() if p.suffix else "")
        seq,_=cab.append(str(p),p.name,fileid)
        content[fileid]=p
        add_data(db,"Component",[(comp,guid("component/"+rel),folder,256,None,fileid)])
        add_data(db,"FeatureComponents",[("Main",comp)])
        ver="0.1.0.0" if p.name==EXE else None
        add_data(db,"File",[(fileid,comp,short+"|"+p.name,p.stat().st_size,ver,None,512,seq)])
        if p.name==EXE:
            add_data(db,"Shortcut",[("AppShortcut","ProgramMenuFolder","RMCOMM|"+NAME,comp,"[#"+fileid+"]",None,
                    "RemoteMate Community",None,None,None,1,"INSTALLDIR")])
    # Verify all cabinet entries before embedding. This never installs the application.
    with tempfile.TemporaryDirectory() as td:
        t=Path(td)
        archive=t/"community.cab"
        FCICreate(str(archive),cab.files)
        extract=t/"check"
        extract.mkdir()
        subprocess.run([str(Path(os.environ["SystemRoot"])/"System32"/"expand.exe"),str(archive),"-F:*",str(extract)],
                       check=True,stdout=subprocess.DEVNULL)
        for fileid,p in content.items():
            if hashlib.sha256((extract/fileid).read_bytes()).digest()!=hashlib.sha256(p.read_bytes()).digest():
                raise ValueError("CAB verification failed for "+p.name)
        add_data(db,"Media",[(1,cab.index,None,"#"+cab.name,None,None)])
        add_stream(db,cab.name,str(archive))
        db.Commit()
    del db
    db=OpenDatabase(str(target),MSIDBOPEN_READONLY)
    assert len(rows(db,"SELECT File FROM File"))==len(content)
    assert rows(db,"SELECT Action FROM CustomAction")==[]
    assert rows(db,"SELECT Name FROM Shortcut")==[("RMCOMM|"+NAME,)]
    assert rows(db,"SELECT Cabinet FROM Media")==[("#community.cab",)]
    print("MSI database + CAB verified:",len(files),"files, one shortcut, no custom actions")

if __name__=="__main__":
    build(Path(sys.argv[1]).resolve(),Path(sys.argv[2]).resolve())
