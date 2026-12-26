const {Resvg}=require('@resvg/resvg-js'),fs=require('fs');
const ink='#122C43',slate='#415D71',teal='#006C64',mint='#7FEDD4',violet='#524AAD',white='#FFFFFF';
const en=process.argv[2]==='en';
const labels={
  "遥控器按键速查": "Remote control guide",
  "双击打开速查图，再按一次关闭": "Double-tap for guide · Tap to close",
  "鼠标模式": "Mouse",
  "键盘模式": "Keyboard",
  "开机默认": "Default",
  "短按": "Tap",
  "长按": "Hold",
  "向对应方向移动约 5 像素": "Move about 5 pixels",
  "按一次对应的方向键": "Press the arrow key once",
  "持续移动，逐渐加速": "Move with acceleration",
  "重复按对应的方向键": "Repeat the arrow key",
  "鼠标左键": "Left click",
  "按住左键可拖动，松开即放下": "Hold to drag, release to drop",
  "鼠标右键": "Right click",
  "无单独功能": "No tap action",
  "按住说话，松开转写": "Talk, then release to transcribe",
  "向上滚动": "Scroll up",
  "连续向上滚动": "Keep scrolling up",
  "向下滚动": "Scroll down",
  "连续向下滚动": "Keep scrolling down",
  "增大音量": "Volume up",
  "持续增大音量": "Keep raising volume",
  "减小音量": "Volume down",
  "持续减小音量": "Keep lowering volume",
  "Backspace  退格删除": "Backspace",
  "连续退格删除": "Repeat Backspace",
  "切换鼠标 / 键盘模式": "Switch mouse / keyboard",
  "Alt + Tab  切换窗口": "Alt + Tab · Switch window",
  "按键": "Key",
  "快速连按两次 OK 可双击": "Press OK twice to double-click",
  "听写快捷键可在设置中自定义": "Set your own dictation hotkey"
};
let a=[];
function add(v){a.push(v)}
const rect=(x,y,w,h,r,f,extra='')=>add('<rect x="'+x+'" y="'+y+'" width="'+w+'" height="'+h+'" rx="'+r+'" fill="'+f+'" '+extra+'/>');
const circ=(x,y,r,f,extra='')=>add('<circle cx="'+x+'" cy="'+y+'" r="'+r+'" fill="'+f+'" '+extra+'/>');
const path=(d,c,w,fill='none',extra='')=>add('<path d="'+d+'" fill="'+fill+'" stroke="'+c+'" stroke-width="'+w+'" stroke-linecap="round" stroke-linejoin="round" '+extra+'/>');
function line(x1,y1,x2,y2,c,w=1){path('M'+x1+' '+y1+' L'+x2+' '+y2,c,w)}
function t(x,y,v,size,c=ink,b=400,anchor='start',font='Microsoft YaHei',extra=''){
 if(en && labels[v]){v=labels[v];font='Segoe UI';if(size===30)size=27;}
 add('<text x="'+x+'" y="'+(y+size*(font=='Segoe UI'?0.34:0.355))+'" fill="'+c+'" font-size="'+size+'" font-weight="'+b+'" text-anchor="'+anchor+'" font-family="'+font+'" '+extra+'>'+v+'</text>');
}
function latin(x,y,v,size,c,b=600,anchor='middle'){t(x,y,v,size,c,b,anchor,'Segoe UI')}
function icon(type,x,y,s,c){
 add('<g transform="translate('+x+' '+y+') scale('+s/32+')">');
 let p=(d,w=2.45)=>path(d,c,w);
 switch(type){
 case 'mouse':rect(-10,-14,20,28,10,'none','stroke="'+c+'" stroke-width="2.5"');p('M0 -8 V-3');break;
 case 'keyboard':rect(-15,-10.5,30,21,3,'none','stroke="'+c+'" stroke-width="2.4"');for(let h of [-5,0])for(let j=-9;j<10;j+=6) circ(j,h,1.3,c);p('M-7 5 H7',2);break;
 case 'input':p('M-11 -6 V-11 H12 V11 H-11 V6 M-14 0 H4 M-1 -5 L4 0 L-1 5',2.8);break;
 case 'home':p('M-13 0 L0 -12 L13 0 M-10 -2 V11 H-3 V3 H3 V11 H10 V-2');break;
 case 'back':p('M-12 0 H12 M-3 -9 L-12 0 L-3 9',3);break;
 case 'ok':circ(0,0,12,'none','stroke="'+c+'" stroke-width="2.5"');circ(0,0,5,c);break;
 case 'mic':rect(-5.5,-14,11,18,5.5,'none','stroke="'+c+'" stroke-width="2.5"');p('M-10 -2 A10 10 0 0 0 10 -2 M0 8 V13 M-5 13 H5');break;
 case 'mute':case 'volup':case 'voldown':p('M-13 -4 H-8 L-2 -10 V10 L-8 4 H-13 Z',2.25);if(type=='mute')p('M5 -4 L13 4 M13 -4 L5 4');else{p('M5 0 H14');if(type=='volup')p('M9.5 -4.5 V4.5')}break;
 case 'power':p('M0 -13 V-1 M-7 -8 A11 11 0 1 0 7 -8',2.8);break;
 case 'yt':circ(-8,0,6,c);circ(8,0,6,'#BDC9D3');break;
 case 'nf':circ(-8,0,6,'#BDC9D3');circ(8,0,6,c);break;
 case 'logo':p('M-13 0 V3 M-7 -7 V9 M-1 -13 V13 M5 -6 V6 M11 -2 V1',3.7);break;
 case 'switch':p('M-13 -5 H12 L6 -11 M13 5 H-12 L-6 11',2.7);break;
 case 'up':p('M0 11 V-11 M-7 -4 L0 -11 L7 -4',2.7);break;
 case 'down':p('M0 -11 V11 M-7 4 L0 11 L7 4',2.7);break;
 case 'left':p('M11 0 H-11 M-4 -7 L-11 0 L-4 7',2.7);break;
 case 'right':p('M-11 0 H11 M4 -7 L11 0 L4 7',2.7);break;
 }
 add('</g>');
}
add('<svg xmlns="http://www.w3.org/2000/svg" width="1920" height="1200" viewBox="0 0 1920 1200"><defs>');
for(const [id,c1,c2,c3,xy] of [
 ['bg','#132E46','#0C3549','#0C2238','x1="0%" x2="70%" y1="0%" y2="100%"'],
 ['shell','#CBD5DB','#FFFFFF','#D9E3E9','x1="0%" x2="100%" y1="0%" y2="0%"'],
 ['face','#FAFCFE','#F8FAFD','#E6EDF2'],['key','#FFFFFF','#F8FAFC','#E2E9EF'],['black','#36495D','#223447','#112436'],['col','#D8E2E8','#B5C2CE','#859AAC']]){
 add('<linearGradient id="'+id+'" '+(xy||'x1="20%" y1="0%" x2="90%" y2="100%"')+'><stop offset="0%" stop-color="'+c1+'"/><stop offset="49%" stop-color="'+c2+'"/><stop offset="100%" stop-color="'+c3+'"/></linearGradient>')
}
add('<filter id="soft" x="-50%" y="-50%" width="210%" height="210%"><feGaussianBlur stdDeviation="18"/></filter><filter id="small" x="-45%" y="-45%" width="190%" height="190%"><feGaussianBlur stdDeviation="3.8"/></filter></defs>');
rect(0,0,1920,1200,0,'#F4F7FA');rect(0,0,560,1200,0,'url(#bg)');
rect(130,53,52,52,16,mint);icon('logo',157,79,35,'#0E3143');latin(198,76,'Vibe Remote',40,white,700,'start');
rect(149,165,280,906,140,'#031726','opacity=".63" filter="url(#soft)"');
rect(415,308,13,68,6,'url(#col)');rect(415,380,13,68,6,'url(#col)');
rect(139,152,282,905,141,'url(#shell)');
rect(143,155,274,895,137,'url(#face)');
circ(280,294,127,'#B6C6D2');circ(280,294,124.8,'url(#key)');
function key(x,y,r,fill='url(#key)',edge='#BDCAD3'){
 circ(x+1,y+4,r+1,'#3A4A5B','filter="url(#small)" opacity=".23"');
 circ(x,y,r+1.3,edge);circ(x,y,r,fill);
}
key(280,294,46);latin(280,294,'OK',27,'#465E71',700);
for(let [name,x,y] of [['up',280,207],['left',193,294],['right',367,294],['down',280,381]])icon(name,x,y,25,'#798D9F');
for(let y of [476,593,710])for(let x of [211,349])key(x,y,44,x==349&&y==476?'url(#black)':'url(#key)');
icon('back',211,476,36,'#40576A');
icon('mic',349,476,36,'#F1F7FC');
icon('home',211,593,35,'#40576A');icon('mute',349,593,34,'#40576A');
icon('yt',211,710,42,'#006C64');icon('nf',349,710,42,'#524AAD');
rect(174,782,212,74,36,'#DFE7EF');key(211,819,26.2);key(349,819,26.2);rect(273,816,14,6,3,'#718798');
icon('power',211,819,28,'#40576A');icon('input',349,819,27,teal);
circ(349,819,32,'none','stroke="#159788" stroke-width="3.2"');
icon('logo',280,958,41,'#B6C7D1');
for(let [v,y] of [['+',337],['−',412]]) latin(450,y,v,34,'#D1E5EC',600);
latin(280,1126,'Chromecast Remote',26,'#BFD5E2',500);
t(615,72,'遥控器按键速查',52,ink,700);
rect(1258,37,610,71,35,'#DDF4EE');
icon('input',1307,73,38,teal);t(1347,72,'双击打开速查图，再按一次关闭',30,teal,700);
function mode(x,m){
 const main=m?teal:violet;
 rect(x,140,618,193,23,m?'#DDF4EE':'#E9E9FC');
 icon(m?'mouse':'keyboard',x+48,188,37,main);
 t(x+81,187,m?'鼠标模式':'键盘模式',34,main,700);
 if(m){rect(x+238,168,113,39,19,'#BCE7DB');t(x+294,187,'开机默认',21,teal,700,'middle')}
 for(let i=0;i<4;i++){
  const px=x+416+i*46;
  rect(px,168,38,38,9,white,'opacity=".9"');
  icon(['left','up','down','right'][i],px+19,187,26,main);
 }
 t(x+34,245,'短按',26,main,700);t(x+117,245,m?'向对应方向移动约 5 像素':'按一次对应的方向键',28,ink,500);
 t(x+34,294,'长按',26,main,700);t(x+117,294,m?'持续移动，逐渐加速':'重复按对应的方向键',28,ink,500);
}
mode(612,true);mode(1250,false);
const rows=[
 ['ok','确认 OK','鼠标左键','按住左键可拖动，松开即放下'],
 ['back','返回','Enter','Shift + Enter'],
 ['home','主页','鼠标右键','Esc'],
 ['mute','静音','Tab','Shift + Tab'],
 ['mic','语音','无单独功能','按住说话，松开转写'],
 ['yt','YouTube','向上滚动','连续向上滚动'],
 ['nf','Netflix','向下滚动','连续向下滚动'],
 ['volup','音量＋','增大音量','持续增大音量'],
 ['voldown','音量－','减小音量','持续减小音量'],
 ['power','电源','Backspace  退格删除','连续退格删除'],
 ['input','输入源','切换鼠标 / 键盘模式','Alt + Tab  切换窗口']
];
const x=612,y=361,w=1256,h=63,hh=68,bt=y+h*rows.length+hh;
rect(x,y,w,bt-y,22,white,'stroke="#DDE5EB" stroke-width="1.5"');
rect(x,y,w,hh,22,'#19384F');rect(x,y+27,w,hh-27,0,'#19384F');
t(717,y+33,'按键',28,white,700,'middle');t(877,y+33,'短按',29,white,700);t(1327,y+33,'长按',29,white,700);
for(let i=0;i<rows.length;i++){
 let [glyph,keyName,short,long]=rows[i],yy=y+hh+i*h,cy=yy+h/2;
 const accent=glyph=='input'||glyph=='mic',col=accent?teal:ink;
 if(i%2&&i<rows.length-1)rect(x+1,yy,w-2,h,0,'#F7FAFC');
 if(i>0)line(x+24,yy,x+w-24,yy,'#DFE8EF',1.3);
 const gx=717;
 if(glyph=='mic'){
   circ(gx,cy,21.4,ink);
   icon('mic',gx,cy,28,white)
 }else if(glyph=='ok'){
   circ(gx,cy,21.5,'#F1F5F9','stroke="#415D71" stroke-width="2.4"');
   latin(gx,cy,'OK',19,ink,700);
 }else if(glyph=='yt'||glyph=='nf'){
   icon(glyph,gx,cy,44,glyph=='yt'?'#006C64':'#524AAD')
 }else if(glyph=='volup'||glyph=='voldown'){
   latin(gx,cy-2,glyph=='volup'?'+':'−',42,ink,600)
 }else icon(glyph,gx,cy,39,accent?teal:ink);
 t(877,cy,short,29.5,glyph=='mic'?'#5D7386':col,accent&&glyph!='mic'?700:500);
 t(1327,cy,long,29.5,col,accent?700:500);
}
for(let xx of [823,1275]){line(xx,y+18,xx,y+hh-18,'#4D6579',1.6);line(xx,y+hh+9,xx,bt-13,'#E1E8EF',1.5)}
icon('mouse',639,1160,27,slate);t(667,1159,'快速连按两次 OK 可双击',24,slate,500);
icon('mic',1334,1160,27,slate);t(1362,1159,'听写快捷键可在设置中自定义',24,slate,500);
add('</svg>');
const svg=a.join('\n');
fs.writeFileSync(en?'guide.en.svg':'guide.svg',svg);
for(const [file,width] of [[en?'preview.en.png':'preview.png',1440],[en?'guide.en.png':'guide.png',3840]]){
 const renderer=new Resvg(svg,{fitTo:{mode:'width',value:width},font:{loadSystemFonts:false,fontFiles:['msyh.ttc','msyhbd.ttc','segoeui.ttf','segoeuib.ttf','seguisb.ttf'].map(x=>'C:/Windows/Fonts/'+x),defaultFontFamily:'Microsoft YaHei'}});
 const result=renderer.render();
 console.log(file,result.width,result.height);fs.writeFileSync(file,result.asPng())
}
