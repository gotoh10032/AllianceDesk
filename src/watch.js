(() => {
 if(window.__allianceWatcher) return;
 window.__allianceWatcher=true;
 const rx=/[\[【［]([a-zA-Z0-9]{14})[\]】］][^\r\n]{1,60}?邀请你加入卫戍协议\s*[:：]\s*规程\s*【[^】\r\n]{1,50}】/g;
 const seen=new Set();
 function inspect(node,initial){
   let el=node.nodeType===1?node:node.parentElement;
   if(!el || el.closest('input,textarea,script,style,[contenteditable=true]'))return;
   const row=el.closest('.danmaku-item,.chat-item,[data-danmaku],.bili-danmaku-x-dm,.bili-danmaku-x-dm-wrap,[class*="danmaku-item"],[class*="chat-item"]');
   if(!row && !el.closest('#chat-items,.chat-history-list,.danmaku-screen,.bili-danmaku-x-dm-wrap,[class*="chat-history"]'))return;
   const s=(row||el).getAttribute('data-danmaku')||(row||el).textContent;
   if(!s || s.length>600)return;
   for(const m of s.matchAll(rx)){
      let key=m[1].toLowerCase();
      if(!seen.has(key)&&!initial)chrome.webview.postMessage(m[0]);
      seen.add(key);
   }
 }
 const selector='.danmaku-item,.chat-item,[data-danmaku],.bili-danmaku-x-dm,[class*="danmaku-item"],[class*="chat-item"]';
 document.querySelectorAll(selector).forEach(e=>inspect(e,true));
 new MutationObserver(changes=>{
   for(const ch of changes){
     if(ch.type!=='childList')inspect(ch.target,false);
     for(const n of ch.addedNodes){
       inspect(n,false);
       if(n.querySelectorAll)n.querySelectorAll(selector).forEach(e=>inspect(e,false));
     }
   }
 }).observe(document.body,{childList:true,subtree:true,characterData:true,attributes:true,attributeFilter:['data-danmaku']});
})()
