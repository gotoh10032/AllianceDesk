(() => {
  if (window !== window.top || location.origin !== "https://live.bilibili.com") return;
  // Keep chat nodes and player controls intact. CSS also covers late mounts.
  function install() {
    const root = document.head || document.documentElement;
    if (!root || document.getElementById("alliance-clean-player")) return;
    const style = document.createElement("style");
    style.id = "alliance-clean-player";
    style.textContent = `
      #live-player .web-player-danmaku,
      #live-player .danmaku-item-container,
      #live-player .bilibili-combo-danmaku-container,
      #live-player .bili-danmaku-x-dm,
      #live-player #fullscreen-danmaku-vm,
      #live-player #gift-menu-vm,
      #live-player #like-moment-animation-vm,
      #live-player #player-prompt-vm,
      #live-player :is(.gift-prefix,.gift-content,.gift-banner,.gift-bubble,.gift-animation,.gift-toast,.guard-banner),
      #live-player > div:has(.gift-prefix,.gift-content):not(.web-player-controller-wrap),
      #player-effect-vm, .z-player-effect-vm, #player-animation-vm,
      #gift-screen-animation-vm, .z-gift-screen-animation,
      #chat-gift-bubble-vm, #lottery-gift-toast, #guard-popup {
        opacity: 0 !important;
        visibility: hidden !important;
        pointer-events: none !important;
      }
    `;
    root.appendChild(style);
  }
  install();
  document.addEventListener("DOMContentLoaded", install, {once:true});
})();
