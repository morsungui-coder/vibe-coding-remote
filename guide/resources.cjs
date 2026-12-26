// SPDX-License-Identifier: GPL-3.0-only
// Original UI symbols. Compatibility filenames are retained for WPF resource URIs.
const {Resvg} = require('@resvg/resvg-js');
const fs = require('node:fs'), path = require('node:path');
const dest = path.join(__dirname, '../src/RemoteBuddy.App/Resources');
function render(w,h,body,width) {
  const svg='<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 '+w+' '+h+'">'+body+'</svg>';
  return new Resvg(svg,{fitTo:{mode:'width',value:width}}).render().asPng();
}
function rect(x,y,w,h,r,c) {
  return '<rect x="'+x+'" y="'+y+'" width="'+w+'" height="'+h+'" rx="'+r+'" fill="'+c+'"/>';
}
const tile = rect(2,2,60,60,17,'#102F45') +
  [12,26,42,22,10].map((h,i)=>rect(10+9.5*i,32-h/2,6,h,3,i===2?'#FFF':'#7FEDD4')).join('');
const sizes=[16,24,32,48,64,128,256];
const icons=sizes.map(n=>render(64,64,tile,n));
const header=Buffer.alloc(6+16*sizes.length);
header.writeUInt16LE(1,2);
header.writeUInt16LE(sizes.length,4);
let offset=header.length;
icons.forEach((png,i)=>{
  const pos=6+i*16;
  header[pos]=header[pos+1]=sizes[i]%256;
  header.writeUInt16LE(1,pos+4);
  header.writeUInt16LE(32,pos+6);
  header.writeUInt32LE(png.length,pos+8);
  header.writeUInt32LE(offset,pos+12);
  offset+=png.length;
});
fs.writeFileSync(path.join(dest,'app.ico'),Buffer.concat([header,...icons]));
fs.writeFileSync(path.join(dest,'app.png'),icons.at(-1));

// Read the real mapping anchors so the leader lines land on the keys.
const profiles=[
  ['GoogleG9N9N/GoogleG9N9NRemote',460,1380,2,96,46,'#F1F6FA','#006C64'],
  ['GoogleGY3LE/GoogleGY3LERemote',460,1380,5,80,40,'#F5ECDC','#835922'],
  ['G10SProBT/G10SProBTDefinition',340,1022,12,76,18,'#253748','#7FEDD4'],
  ['T1Remote/T1RemoteDefinition',480,1443,10,84,18,'#253748','#B5B3FE'],
  ['Xiaomi/XiaomiRemoteDefinition',508,1030,28,44,15,'#E0EAF1','#524AAD']
];
for (const [file,w,h,left,span,r,face,accent] of profiles){
  const src=fs.readFileSync(path.join(__dirname,'../src/RemoteBuddy.Core/Remotes',file+'.cs'),'utf8');
  const name=src.match(/IllustrationResourcePath => "\/Resources\/([\w]+\.png)"/)[1];
  const H=h/w*100, dark=face==='#253748', key=dark?'#466075':'#CFDCE6';
  const ink=dark?'#EFF6FB':'#394F66', g10=file.startsWith('G10'), mi=file.startsWith('Xiaomi');
  const coords=[...src.matchAll(/(?:RemoteButton\.(\w+), )?RemoteMappingSide\.\w+, new NormalizedPoint\(([\d.]+), ([\d.]+)\)/g)]
    .map(([,key,x,y])=>[key||'Voice',100*x,H*y]);
  if(!coords.some(([n])=>n==='Voice')) throw Error(file);
  const dot=(x,y,r,c)=>rect(x-r,y-r,r*2,r*2,r,c);
  const stroke=(x,y,d,c,size)=>'<path transform="translate('+x+' '+y+') scale('+size+')" fill="none" stroke="'+c+'" stroke-width="1.55" stroke-linecap="round" stroke-linejoin="round" d="'+d+'"/>';
  let body=rect(left,1,span,H-2,r,'#8BA4B3')+rect(left+1,2,span-2,H-5,r-1,face);
  const arrows={Up:0,Right:90,Down:180,Left:270};
  const ok=coords.find(([n])=>n==='Ok');
  if(ok){
    const [_,x,y]=ok;
    const R=Math.max(...coords.filter(([n])=>Object.hasOwn(arrows,n)).map(([,a,b])=>Math.hypot(a-x,b-y)))+span*.055;
    body+=dot(x,y,R,key)+dot(x,y,R*.45,face)+dot(x,y,R*.36,accent);
  }
  const symbols={
    Voice:'M-2 -3a2 2 0 0 1 4 0v3a2 2 0 0 1-4 0z M-4 0a4 4 0 0 0 8 0 M0 4v2',
    Power:'M0 -5v5 M-3 -3a4.5 4.5 0 1 0 6 0',Back:'M-5 0H5 M-1 -4l-4 4 4 4',
    VolumeUp:'M-4 0h8 M0 -4v8',VolumeDown:'M-4 0h8',Home:'M-5 0L0 -5l5 5 M-4 -1v5h8v-5',
    Menu:'M-4 -3h8 M-4 0h8 M-4 3h8',Mute:'M-3 -3l6 6 M-3 3l6 -6',
    Input:'M-5 0h7l-2 -2 M2 0l-2 2 M-2 -4h6v8h-6',Custom:'M-4 0h8 M0 -4v8'
  };
  for(const [n,x,y] of coords){
    if(n==='Ok')continue;
    if(Object.hasOwn(arrows,n)){
      body+='<g transform="rotate('+arrows[n]+' '+x+' '+y+')">'+stroke(x,y,'M-3 1l3 -3 3 3',ink,span*.012)+'</g>';
      continue;
    }
    if(x>=94){body+=rect(Math.min(x-2,96),y-8,4,16,2,ink);continue;}
    const radius=mi?6.4:g10?((n==='Back'||n==='Home')?5:8):12;
    body+=dot(x,y,radius,n==='Voice'?accent:key);
    if(symbols[n]) body+=stroke(x,y,symbols[n],n==='Voice'?(dark?face:'#FFFFFF'):ink,radius*.11);
    else body+=dot(x,y,radius*.22,ink);
  }
  body+=rect(left+span*.40,H*.90,span*.2,2,1,'#8BA4B3');
  fs.writeFileSync(path.join(dest,name),render(100,H,body,w));
}
