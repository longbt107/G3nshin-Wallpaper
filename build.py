"""Build the Windows x64 MSI with Python 3.12."""
import argparse
import hashlib
import os
import tempfile
import zipfile
from pathlib import Path
from shutil import copy2
from subprocess import run
import msilib as m
from msilib import schema, sequence

parser=argparse.ArgumentParser()
parser.add_argument("frame_zip", type=Path)
parser.add_argument("vc_crt", type=Path)
args=parser.parse_args()
here=Path(__file__).resolve().parent
scratch=tempfile.TemporaryDirectory()
stage=Path(scratch.name)
digest=hashlib.sha256(args.frame_zip.read_bytes()).hexdigest()
if digest!="f7cb0ebd65bfa24cff85bc6a2c0758bb0d9bdc90a3c5322924c777fbef01ad44":
    raise SystemExit("Expected the official Frame v2.3.3 Windows portable ZIP")
with zipfile.ZipFile(args.frame_zip) as z:
    for member in ["bin/frame-tools.exe","bin/libmpv-2.dll","LICENSE-APACHE","LICENSE-MIT","THIRD_PARTY_NOTICES.txt"]:
        (stage/Path(member).name).write_bytes(z.read(member))
for name in ["vcruntime140.dll","vcruntime140_1.dll"]:
    copy2(args.vc_crt/name,stage)
for name in ["created_rules.md","tutorial.md","assets/Snowfall.mp4","assets/Snowfall.jpg"]:
    copy2(here/name,stage)
manifest=here/"display.manifest"
run([str(Path(os.environ['windir'])/'Microsoft.NET/Framework64/v4.0.30319/csc.exe'),'/nologo','/target:winexe','/platform:x64','/codepage:65001','/r:System.Xml.Linq.dll','/win32manifest:'+str(manifest),'/out:'+str(stage/'G3nshinWallpaper.exe'),str(here/'Picker.cs')],check=True)
out=here/'G3nshin-Wallpaper-x64.msi'
db=m.init_database(str(out),schema,'G3nshin Wallpaper','{9A03756E-95D5-4FF6-9BB6-BDC225948296}','1.0.0','Viveo')
m.add_data(db,'Property',[('INSTALLLEVEL','1'),('ARPNOMODIFY','1')])
for table in ['InstallUISequence','AdminExecuteSequence','AdminUISequence','InstallExecuteSequence']:
    rows=[r for r in getattr(sequence,table) if not r[0].endswith('Dialog')]
    m.add_data(db,table,rows)
cab=m.CAB('wallpapers')
root=m.Directory(db,cab,None,str(stage),'TARGETDIR','SourceDir')
local=m.Directory(db,cab,root,'.','LocalAppDataFolder','.')
app=m.Directory(db,cab,local,'.','APPDIR','GENSHIN|G3nshinWallpaper')
menu=m.Directory(db,cab,root,'.','ProgramMenuFolder','.')
feature=m.Feature(db,'Wallpaper','G3nshin Wallpaper',None,1)
for f in stage.iterdir():
    app.start_component('C_'+m.make_id(f.name),feature,0,keyfile=f.name)
    fid=app.add_file(f.name,src=str(f))
    if f.name=='G3nshinWallpaper.exe':
        m.add_data(db,'Shortcut',[('AppShortcut','ProgramMenuFolder','GENSHIN|G3nshin Wallpaper',app.component,'[#'+fid+']',None,None,None,None,None,None,'APPDIR')])
cab.commit(db)
db.Commit()
print(out,out.stat().st_size)
