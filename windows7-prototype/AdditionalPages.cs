using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Diagnostics;

namespace OptikLentera.Win7
{
    public partial class MainWindow
    {
        private Customer selectedWhatsAppCustomer;

        private void BuildWhatsAppPage()
        {
            LoadCustomers();
            LoadOrders();
            LoadPayments();
            var root = new StackPanel();
            var intro = MakePanel();
            var introStack = new StackPanel();
            introStack.Children.Add(new TextBlock { Text = "WHATSAPP SEMI-OTOMATIS", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brush("#292823") });
            introStack.Children.Add(new TextBlock { Text = "Pilih pelanggan untuk menyiapkan pengingat pesanan atau sisa pembayaran. Pesan tidak dikirim otomatis; petugas tetap meninjau dan menekan tombol Kirim di WhatsApp.", FontSize = 11, Foreground = Brush("#777168"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,6,0,12) });
            var grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column, RowHeaderWidth = 0, Height = 300, ItemsSource = customers, SelectionMode = DataGridSelectionMode.Single };
            grid.Columns.Add(new DataGridTextColumn { Header = "Nama pelanggan", Binding = new System.Windows.Data.Binding("Name"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            grid.Columns.Add(new DataGridTextColumn { Header = "WhatsApp", Binding = new System.Windows.Data.Binding("Phone"), Width = 155 });
            grid.Columns.Add(new DataGridTextColumn { Header = "Alamat", Binding = new System.Windows.Data.Binding("Address"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            var status = new TextBlock { Text = customers.Count + " pelanggan tersedia", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,8,0,10) };
            grid.SelectionChanged += (s, e) => { selectedWhatsAppCustomer = grid.SelectedItem as Customer; status.Text = selectedWhatsAppCustomer == null ? customers.Count + " pelanggan tersedia" : "Terpilih: " + selectedWhatsAppCustomer.Name + " • " + selectedWhatsAppCustomer.Phone; };
            var send = MakeActionButton("Buka WhatsApp & Tinjau Pesan");
            send.Margin = new Thickness(0,4,0,0);
            send.Click += (s, e) =>
            {
                var customer = selectedWhatsAppCustomer;
                if (customer == null) { status.Text = "Pilih pelanggan terlebih dahulu."; return; }
                var phone = NormalizePhone(customer.Phone);
                if (phone.Length < 9) { status.Text = "Nomor WhatsApp tidak valid. Periksa data pelanggan."; return; }
                var order = orders.Where(o => NormalizePhone(o.CustomerPhone) == phone)
                    .OrderByDescending(o => ParseDateForSort(o.Date)).FirstOrDefault();
                var message = "Halo " + customer.Name + " 👋\nKami dari OPTIK LENTERA. ";
                if (order != null)
                {
                    var paid = PaidForOrder(order);
                    var remaining = Math.Max(0, order.Total - paid);
                    message += "Kami menginformasikan pesanan Anda";
                    if (!String.IsNullOrWhiteSpace(order.InvoiceNumber)) message += " dengan nomor invoice " + order.InvoiceNumber;
                    message += ".\nTotal tagihan: Rp " + order.Total.ToString("N0") + "\nSudah dibayar: Rp " + paid.ToString("N0") + "\nSisa pembayaran: Rp " + remaining.ToString("N0") + "\n";
                }
                else message += "Terima kasih telah mempercayakan kebutuhan penglihatan Anda kepada kami.\n";
                var trackingUrl = BuildTrackingUrl(order);
                if (!String.IsNullOrWhiteSpace(trackingUrl))
                    message += "\n\nPantau status pesanan Anda melalui tautan berikut:\n" + trackingUrl;
                message += "\nJika ada pertanyaan, silakan hubungi kami. Terima kasih 🙏";
                try
                {
                    Process.Start(new ProcessStartInfo { FileName = "https://wa.me/" + (phone.StartsWith("0", StringComparison.Ordinal) ? "62" + phone.Substring(1) : phone) + "?text=" + Uri.EscapeDataString(message), UseShellExecute = true });
                    status.Text = "WhatsApp dibuka. Periksa pesan sebelum menekan Kirim.";
                }
                catch (Exception ex) { status.Text = "WhatsApp tidak dapat dibuka: " + ex.Message; }
            };
            introStack.Children.Add(grid); introStack.Children.Add(status); introStack.Children.Add(send);
            intro.Child = introStack; root.Children.Add(intro); DashboardContent.Children.Add(root);
        }

        private void NavigateStatus_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Status Pesanan";
            PageSubtitle.Text = "Buka halaman tracking website untuk melihat status pesanan pelanggan.";
            DashboardContent.Children.Clear();
            BuildStatusPage();
        }

        private void NavigateSettings_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Pengaturan";
            PageSubtitle.Text = "Koneksi database, sinkronisasi, dan informasi aplikasi desktop.";
            DashboardContent.Children.Clear();
            BuildSettingsPage();
        }

        private void BuildStatusPage()
        {
            LoadOrders();
            var root = new StackPanel();
            var panel = MakePanel();
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = "TRACKING PESANAN WEBSITE", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,5) });
            stack.Children.Add(new TextBlock { Text = "Pilih pesanan lalu buka tautan website OPTIK LENTERA. Halaman website akan langsung menampilkan pelacakan berdasarkan nomor invoice dan WhatsApp pelanggan.", FontSize = 11, Foreground = Brush("#777168"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,12) });

