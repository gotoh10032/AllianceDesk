(() => {
 const v=[...document.querySelectorAll('video')].filter(e=>e.videoWidth&&e.readyState>=2).sort((a,b)=>b.clientWidth-a.clientWidth)[0];
 if(!v)return null;
 if(v.paused){v.muted=true;v.play().catch(()=>{});}
 const w=v.videoWidth,h=v.videoHeight;
 try{
   const c=document.createElement('canvas');
   c.width=Math.round(w*.206);c.height=Math.round(h*.047);
   c.getContext('2d').drawImage(v,w*.690,h*.028,c.width,c.height,0,0,c.width,c.height);
   return c.toDataURL();
 }catch(e){
   const r=v.getBoundingClientRect(),s=Math.min(r.width/w,r.height/h);
   return [(r.x+(r.width-w*s)/2+w*s*.690)/innerWidth,(r.y+(r.height-h*s)/2+h*s*.028)/innerHeight,w*s*.206/innerWidth,h*s*.047/innerHeight];
 }
})()
