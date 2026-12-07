/**
 * OPTIK LENTERA — WEBSITE CATALOG SERVICE (standalone Apps Script project)
 *
 * This is intentionally a SEPARATE Apps Script project. It creates its own
 * catalogue spreadsheet and Drive folder; it does not edit operational tabs,
 * orders, payments, invoices, receipts, or the desktop API.
 *
 * Script Properties required before deployment:
 *   OL_CATALOG_ADMIN_PIN = a long private PIN/password (at least 12 chars)
 *
 * Deploy as Web App, execute as: Me, access: Anyone.
 * Public GET: ?action=catalog
 * Admin UI:   ?page=admin
 *
 * Admin mutations run through google.script.run inside the Apps Script page;
 * the PIN is checked server-side and is never stored in the public storefront.
 */

const OL_CATALOG_SHEET_PROP = 'OL_CATALOG_SPREADSHEET_ID';
const OL_CATALOG_FOLDER_PROP = 'OL_CATALOG_DRIVE_FOLDER_ID';
const OL_CATALOG_HEADERS = ['ID','Nama Produk','Kategori','Deskripsi','Harga','Foto URL','Foto File ID','Status','Diperbarui','Galeri Foto JSON','Galeri Foto File IDs JSON','Pilihan Warna'];

function doGet(e) {
  const params = (e && e.parameter) || {};
  if (params.page === 'admin') {
    return HtmlService.createHtmlOutputFromFile('CATALOG_ADMIN')
      .setTitle('Admin Katalog — OPTIK LENTERA')
      .addMetaTag('viewport', 'width=device-width, initial-scale=1');
  }
  if (params.action === 'catalog') {
    const payload = JSON.stringify({ ok:true, products: olCatalogPublic_(), updatedAt:new Date().toISOString() });
    const callback = String(params.callback || '');
    if (callback && /^[A-Za-z_$][0-9A-Za-z_$\.]*$/.test(callback)) {
      return ContentService.createTextOutput(callback + '(' + payload + ');')
        .setMimeType(ContentService.MimeType.JAVASCRIPT);
    }
    return ContentService.createTextOutput(payload).setMimeType(ContentService.MimeType.JSON);
  }
  return ContentService.createTextOutput(JSON.stringify({
    ok:true, service:'OPTIK LENTERA Catalog', status:'ready',
    adminUrl:'?page=admin', catalogUrl:'?action=catalog'
  })).setMimeType(ContentService.MimeType.JSON);
}

function olCatalogPublic_() {
  const sh = olCatalogSheet_();
  const values = sh.getDataRange().getValues();
  if (values.length < 2) return [];
  const headers = values[0].map(String);
  return values.slice(1).filter(r => String(r[7] || '') === 'Tampil').map(r => {
    const o = {};
    headers.forEach((h,i) => o[h] = r[i] instanceof Date ? r[i].toISOString() : r[i]);
    return {
      id:String(o.ID || ''), name:String(o['Nama Produk'] || ''),
      category:String(o.Kategori || ''), description:String(o.Deskripsi || ''),
      price:Number(o.Harga || 0), imageUrl:olCatalogImageUrl_(String(o['Foto File ID'] || ''), String(o['Foto URL'] || '')),
      imageUrls:olCatalogParseGallery_(o['Galeri Foto JSON'], olCatalogImageUrl_(String(o['Foto File ID'] || ''), String(o['Foto URL'] || ''))),
      colors:String(o['Pilihan Warna'] || '').split(',').map(x=>x.trim()).filter(Boolean), updatedAt:o.Diperbarui || ''
    };
  });
}

function catalogAdminLogin(pin) {
  const expected = PropertiesService.getScriptProperties().getProperty('OL_CATALOG_ADMIN_PIN') || '';
  return Boolean(expected && expected.length >= 12 && olConstantTimeEqual_(String(pin || ''), expected));
}

function catalogAdminList(pin) {
  olRequireCatalogAdmin_(pin);
  const sh = olCatalogSheet_();
  const rows = sh.getDataRange().getValues();
  if (rows.length < 2) return [];
  return rows.slice(1).filter(r => r[0]).map(r => ({
    id:String(r[0]), name:String(r[1] || ''), category:String(r[2] || ''),
    description:String(r[3] || ''), price:Number(r[4] || 0),
    imageUrl:olCatalogImageUrl_(String(r[6] || ''), String(r[5] || '')), imageFileId:String(r[6] || ''),
    imageUrls:olCatalogParseGallery_(r[9], olCatalogImageUrl_(String(r[6] || ''), String(r[5] || ''))), imageFileIds:(()=>{try{return JSON.parse(String(r[10]||'[]'))}catch(e){return []}})(),
    colors:String(r[11] || '').split(',').map(x=>x.trim()).filter(Boolean), status:String(r[7] || 'Tampil'), updatedAt:r[8] instanceof Date ? r[8].toISOString() : String(r[8] || '')
  }));
}

