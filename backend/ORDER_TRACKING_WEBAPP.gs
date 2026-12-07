/**
 * OPTIK LENTERA — Public order-status lookup for the customer website.
 *
 * Deploy this as a SEPARATE Apps Script Web App.
 * Script Property required: OL_SPREADSHEET_ID
 *
 * Public response contains only invoice, order status, and order date.
 * The customer must provide BOTH invoice number and the WhatsApp number
 * recorded on that order. No address, prescription, payment, or phone data
 * is ever returned to the browser.
 */

function doGet(e) {
  const params = (e && e.parameter) || {};
  const callback = String(params.callback || '');
  let result;

  try {
    if (String(params.action || '') !== 'trackStatus') {
      throw new Error('Permintaan tidak dikenal.');
    }

    const invoice = olTrackClean_(params.invoice, 80);
    const phone = olTrackPhone_(params.phone);
    if (!invoice || !phone) {
      result = { ok: true, found: false, message: 'Isi nomor invoice dan nomor WhatsApp yang terdaftar.' };
    } else {
      const spreadsheetId = String(PropertiesService.getScriptProperties().getProperty('OL_SPREADSHEET_ID') || '').trim();
      if (!spreadsheetId) throw new Error('Database belum dikonfigurasi.');

      const sheet = SpreadsheetApp.openById(spreadsheetId).getSheetByName('DATA_PESANAN');
      if (!sheet) throw new Error('Data pesanan belum tersedia.');
      const values = sheet.getDataRange().getDisplayValues();
      if (values.length < 2) {
        result = { ok: true, found: false, message: 'Nomor invoice atau WhatsApp tidak cocok. Periksa kembali data yang dimasukkan.' };
      } else {
        const headers = values[0].map(olTrackHeader_);
        const invoiceCol = olTrackColumn_(headers, ['noinvoice','nomorinvoice','invoice','invoiceid','nomortagihan','nofaktur']);
        const phoneCol = olTrackColumn_(headers, ['nomorhpwhatsapp','nowhatsapp','nomorwhatsapp','nowa','whatsapp','nomorhpwa','nohpwa','nomortelepon','notelp','phone','mobile']);
        const statusCol = olTrackColumn_(headers, ['statuspengerjaan','statuspesanan','statusorder','status']);
        const dateCol = olTrackColumn_(headers, ['tanggalpesanan','tanggalorder','tanggal','captimestamp','timestamp','capwaktu']);

        if (invoiceCol < 0 || phoneCol < 0 || statusCol < 0) {
          throw new Error('Kolom invoice, WhatsApp, atau status belum lengkap di DATA_PESANAN.');
        }

        let match = null;
        const wantedInvoice = olTrackInvoice_(invoice);
        for (let i = values.length - 1; i >= 1; i--) {
          if (olTrackInvoice_(values[i][invoiceCol]) !== wantedInvoice) continue;
          if (olTrackPhone_(values[i][phoneCol]) !== phone) continue;
          match = values[i];
          break;
        }

        if (!match) {
          result = { ok: true, found: false, message: 'Nomor invoice atau WhatsApp tidak cocok. Periksa kembali data yang dimasukkan.' };
        } else {
          const status = String(match[statusCol] || '').trim() || 'Pesanan sedang diproses';
          const date = dateCol < 0 ? '' : String(match[dateCol] || '').trim();
          result = { ok: true, found: true, invoice: String(match[invoiceCol] || '').trim(), status: status, date: date };
        }
      }
    }
  } catch (error) {
    console.error(error && error.stack ? error.stack : error);
    result = { ok: false, found: false, message: 'Layanan pelacakan sedang tidak tersedia. Silakan coba kembali.' };
  }

  const json = JSON.stringify(result);
  if (callback && /^[A-Za-z_$][0-9A-Za-z_$]{0,60}$/.test(callback)) {
    return ContentService.createTextOutput(callback + '(' + json + ');')
      .setMimeType(ContentService.MimeType.JAVASCRIPT);
  }
  return ContentService.createTextOutput(json).setMimeType(ContentService.MimeType.JSON);
}

function olTrackClean_(value, maxLength) {
  return String(value || '').trim().replace(/[\r\n\t]/g, '').slice(0, maxLength);
}

function olTrackHeader_(value) {
  return String(value || '').toLowerCase().replace(/[^a-z0-9]/g, '');
}

function olTrackColumn_(headers, aliases) {
  for (const alias of aliases) {
    const index = headers.indexOf(alias);
    if (index >= 0) return index;
  }
  return -1;
}

function olTrackInvoice_(value) {
  return String(value || '').toLowerCase().replace(/[^a-z0-9]/g, '');
}

function olTrackPhone_(value) {
  let digits = String(value || '').replace(/\D/g, '');
  if (digits.startsWith('00')) digits = digits.slice(2);
  if (digits.startsWith('62')) digits = '62' + digits.slice(2).replace(/^0+/, '');
  else if (digits.startsWith('0')) digits = '62' + digits.slice(1);
  else if (digits.startsWith('8')) digits = '62' + digits;
  return digits;
}
