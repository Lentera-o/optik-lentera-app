/* OPTIK LENTERA — GSAP + Lenis motion layer.
   Presentation only: no catalog, API, tracking, or transaction logic is changed. */
(function(){
 "use strict";
 const reduce=window.matchMedia&&window.matchMedia("(prefers-reduced-motion: reduce)").matches;
 function init(){
  const gsap=window.gsap, ScrollTrigger=window.ScrollTrigger, Lenis=window.Lenis;
  if(reduce||!gsap)return;
  if(ScrollTrigger)gsap.registerPlugin(ScrollTrigger);
  let lenis=null;
  /* Smooth wheel/trackpad scrolling; keep native touch scrolling on phones. */
  if(typeof Lenis==="function"){
   try{
    lenis=new Lenis({duration:1.05,smoothWheel:true,syncTouch:false,wheelMultiplier:.9,anchors:true,autoRaf:false});
    window.OPTIK_LENTERA_LENIS=lenis;
    gsap.ticker.add(t=>lenis.raf(t*1000));
    gsap.ticker.lagSmoothing(0);
    if(ScrollTrigger)lenis.on("scroll",ScrollTrigger.update);
   }catch(err){console.warn("[OPTIK LENTERA] Lenis tidak aktif; memakai scroll bawaan.",err);}
  }
  const heroCopy=document.querySelector(".heroGrid>div:first-child");
  const heroVisual=document.querySelector(".heroVisual");
  const intro=gsap.timeline({defaults:{ease:"power3.out"}});
  if(heroCopy){
   intro.from(heroCopy.querySelector(".eyebrow"),{y:18,opacity:0,duration:.65})
    .from(heroCopy.querySelector("h1"),{y:28,opacity:0,duration:.85},"-=.35")
    .from(heroCopy.querySelector("p"),{y:16,opacity:0,duration:.65},"-=.48")
    .from(heroCopy.querySelector(".heroActions"),{y:14,opacity:0,duration:.5},"-=.4")
    .from(heroCopy.querySelector(".heroNote"),{x:-14,opacity:0,duration:.5},"-=.3");
  }
  if(heroVisual){
   intro.from(heroVisual.querySelector(".heroPhoto"),{scale:.94,y:22,opacity:0,duration:1},"-=.9")
    .from(heroVisual.querySelector(".heroMiniGallery"),{y:16,opacity:0,duration:.55},"-=.55")
    .from(heroVisual.querySelector(".heroStamp"),{y:14,opacity:0,rotation:-3,duration:.55},"-=.4");
  }
  if(ScrollTrigger){
   gsap.utils.toArray(".trustitem,.sectionHead,.trackGrid>div:first-child,.reviewBox,.footerTop").forEach((el,i)=>{
    gsap.from(el,{scrollTrigger:{trigger:el,start:"top 88%",once:true},y:22,opacity:0,duration:.65,delay:(i%3)*.05,ease:"power2.out"});
   });
   gsap.utils.toArray(".service,.eduCard,.inspireNote,.inspireMain").forEach((el,i)=>{
    gsap.from(el,{scrollTrigger:{trigger:el,start:"top 91%",once:true},y:20,opacity:0,duration:.6,delay:(i%3)*.06,ease:"power2.out"});
   });
   const nav=document.querySelector(".nav");
   if(nav)ScrollTrigger.create({start:80,onUpdate:self=>nav.classList.toggle("ol-nav-scrolled",self.scroll()>80)});
  }
  /* Animate product cards when the existing catalog renderer inserts them. */
  const grid=document.getElementById("productGrid");
  if(grid){
   const seen=new WeakSet();
   const animate=()=>{
    const fresh=Array.from(grid.querySelectorAll(".product")).filter(el=>{if(seen.has(el))return false;seen.add(el);return true;});
    if(fresh.length)gsap.fromTo(fresh,{y:18,opacity:0},{y:0,opacity:1,duration:.48,stagger:.045,ease:"power2.out",clearProps:"transform,opacity"});
   };
   animate();
   new MutationObserver(()=>requestAnimationFrame(animate)).observe(grid,{childList:true});
  }
  if(ScrollTrigger){ScrollTrigger.refresh();window.addEventListener("load",()=>ScrollTrigger.refresh(),{once:true});}
 }
 if(document.readyState==="loading")document.addEventListener("DOMContentLoaded",init,{once:true});else init();
})();