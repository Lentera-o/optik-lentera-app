using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace OptikLentera.Win7
{
    internal static class SharedApi
    {
        private const string DefaultUrl = "https://script.google.com/macros/s/AKfycbxmsqzBvZyF36NernbNuG9nV3EC3BbuoBENuu868_ORjwzONT_W_AzNF-os99Q9Org/exec";
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 2000000 };
        private static readonly Dictionary<string, Tuple<DateTime, List<Dictionary<string, string>>>> Cache =
            new Dictionary<string, Tuple<DateTime, List<Dictionary<string, string>>>>(StringComparer.OrdinalIgnoreCase);
        private static readonly object CacheLock = new object();
        public static string LastError { get; private set; }
        public static bool IsOnline { get; private set; }
        public static string StatusText
        {
            get
            {
                if (!IsConfigured) return "OFFLINE • Kunci API belum terpasang pada aplikasi";
                if (IsOnline) return "ONLINE • Terhubung ke database bersama Android / Google Sheets";
                return "OFFLINE • " + (String.IsNullOrWhiteSpace(LastError) ? "Belum ada koneksi API yang berhasil" : LastError);
            }
        }

        public static bool IsConfigured
        {
            get
            {
                var key = ApiKey;
                return key.Length >= 32 && key != "__OL_APP_API_KEY__";
            }
        }

        private static string ApiKey
        {
            get { return (ConfigurationManager.AppSettings["OL_APP_API_KEY"] ?? "").Trim(); }
        }

        private static string Endpoint
        {
            get { return ConfigurationManager.AppSettings["OL_APPS_SCRIPT_URL"] ?? DefaultUrl; }
        }

        public static List<Dictionary<string, string>> ReadTable(string sheetName)
        {
            lock (CacheLock)
            {
                Tuple<DateTime, List<Dictionary<string, string>>> cached;
                if (Cache.TryGetValue(sheetName, out cached) &&
                    DateTime.UtcNow - cached.Item1 < TimeSpan.FromSeconds(45))
                    return new List<Dictionary<string, string>>(cached.Item2);
            }

            var response = Send("readTable", new Dictionary<string, object> { { "sheetName", sheetName } }, Guid.NewGuid().ToString("N"));
            var rows = new List<Dictionary<string, string>>();
            object rawRows;
            if (response.TryGetValue("rows", out rawRows))
            {
                var list = rawRows as IEnumerable;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        var source = item as Dictionary<string, object>;
                        if (source == null) continue;
                        var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var pair in source)
                            row[pair.Key] = pair.Value == null ? "" : Convert.ToString(pair.Value, System.Globalization.CultureInfo.InvariantCulture);
                        rows.Add(row);
                    }
                }
            }

            lock (CacheLock) Cache[sheetName] = Tuple.Create(DateTime.UtcNow, rows);
            return rows;
        }

        public static Dictionary<string, object> Send(string action, Dictionary<string, object> data, string requestId)
        {
            if (!IsConfigured) throw new InvalidOperationException("Kunci koneksi API belum disertakan pada aplikasi Windows.");
            var payload = new Dictionary<string, object>
            {
                { "action", action },
                { "apiKey", ApiKey },
                { "requestId", requestId ?? Guid.NewGuid().ToString("N") },
                { "data", data ?? new Dictionary<string, object>() }
            };
            try
            {
                var bytes = Encoding.UTF8.GetBytes(Json.Serialize(payload));
                var request = (HttpWebRequest)WebRequest.Create(Endpoint);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";
                request.Accept = "application/json";
                request.ContentLength = bytes.Length;
                request.Timeout = 25000;
                request.ReadWriteTimeout = 25000;
                request.AllowAutoRedirect = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (var stream = request.GetRequestStream()) stream.Write(bytes, 0, bytes.Length);

                string body;
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    body = reader.ReadToEnd();

                var result = Json.DeserializeObject(body) as Dictionary<string, object>;
                if (result == null) throw new InvalidOperationException("Respons API bukan JSON objek yang valid.");
                object ok;
                if (!result.TryGetValue("ok", out ok) || !Convert.ToBoolean(ok))
                {
                    object error;
                    var message = result.TryGetValue("error", out error) ? Convert.ToString(error) : "Permintaan API gagal.";
                    throw new InvalidOperationException(message);
                }
                IsOnline = true;
                LastError = null;
                // Clear the exact API table names used by readTable. The display
                // labels ("Data pesanan"/"Data pembayaran") are not valid API keys.
                if (action == "createOrder" || action == "updateOrderStatus")
                    Invalidate("DATA_PESANAN");
                else if (action == "createPayment")
                {
                    Invalidate("DATA_PEMBAYARAN");
                    Invalidate("DATA_PESANAN"); // payment also changes paid/remaining/status on the order
                }
                else if (action == "saveExamination" || action == "uploadExaminationPdf")
                    Invalidate("DATA_PEMERIKSAAN");
                return result;
            }
            catch (Exception ex)
            {
                IsOnline = false;
                LastError = ex.Message;
                throw;
            }
        }

        public static void Invalidate(string sheetName)
        {
            if (String.IsNullOrEmpty(sheetName)) return;
            lock (CacheLock) Cache.Remove(sheetName);
        }

        private static string NormalizeHeader(string value)
        {
            if (String.IsNullOrWhiteSpace(value)) return "";
            var result = new StringBuilder();
            foreach (var ch in value.Trim().ToLowerInvariant())
                if (Char.IsLetterOrDigit(ch)) result.Append(ch);
            return result.ToString();
        }

        public static string Text(Dictionary<string, string> row, params string[] names)
        {
            if (row == null || names == null) return "";
            foreach (var name in names)
            {
                string value;
                if (row.TryGetValue(name, out value) && !String.IsNullOrWhiteSpace(value)) return value.Trim();
            }

            // Header Google Sheets kadang berbeda pada spasi, titik, garis miring,
            // kapitalisasi, atau tanda baca. Cocokkan juga bentuk normalisasinya.
            var normalizedNames = new HashSet<string>(names.Select(NormalizeHeader), StringComparer.OrdinalIgnoreCase);
            foreach (var pair in row)
                if (normalizedNames.Contains(NormalizeHeader(pair.Key)) && !String.IsNullOrWhiteSpace(pair.Value))
                    return pair.Value.Trim();
            return "";
        }

        // Fallback for older live Sheets whose labels contain the same business terms
        // but arrange them differently (for example "SPH OD" instead of "OD SPH").
        public static string TextByTokens(Dictionary<string, string> row, params string[] tokens)
        {
            if (row == null || tokens == null || tokens.Length == 0) return "";
            var wanted = tokens.Select(NormalizeHeader).Where(x => x.Length > 0).ToArray();
            foreach (var pair in row)
            {
                var header = NormalizeHeader(pair.Key);
                if (String.IsNullOrWhiteSpace(pair.Value)) continue;
                if (wanted.All(token => header.Contains(token))) return pair.Value.Trim();
            }
            return "";
        }

        public static decimal MoneyByTokens(Dictionary<string, string> row, params string[] tokens)
        {
            return ParseMoney(TextByTokens(row, tokens));
        }

        private static decimal ParseMoney(string value)
        {
            if (String.IsNullOrWhiteSpace(value)) return 0;
            var digits = new StringBuilder();
            foreach (var ch in value) if (Char.IsDigit(ch) || ch == '-') digits.Append(ch);
            decimal amount;
            return Decimal.TryParse(digits.ToString(), System.Globalization.NumberStyles.Integer,
                System.Globalization.CultureInfo.InvariantCulture, out amount) ? amount : 0;
        }

        public static decimal Money(Dictionary<string, string> row, params string[] names)
        {
            return ParseMoney(Text(row, names));
        }
    }
}