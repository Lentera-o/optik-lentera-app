/* OPTIK LENTERA — Lenis + GSAP motion layer. Catalog and operational logic untouched. */
(function () {
 "use strict";
 const reduced=window.matchMedia&&window.matchMedia("(prefers-reduced-motion: reduce)").matches;
 const css=document.createElement("style");
 css.textContent=`
 .hero{isolation:isolate}
 .ol-marquee{overflow:hidden;background:#76535b;color:#fff8f6;border-bottom:1px solid rgba(255,255,255,.2);white-space:nowrap;padding:10px 0;font:600 10px/1.4 "DM Sans",sans-serif;letter-spacing:.19em}
 .ol-marquee-track{display:flex;align-items:center;gap:28px;width:max-content;will-change:transform}
 .ol-marquee-track span{flex:none}.ol-marquee-track i{font-style:normal;color:#f0c9cf;font-size:13px}
 .heroCopy{position:relative;z-index:2}
 .heroPhotoFrame{width:min(100%,480px);height:420px;overflow:hidden;border-radius:48% 48% 5px 5px;border:1px solid rgba(183,126,134,.42);box-shadow:0 28px 70px rgba(83,48,57,.16)}
 .heroPhoto{width:100%;height:100%;object-fit:cover;display:block;will-change:transform}
 .heroOrbit{position:absolute;right:-28px;top:28px;width:112px;height:112px;border:1px solid rgba(183,126,134,.45);border-radius:50%;display:grid;place-items:center;text-align:center;padding:17px;color:#98636d;font-size:8px;letter-spacing:.2em;line-height:1.8;transform:rotate(12deg);background:rgba(255,250,248,.78)}
 .heroStamp{z-index:3}.hero .eyebrow,.hero h1,.heroCopy>p,.heroActions,.heroNote,.heroPhotoFrame,.heroStamp,.heroOrbit{will-change:transform,opacity}
 .nav.ol-nav-scrolled{box-shadow:0 12px 32px rgba(77,48,56,.12)}.product{backface-visibility:hidden}
 @media(max-width:800px){.heroPhotoFrame{height:330px;width:min(100%,440px)}.heroOrbit{right:0;top:8px;width:88px;height:88px;font-size:7px}.heroActions{display:grid;grid-template-columns:1fr;max-width:320px}.heroActions .btn{min-height:46px}}
 @media(max-width:480px){.heroOrbit{right:-3px;top:0}.heroCopy h1{max-width:12ch}}
 @media(prefers-reduced-motion:reduce){.ol-marquee-track{transform:none!important;justify-content:center;flex-wrap:wrap;width:auto;white-space:normal;padding:0 12px}.ol-marquee{white-space:normal}}
 `;
 document.head.appendChild(css);
 function init(){
  const gsap=window.gsap, ST=window.ScrollTrigger, Lenis=window.Lenis;
  if(reduced)return;
  let lenis=null;
  if(typeof Lenis==="function"){
   try{
    lenis=new Lenis({duration:1.05,smoothWheel:true,syncTouch:false,touchMultiplier:1,wheelMultiplier:.9,anchors:true,autoRaf:false});
    window.OPTIK_LENTERA_LENIS=lenis;
    if(gsap){gsap.ticker.add(t=>lenis.raf(t*1000));gsap.ticker.lagSmoothing(0);}
    else{const raf=t=>{lenis.raf(t);requestAnimationFrame(raf)};requestAnimationFrame(raf);}
    if(ST)lenis.on("scroll",ST.update);
   }catch(e){console.warn("[OPTIK LENTERA] Lenis fallback to native scroll",e);lenis=null;}
  }
  if(!gsap)return;
  if(ST)gsap.registerPlugin(ST);
  const marquee=document.querySelector(".ol-marquee-track");
  if(marquee){const distance=Math.max(1,marquee.scrollWidth/2);gsap.to(marquee,{x:-distance,duration:Math.max(22,distance/34),ease:"none",repeat:-1});}
  const intro=gsap.timeline({defaults:{ease:"power3.out"}});
  intro.from(".hero .eyebrow",{y:18,opacity:0,duration:.7})
   .from(".hero h1",{y:34,opacity:0,duration:1},"-=.42")
   .from(".heroCopy>p",{y:20,opacity:0,duration:.75},"-=.58")
   .from(".heroActions .btn",{y:16,opacity:0,duration:.55,stagger:.12},"-=.48")
   .from(".heroNote",{opacity:0,x:-18,duration:.6},"-=.3")
   .from(".heroPhotoFrame",{scale:.92,y:28,opacity:0,duration:1.15},"-=1.15")
   .from(".heroStamp",{y:20,opacity:0,rotation:-5,duration:.65},"-=.6")
   .from(".heroOrbit",{scale:.65,opacity:0,duration:.7},"-=.5");
  if(ST){
   gsap.utils.toArray(".trustitem").forEach((el,i)=>gsap.from(el,{scrollTrigger:{trigger:el,start:"top 88%",once:true},y:22,opacity:0,duration:.65,delay:i*.07}));
   gsap.utils.toArray(".sectionHead,.trackGrid>div:first-child,.reviewBox,.footerTop").forEach(el=>gsap.from(el,{scrollTrigger:{trigger:el,start:"top 86%",once:true},y:32,opacity:0,duration:.8,ease:"power2.out"}));
   gsap.utils.toArray(".service,.eduCard,.inspireNote,.inspireMain").forEach((el,i)=>gsap.from(el,{scrollTrigger:{trigger:el,start:"top 90%",once:true},y:30,opacity:0,duration:.7,delay:(i%3)*.09,ease:"power2.out"}));
   const photo=document.querySelector(".heroPhoto");
   if(photo&&innerWidth>800)gsap.to(photo,{yPercent:8,ease:"none",scrollTrigger:{trigger:".hero",start:"top top",end:"bottom top",scrub:.7}});
   const nav=document.querySelector(".nav");
   if(nav)ST.create({start:80,onUpdate:s=>nav.classList.toggle("ol-nav-scrolled",s.scroll()>80)});
  }
  const grid=document.getElementById("productGrid");
  if(grid){
   const seen=new WeakSet();
   const animate=()=>{const fresh=[...grid.querySelectorAll(".product")].filter(el=>{if(seen.has(el))return false;seen.add(el);return true;});
    if(fresh.length)gsap.fromTo(fresh,{y:22,opacity:0,scale:.99},{y:0,opacity:1,scale:1,duration:.58,stagger:.055,ease:"power2.out",clearProps:"transform,opacity"});};
   animate();new MutationObserver(()=>requestAnimationFrame(animate)).observe(grid,{childList:true});
  }
  if(ST){ST.refresh();addEventListener("load",()=>ST.refresh(),{once:true});}
 }
 if(document.readyState==="loading")document.addEventListener("DOMContentLoaded",init,{once:true});else init();
})();