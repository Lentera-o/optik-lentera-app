// URL Web App Apps Script katalog OPTIK LENTERA.
// PIN admin tidak disimpan di file publik ini.
window.OL_CATALOG_API_URL = "https://script.google.com/macros/s/AKfycbw9DJuKDpkno3aJ7pPOU1TBujZrK6V3lEBREI5xYPi7DQZUAGOJOSW6VJ-KRqCDYVz1fA/exec";
window.OL_WHATSAPP_NUMBER = "6285893128257";
window.OL_MAPS_URL = "https://share.google/KBAcudILaiIoo6Qon";
window.OL_TRACKING_API_URL = "https://script.google.com/macros/s/AKfycbxmsqzBvZyF36NernbNuG9nV3EC3BbuoBENuu868_ORjwzONT_W_AzNF-os99Q9Org/exec";

// Tema feminin premium. Hanya mengubah presentasi; katalog, harga, WhatsApp,
// Maps, dan endpoint pelacakan pesanan di atas tetap dipertahankan.
(function () {
  const css = `
    :root {
      --ol-readable-ink:#49383d; --ol-readable-muted:#6f5c60;
      --ink:#33272b; --ink2:#49383d; --gold:#b77e86; --gold2:#e8c1c7;
      --cream:#fbf5f3; --paper:#fffdfc; --muted:#8c7b7d;
      --line:rgba(183,126,134,.28);
    }
    body { background:var(--cream); color:var(--ink); font-family:"DM Sans",ui-sans-serif,system-ui,sans-serif; }
    h1,h2,h3,.brandname,.product h3,.service h3,.reviewBox h2,.eduCard h3,.inspireMain blockquote { font-family:"Cormorant Garamond",Georgia,serif!important; }
    p,.detailDesc,.trackHelp,.copyright,.product p,.service p,.sectionHead p,.eduCard p,.inspireNote p { color:#65565a; }
    input,select,textarea { color:#382d31!important; background:#fff!important; border-color:#c9aeb1!important; }
    input::placeholder,textarea::placeholder { color:#78696c!important; opacity:1; }
    label { color:#49383d!important; }
    .trackCard label { color:#49383d!important; }
    .trackResult { color:#49383d!important; border:1px solid #d9bfc2; }
    .chip { color:#59464b; }
    .productCat,.detail,.eduCard summary { color:#87545e; }
    .mobileDock a { color:#59464b; }
    .mobileDock a span { color:#87545e; }
    .footer p,.footerLinks,.copyright { color:#e1d2d2; }
    .topline { background:#6f4d54; color:#f8e9e9; }
    .nav { background:rgba(255,250,248,.96); border-bottom:1px solid #ead8d8; box-shadow:0 8px 24px rgba(78,49,56,.08); }
    .brand { color:#49383d; }
    .brandmark { color:#a66e77; border-color:#c99aa1; }
    .brandname { color:#49383d; }
    .brandtag { color:#9a7e82; }
    .navlinks { color:#624e52; }
    .navlinks a:hover { color:#a66e77; }
    .menu { color:#624e52; border-color:#e5cfd1; }
    .navcta,.btn { background:#bd8790; border-color:#bd8790; color:#fffaf9; }
    .navcta:hover,.btn:hover { background:#a96f79; border-color:#a96f79; color:#fff; }
    .btn.outline { background:transparent; border-color:#e5bdc3; color:#fff3f3; }
    .btn.dark { background:#49383d; border-color:#49383d; color:#fff4f2; }
    .hero {
      background:
        radial-gradient(ellipse at 76% 35%,rgba(255,255,255,.7),transparent 34%),
        linear-gradient(120deg,#f0dfe0 0%,#f7eaea 52%,#e8d0d1 100%);
      color:#49383d;
    }
    .hero:after { color:rgba(166,110,119,.075); }
    .hero .eyebrow { color:#98636d; }
    .hero h1 { color:#49383d; }
    .hero h1 em { color:#a96f79; }
    .hero p { color:#705c60; }
    .heroNote { color:#8a7075; }
    .heroNote:before { background:#bd8790; }
    .heroPhoto { border-color:rgba(183,126,134,.48); box-shadow:0 24px 65px rgba(88,54,61,.18); }
    .heroStamp { background:#bd8790; color:#fffaf9; border-color:rgba(255,255,255,.55); }
    .trust { background:linear-gradient(90deg,#f0e3df,#fbf4f0,#f0e3df); border-color:#eadbd6; }
    .trustitem { color:#735e60; }
    .trustitem b { color:#49383d; }
    .trusticon { color:#ae7881; }
    .sectionHead h2,.product h3,.service h3,.reviewBox h2 { color:#49383d; }
    .sectionHead p,.product p,.service p,.reviewBox p { color:#827174; }
    .catalog,.education { background:#fffdfc; }
    .product { border-color:#f0e3e1; box-shadow:0 7px 24px rgba(89,58,64,.035); }
    .product:hover { box-shadow:0 16px 35px rgba(89,58,64,.11); }
    .productBody { background:linear-gradient(180deg,#fff,#fff9f7); }
    .productCat,.detail { color:#a66e77; }
    .price { color:#49383d; }
    .chip { border-color:#ead8d8; color:#735e60; background:#fffaf8; }
    .chip.active,.chip:hover { background:#74535a; border-color:#74535a; color:#fff3f2; }
    .search { border-color:#e8d5d5; background:#fffdfc; }
    .tracking { background:linear-gradient(135deg,#382d31,#4b383e); }
    .tracking h2 { color:#fff5f2; }
    .tracking .eyebrow { color:#e8c1c7; }
    .tracking p { color:#d8c7c7; }
    .trackCard { background:#fff9f6; border-top-color:#bd8790; }
    .trackRow input { border-color:#ead8d8; }
    .trackHelp { color:#927e80; }
    .trackResult { background:#f3e6e3; }
    .services { background:#f4e9e6; }
    .service { background:#fffaf8; border-color:#ead8d8; }
    .serviceIcon { color:#ae7881; }
    .service:hover { box-shadow:0 12px 28px rgba(89,58,64,.09); }
    .review { background:#efe0df; }
    .reviewBox { background:#fffaf8; border-left-color:#bd8790; }
    .footer { background:#34292d; }
    .footer .brandname { color:#fff6f2; }
    .footer .brandtag { color:#d2b8ba; }
    .footer p { color:#d0bfc0; }
    .footerLinks { color:#f0dfe0; }
    .copyright { color:#b39b9e; }
    .eduHighlight,.inspireMain { background:#49383d; border-top-color:#bd8790; }
    .eduHighlight .eyebrow,.inspireMain blockquote span { color:#efcbd0; }
    .eduCard,.inspireNote { background:#fff9f7; border-color:#ead8d8; }
    .eduNum { color:#a66e77; }
    .eduCard summary { color:#a66e77; }
    .inspiration { background:linear-gradient(135deg,#f0e0df 0%,#fbf3ef 58%,#eedfda 100%); }
    .inspireNote b { color:#654b50; }
    .inspireNote p { color:#827174; }
    .inspireButton { border-color:#bd8790; color:#a66e77; }
    .inspireButton:hover { background:#bd8790; color:#fff; }
    .productDetail { background:rgba(48,34,39,.78); }
    .detailPanel { border-color:#d4a6ac; background:#fffdfc; }
    .detailGallery { background:#f3e9e6; }
    .detailMainImg { background:#fff9f7; }
    .detailInfo h2 { color:#49383d; }
    .detailPrice { color:#a66e77; }
    .detailDesc { color:#827174; }
    .detailClose { background:#49383d; }
    .variantChoice.active { background:#49383d; color:#fff0ef; border-color:#bd8790; }
    .variantChoice.active:before { outline-color:#bd8790; }
    .mobileDock { background:rgba(255,250,248,.97); border-top:1px solid #ead8d8; box-shadow:0 -8px 24px rgba(78,49,56,.08); }
    .mobileDock a { color:#735e60; }
    .mobileDock a span { color:#a66e77; }
    .heroPhoto { animation:olRoseFloat 8s ease-in-out infinite; }
    @keyframes olRoseFloat { 0%,100%{transform:translateY(0)} 50%{transform:translateY(-7px)} }
    .product,.service,.eduCard,.inspireNote,.reviewBox { transition:transform .28s ease,box-shadow .28s ease; }
    @media (max-width:800px) {
      .navlinks { background:#fffaf8; border-bottom:1px solid #ead8d8; }
      .navlinks a { color:#624e52; border-bottom-color:rgba(183,126,134,.16); }
    }
    @media (prefers-reduced-motion:reduce) {
      .heroPhoto { animation:none!important; }
      *,*::before,*::after { transition-duration:.01ms!important; }
    }
  `;
  const style = document.createElement("style");
  style.id = "ol-feminine-premium-theme";
  style.textContent = css;
  document.head.appendChild(style);
})();