function catalogAdminSave(pin, product) {
  olRequireCatalogAdmin_(pin);
  if (!product || !String(product.name || '').trim()) throw new Error('Nama produk wajib diisi.');
  const name = String(product.name).trim().slice(0,120);
  const category = String(product.category || 'Frame').trim().slice(0,40);
  const description = String(product.description || '').trim().slice(0,1200);
  const price = Math.max(0, Math.round(Number(product.price) || 0));
  let id = String(product.id || '').trim();
  const sh = olCatalogSheet_();
  const data = sh.getDataRange().getValues();
  let row = -1;
  if (id) for (let i=1;i<data.length;i++) if (String(data[i][0]) === id) { row=i+1; break; }
  if (!id) id = Utilities.getUuid();
  let imageUrl = String(product.imageUrl || '');
  let imageFileId = String(product.imageFileId || '');
  let gallery = Array.isArray(product.imageUrls) ? product.imageUrls.slice(0,5).map(String) : [];
  let galleryFileIds = Array.isArray(product.imageFileIds) ? product.imageFileIds.slice(0,5).map(String) : [];
  const colors = String(product.colors || '').split(',').map(x=>x.trim()).filter(Boolean).slice(0,12).join(', ');
  if (product.imageDataUrl) {
    const match = String(product.imageDataUrl).match(/^data:(image\/(?:jpeg|png|webp));base64,([A-Za-z0-9+/=]+)$/);
    if (!match) throw new Error('Foto harus JPG, PNG, atau WEBP.');
    const bytes = Utilities.base64Decode(match[2]);
    if (bytes.length > 2 * 1024 * 1024) throw new Error('Ukuran foto maksimal 2 MB.');
    const ext = match[1] === 'image/png' ? 'png' : (match[1] === 'image/webp' ? 'webp' : 'jpg');
    const blob = Utilities.newBlob(bytes, match[1], id + '.' + ext);
    const file = olCatalogFolder_().createFile(blob);
    file.setSharing(DriveApp.Access.ANYONE_WITH_LINK, DriveApp.Permission.VIEW);
    imageUrl = olCatalogImageUrl_(file.getId(), '');
    imageFileId = file.getId();
    gallery = [imageUrl];
    galleryFileIds = [imageFileId];
  }
  if (Array.isArray(product.imageDataUrls)) {
    gallery = [];
    galleryFileIds = [];
    product.imageDataUrls.slice(0,5).forEach((dataUrl, index) => {
      const match = String(dataUrl).match(/^data:(image\/(?:jpeg|png|webp));base64,([A-Za-z0-9+/=]+)$/);
      if (!match) throw new Error('Foto ke-' + (index+1) + ' harus JPG, PNG, atau WEBP.');
      const bytes = Utilities.base64Decode(match[2]);
      if (bytes.length > 2 * 1024 * 1024) throw new Error('Setiap foto maksimal 2 MB.');
      const ext = match[1] === 'image/png' ? 'png' : (match[1] === 'image/webp' ? 'webp' : 'jpg');
      const file = olCatalogFolder_().createFile(Utilities.newBlob(bytes, match[1], id + '-' + (index+1) + '.' + ext));
      file.setSharing(DriveApp.Access.ANYONE_WITH_LINK, DriveApp.Permission.VIEW);
      gallery.push(olCatalogImageUrl_(file.getId(), ''));
      galleryFileIds.push(file.getId());
    });
    imageUrl = gallery[0] || '';
    imageFileId = galleryFileIds[0] || '';
  }
  if (!gallery.length && imageUrl) gallery = [imageUrl];
  if (!galleryFileIds.length && imageFileId) galleryFileIds = [imageFileId];
  const record = [id,name,category,description,price,imageUrl,imageFileId,
    String(product.status || 'Tampil') === 'Sembunyi' ? 'Sembunyi' : 'Tampil',new Date(),JSON.stringify(gallery),JSON.stringify(galleryFileIds),colors];
  if (row > 0) sh.getRange(row,1,1,record.length).setValues([record]);
  else sh.appendRow(record);
  return {ok:true,id:id};
}

