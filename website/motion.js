/* OPTIK LENTERA — GSAP + Lenis motion layer.
   Presentation only: catalog, API, tracking, and transaction logic remain untouched. */
(function(){
 "use strict";
 const reduce=window.matchMedia&&window.matchMedia("(prefers-reduced-motion: reduce)").matches;
 function init(){
  const gsap=window.gsap, ScrollTrigger=window.ScrollTrigger, Lenis=window.Lenis;
  if(reduce||!gsap)return;
  if(ScrollTrigger)gsap.registerPlugin(ScrollTrigger);
  if(typeof Lenis==="function"){
   try{
    const lenis=new Lenis({duration:1.05,smoothWheel:true,syncTouch:false,wheelMultiplier:.9,anchors:true,autoRaf:false});
    window.OPTIK_LENTERA_LENIS=lenis;
    gsap.ticker.add(t=>lenis.raf(t*1000));
    gsap.ticker.lagSmoothing(0);
    if(ScrollTrigger)lenis.on("scroll",ScrollTrigger.update);
   }catch(err){console.warn("[OPTIK LENTERA] Lenis fallback to native scroll.",err);}
  }
  const intro=gsap.timeline({defaults:{ease:"power3.out"}});
  const add=(selector,vars,position)=>{
   const el=document.querySelector(selector);
   if(el)intro.from(el,vars,position);
  };
  add(".hero .eyebrow",{y:16,opacity:0,duration:.6});
  add(".hero h1",{y:26,opacity:0,duration:.8},"-=.32");
  add(".heroGrid>div:first-child p",{y:15,opacity:0,duration:.6},"-=.42");
  add(".heroVisual .heroPhoto",{scale:.95,y:18,opacity:0,duration:.9},"-=.7");
  add(".heroVisual .heroMiniGallery",{y:14,opacity:0,duration:.5},"-=.45");
  add(".heroVisual .heroStamp",{y:12,opacity:0,rotation:-3,duration:.5},"-=.35");
  if(ScrollTrigger){
   gsap.utils.toArray(".trustitem,.sectionHead,.trackGrid>div:first-child,.reviewBox,.footerTop").forEach((el,i)=>{
    gsap.from(el,{scrollTrigger:{trigger:el,start:"top 88%",once:true},y:20,opacity:0,duration:.62,delay:(i%3)*.05,ease:"power2.out"});
   });
   gsap.utils.toArray(".service,.eduCard,.inspireNote,.inspireMain").forEach((el,i)=>{
    gsap.from(el,{scrollTrigger:{trigger:el,start:"top 91%",once:true},y:18,opacity:0,duration:.58,delay:(i%3)*.05,ease:"power2.out"});
   });
   const nav=document.querySelector(".nav");
   if(nav)ScrollTrigger.create({start:80,onUpdate:self=>nav.classList.toggle("ol-nav-scrolled",self.scroll()>80)});
  }
  const grid=document.getElementById("productGrid");
  if(grid){
   const seen=new WeakSet();
   const animate=()=>{
    const fresh=Array.from(grid.querySelectorAll(".product")).filter(el=>{if(seen.has(el))return false;seen.add(el);return true;});
    if(fresh.length)gsap.fromTo(fresh,{y:16,opacity:0},{y:0,opacity:1,duration:.45,stagger:.04,ease:"power2.out",clearProps:"transform,opacity"});
   };
   animate();
   new MutationObserver(()=>requestAnimationFrame(animate)).observe(grid,{childList:true});
  }
  if(ScrollTrigger){ScrollTrigger.refresh();window.addEventListener("load",()=>ScrollTrigger.refresh(),{once:true});}
 }
 if(document.readyState==="loading")document.addEventListener("DOMContentLoaded",init,{once:true});else init();
})();