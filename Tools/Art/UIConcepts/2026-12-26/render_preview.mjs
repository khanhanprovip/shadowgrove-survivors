import {spawn} from 'node:child_process';
import fs from 'node:fs/promises';
import path from 'node:path';
import {fileURLToPath,pathToFileURL} from 'node:url';
const here=path.dirname(fileURLToPath(import.meta.url));
const args=process.argv.slice(2);const arg=(k,d)=>args.includes(k)?args[args.indexOf(k)+1]:d;
const out=path.resolve(arg('--output',path.join(here,'captures')));await fs.mkdir(out,{recursive:true});
const profiles='F:/Do_An_KT/_assistant_work/UIConcept_2026-12-26';const profile=path.join(profiles,'cdp-'+Date.now());await fs.mkdir(profile,{recursive:true});
const chrome=spawn('C:/Program Files/Google/Chrome/Application/chrome.exe',['--headless=new','--disable-gpu','--disable-background-networking','--no-first-run','--no-default-browser-check','--disable-extensions','--allow-file-access-from-files','--force-device-scale-factor=1','--remote-debugging-port=0',`--user-data-dir=${profile}`,'about:blank'],{windowsHide:true,stdio:'ignore'});
const delay=ms=>new Promise(r=>setTimeout(r,ms));let port;
try{
  for(let i=0;i<100;i++){try{port=(await fs.readFile(path.join(profile,'DevToolsActivePort'),'utf8')).split('\n')[0];break}catch{}await delay(100)}
  if(!port)throw Error('Isolated renderer did not start');
  const target=await(await fetch(`http://127.0.0.1:${port}/json/new?about:blank`,{method:'PUT'})).json();
  const ws=new WebSocket(target.webSocketDebuggerUrl);await new Promise((r,j)=>{ws.onopen=r;ws.onerror=j});let id=0;const pending=new Map();let exceptions=[];
  ws.onmessage=e=>{const m=JSON.parse(e.data);if(m.id){const p=pending.get(m.id);if(p){clearTimeout(p.timer);pending.delete(m.id);m.error?p.reject(Error(JSON.stringify(m.error))):p.resolve(m.result)}}else if(m.method==='Runtime.exceptionThrown')exceptions.push(m.params.exceptionDetails.text)};
  const send=(method,params={})=>new Promise((resolve,reject)=>{const n=++id;const timer=setTimeout(()=>{pending.delete(n);reject(Error('CDP timeout '+method))},15000);pending.set(n,{resolve,reject,timer});ws.send(JSON.stringify({id:n,method,params}))});
  const evaluate=async(expression,awaitPromise=false)=>{const r=await send('Runtime.evaluate',{expression,awaitPromise,returnByValue:true});if(r.exceptionDetails)throw Error(JSON.stringify(r.exceptionDetails));return r.result.value};
  await send('Page.enable');await send('Runtime.enable');
  let cases=[[arg('--theme','jade'),arg('--screen','menu'),+arg('--width','1280'),+arg('--height','720'),arg('--lang','vi')]];
  if(args.includes('--all')){cases=[];for(const t of ['jade','oath'])for(const s of ['menu','heroes','shop','hud','skills'])for(const [w,h] of [[1280,720],[1280,800],[1920,1080]])for(const l of ['vi','en'])cases.push([t,s,w,h,l])}
  if(args.includes('--quick')){cases=[];for(const t of ['jade','oath'])for(const s of ['menu','heroes','shop','hud','skills'])cases.push([t,s,1280,720,'vi'])}
  const reports=[];
  for(const [theme,screen,width,height,lang] of cases){
    const name=`${theme}-${screen}-${width}x${height}-${lang}`;exceptions=[];
    await send('Emulation.setDeviceMetricsOverride',{width,height,deviceScaleFactor:1,mobile:false});
    const url=pathToFileURL(path.join(here,'screen.html')).href+`?theme=${theme}&screen=${screen}&lang=${lang}&capture=1`;
    await send('Page.navigate',{url});let ready=false;
    for(let i=0;i<120;i++){try{ready=await evaluate(`location.href===${JSON.stringify(url)}&&window.MOCKUP_READY===true`);if(ready)break}catch{}await delay(50)}
    if(!ready)throw Error('Mockup failed to become ready: '+name);
    await evaluate(`Promise.all([document.fonts.ready,...[...document.images].map(i=>i.decode().catch(()=>null))]).then(()=>new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(r))))`,true);
    const proof=await evaluate('inspectPreview()');
    const shot=await send('Page.captureScreenshot',{format:'png',captureBeyondViewport:false});
    const png=Buffer.from(shot.data,'base64');await fs.writeFile(path.join(out,name+'.png'),png);
    if(args.includes('--jpeg')&&width===1280&&height===720&&lang==='vi'){const jpeg=await send('Page.captureScreenshot',{format:'jpeg',quality:38,captureBeyondViewport:false});await fs.writeFile(path.join(out,name+'.jpg'),Buffer.from(jpeg.data,'base64'))}
    const pngSize=[png.readUInt32BE(16),png.readUInt32BE(20)];
    const report={case:name,proof,pngSize,exceptions:[...exceptions],passed:pngSize[0]===width&&pngSize[1]===height&&proof.width===width&&proof.height===height&&proof.fonts==='loaded'&&!proof.missingImages.length&&!proof.overflow.length&&!proof.outside.length&&!exceptions.length};
    if(width===1280&&height===720){
      const selector=screen==='menu'?'[data-action="settings"]':screen==='heroes'?'[data-hero="Kael"]':screen==='shop'?'[data-action="purchase"]':screen==='hud'?'[data-action="pause"]':'[data-action="choose-1"]';
      const hit=await evaluate(`(()=>{const e=document.querySelector(${JSON.stringify(selector)});const r=e.getBoundingClientRect();const x=r.x+r.width/2,y=r.y+r.height/2;return{x,y,hit:document.elementFromPoint(x,y)?.closest('button')===e}})()`);
      if(!hit.hit)throw Error('Mockup button is blocked: '+name);
      await send('Input.dispatchMouseEvent',{type:'mousePressed',x:hit.x,y:hit.y,button:'left',clickCount:1});await send('Input.dispatchMouseEvent',{type:'mouseReleased',x:hit.x,y:hit.y,button:'left',clickCount:1});await delay(40);
      report.interaction=await evaluate(`({dialog:!!document.querySelector('[role=dialog]'),toast:document.querySelector('.toast')?.textContent||'',selectedHero:state.hero,screen:state.screen})`);
      report.interactionPassed=screen==='menu'||screen==='hud'?report.interaction.dialog:screen==='heroes'?report.interaction.selectedHero==='Kael':screen==='shop'?report.interaction.toast.length>0:report.interaction.screen==='hud';report.passed&&=report.interactionPassed;
    }
    reports.push(report);console.log(JSON.stringify(report));await fs.writeFile(path.join(out,'render-results.json'),JSON.stringify(reports,null,2));
  }
  await send('Browser.close');ws.close();
}finally{if(chrome.exitCode===null)chrome.kill()}