function catalogAdminSetStatus(pin, id, status) {
  olRequireCatalogAdmin_(pin);
  const sh = olCatalogSheet_();
  const values = sh.getDataRange().getValues();
  for (let i=1;i<values.length;i++) if (String(values[i][0]) === String(id)) {
    sh.getRange(i+1,8).setValue(status === 'Sembunyi' ? 'Sembunyi' : 'Tampil');
    sh.getRange(i+1,9).setValue(new Date());
    return {ok:true};
  }
  throw new Error('Produk tidak ditemukan.');
}

function catalogAdminDelete(pin, id) {
  olRequireCatalogAdmin_(pin);
  const sh = olCatalogSheet_();
  const values = sh.getDataRange().getValues();
  for (let i=1;i<values.length;i++) if (String(values[i][0]) === String(id)) {
    const ids = (()=>{try{return JSON.parse(String(values[i][10]||'[]'))}catch(e){return [String(values[i][6]||'')].filter(Boolean)}})();
    sh.deleteRow(i+1);
    ids.forEach(fileId=>{try{DriveApp.getFileById(fileId).setTrashed(true)}catch(e){}});
    return {ok:true};
  }
  throw new Error('Produk tidak ditemukan.');
}


/**
 * Return a browser-friendly Drive thumbnail URL.
 * Prefer the stored file ID so older catalogue rows are repaired on read,
 * even if their saved URL used the less reliable uc?export=view format.
 */
function olCatalogParseGallery_(raw, fallbackUrl) {
  let list = [];
  try { list = JSON.parse(String(raw || '[]')); } catch (e) {}
  if (!Array.isArray(list)) list = [];
  list = list.map(String).filter(Boolean).slice(0,5);
  if (!list.length && fallbackUrl) list = [fallbackUrl];
  return list;
}

function olCatalogImageUrl_(fileId, fallbackUrl) {
  let id = String(fileId || '').trim();
  if (!id && fallbackUrl) {
    const url = String(fallbackUrl);
    const match = url.match(/[?&]id=([A-Za-z0-9_-]+)/) || url.match(/\/file\/d\/([A-Za-z0-9_-]+)/);
    if (match) id = match[1];
  }
  if (id) return 'https://drive.google.com/thumbnail?id=' + encodeURIComponent(id) + '&sz=w1200';
  return String(fallbackUrl || '');
}

function olRequireCatalogAdmin_(pin) {
  if (!catalogAdminLogin(pin)) throw new Error('PIN admin salah atau belum dikonfigurasi.');
}
function olConstantTimeEqual_(a,b) {
  if (a.length !== b.length) return false;
  let diff=0; for (let i=0;i<a.length;i++) diff |= a.charCodeAt(i) ^ b.charCodeAt(i);
  return diff === 0;
}
function olCatalogSheet_() {
  const props = PropertiesService.getScriptProperties();
  let id = props.getProperty(OL_CATALOG_SHEET_PROP);
  let ss;
  if (id) {
    try { ss = SpreadsheetApp.openById(id); } catch (e) { ss = null; }
  }
  if (!ss) {
    ss = SpreadsheetApp.create('OPTIK LENTERA — Katalog Website');
    props.setProperty(OL_CATALOG_SHEET_PROP, ss.getId());
  }
  let sh = ss.getSheetByName('Katalog Produk');
  if (!sh) sh = ss.insertSheet('Katalog Produk');
  if (sh.getLastRow() === 0) {
    sh.getRange(1,1,1,OL_CATALOG_HEADERS.length).setValues([OL_CATALOG_HEADERS]);
    sh.setFrozenRows(1);
  }
  if (sh.getLastColumn() < OL_CATALOG_HEADERS.length) sh.getRange(1,1,1,OL_CATALOG_HEADERS.length).setValues([OL_CATALOG_HEADERS]);
  return sh;
}
function olCatalogFolder_() {
  const props = PropertiesService.getScriptProperties();
  let id = props.getProperty(OL_CATALOG_FOLDER_PROP);
  if (id) { try { return DriveApp.getFolderById(id); } catch (e) {} }
  const folder = DriveApp.createFolder('OPTIK LENTERA — Foto Katalog Website');
  props.setProperty(OL_CATALOG_FOLDER_PROP, folder.getId());
  return folder;
}