            var status = new TextBlock { Text = orders.Count + " pesanan tersedia", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,8,0,10) };
            var grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column, RowHeaderWidth = 0, Height = 360, ItemsSource = orders, SelectionMode = DataGridSelectionMode.Single };
            grid.Columns.Add(new DataGridTextColumn { Header = "Invoice", Binding = new System.Windows.Data.Binding("InvoiceNumber"), Width = 165 });
            grid.Columns.Add(new DataGridTextColumn { Header = "Tanggal", Binding = new System.Windows.Data.Binding("Date"), Width = 105 });
            grid.Columns.Add(new DataGridTextColumn { Header = "Pelanggan", Binding = new System.Windows.Data.Binding("CustomerName"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            grid.Columns.Add(new DataGridTextColumn { Header = "WhatsApp", Binding = new System.Windows.Data.Binding("CustomerPhone"), Width = 145 });
            grid.Columns.Add(new DataGridTextColumn { Header = "Status", Binding = new System.Windows.Data.Binding("Status"), Width = 160 });
            grid.SelectionChanged += (s, e) =>
            {
                var selected = grid.SelectedItem as Order;
                status.Text = selected == null
                    ? orders.Count + " pesanan tersedia"
                    : "Terpilih: " + selected.InvoiceNumber + " • " + selected.CustomerName;
            };

            var open = MakeActionButton("Buka Tracking Website");
            open.Margin = new Thickness(0,4,0,0);
            open.Click += (s, e) =>
            {
                var selected = grid.SelectedItem as Order;
                if (selected == null) { status.Text = "Pilih pesanan terlebih dahulu."; return; }
                var url = BuildTrackingUrl(selected);
                if (String.IsNullOrWhiteSpace(url))
                {
                    status.Text = "Tracking memerlukan nomor invoice resmi dan nomor WhatsApp pelanggan yang valid.";
                    return;
                }
                try
                {
                    Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
                    status.Text = "Halaman tracking website dibuka untuk " + selected.InvoiceNumber + ".";
                }
                catch (Exception ex) { status.Text = "Website tracking tidak dapat dibuka: " + ex.Message; }
            };

            stack.Children.Add(grid);
            stack.Children.Add(status);
            stack.Children.Add(open);
            panel.Child = stack;
            root.Children.Add(panel);
            DashboardContent.Children.Add(root);
            if (orders.Count > 0) grid.SelectedIndex = 0;
        }

        // Format nomor mengikuti aplikasi Android agar cocok dengan validasi website tracking.
        private static string PhoneForTracking(string raw)
        {
            var digits = new String((raw ?? "").Where(Char.IsDigit).ToArray());
            if (digits.StartsWith("0062", StringComparison.Ordinal)) return digits.Substring(2);
            if (digits.StartsWith("0", StringComparison.Ordinal)) return "62" + digits.Substring(1);
            if (digits.StartsWith("8", StringComparison.Ordinal)) return "62" + digits;
            return digits;
        }

        private static string BuildTrackingUrl(Order order)
        {
            if (order == null || String.IsNullOrWhiteSpace(order.InvoiceNumber) ||
                order.InvoiceNumber.IndexOf("DRAFT", StringComparison.OrdinalIgnoreCase) >= 0)
                return null;
            var phone = PhoneForTracking(order.CustomerPhone);
            if (phone.Length < 10 || phone.Length > 15) return null;
            return "https://optik-lentera.pages.dev/?invoice=" +
                Uri.EscapeDataString(order.InvoiceNumber.Trim()) +
                "&phone=" + Uri.EscapeDataString(phone) + "#tracking";
        }

        private void BuildSettingsPage()
        {
            var root = new StackPanel();
            var connection = MakePanel();
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = "KONEKSI DATABASE OPERASIONAL", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,8) });
            var state = new TextBlock { Text = SharedApi.StatusText, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = SharedApi.IsOnline ? Brush("#28633A") : Brush("#8B352B"), TextWrapping = TextWrapping.Wrap };
            stack.Children.Add(state);
            stack.Children.Add(new TextBlock { Text = "Windows membaca dan menulis data melalui Apps Script API yang sama dengan aplikasi Android. Kunci API tidak ditampilkan di layar.", FontSize = 11, Foreground = Brush("#777168"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,8,0,12) });
            var refresh = MakeActionButton("Uji koneksi & segarkan data");
            refresh.Click += (sender, args) =>
            {
                try
                {
                    SharedApi.Invalidate("DATA_PESANAN");
                    SharedApi.Invalidate("DATA_PEMBAYARAN");
                    SharedApi.Invalidate("DATA_PEMERIKSAAN");
                    LoadCustomers();
                    LoadExaminations();
                    LoadOrders();
                    LoadPayments();
                    state.Text = SharedApi.StatusText + " • Data berhasil dimuat ulang.";
                    state.Foreground = SharedApi.IsOnline ? Brush("#28633A") : Brush("#8B352B");
                }
                catch (Exception ex)
                {
                    state.Text = "Penyegaran gagal: " + ex.Message;
                    state.Foreground = Brush("#8B352B");
                }
            };
            stack.Children.Add(refresh);
            connection.Child = stack;
            root.Children.Add(connection);

            var info = MakePanel();
            info.Margin = new Thickness(0,14,0,0);
            var infoStack = new StackPanel();
            infoStack.Children.Add(new TextBlock { Text = "INFORMASI APLIKASI", FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,10) });
            AddSettingsLine(infoStack, "Aplikasi", "OPTIK LENTERA Desktop");
            AddSettingsLine(infoStack, "Platform", "Windows 7 atau lebih baru • .NET Framework 4.8");
            AddSettingsLine(infoStack, "Database", "Google Sheets operasional bersama Android");
            AddSettingsLine(infoStack, "Printer", "Mengikuti printer aktif dan dialog cetak Windows");
            AddSettingsLine(infoStack, "Data lokal", "Cache dan antrean lokal tidak menghapus data Google Sheets");
            info.Child = infoStack;
            root.Children.Add(info);
            DashboardContent.Children.Add(root);
        }

        private void AddSettingsLine(Panel panel, string label, string value)
        {
            var row = new Grid { Margin = new Thickness(0,5,0,5) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(155) });
            row.ColumnDefinitions.Add(new ColumnDefinition());
            row.Children.Add(new TextBlock { Text = label, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Brush("#8A7650") });
            var valueText = new TextBlock { Text = value, FontSize = 11, Foreground = Brush("#514D45"), TextWrapping = TextWrapping.Wrap };
            Grid.SetColumn(valueText, 1);
            row.Children.Add(valueText);
            panel.Children.Add(row);
        }
    }
}