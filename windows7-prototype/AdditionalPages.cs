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
                if (order != null)
                {
                    var trackingUrl = BuildCustomerTrackingUrl(order);
                    if (!String.IsNullOrWhiteSpace(trackingUrl))
                        message += "\\nLacak status pesanan Anda: " + trackingUrl;
                }
                message += "\\nJika ada pertanyaan, silakan hubungi kami. Terima kasih 🙏";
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

        private DataGrid statusOrderGrid;
        private TextBlock statusMessage;
        private Order selectedStatusOrder;

        private void NavigateStatus_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Status Pesanan";
            PageSubtitle.Text = "Buka pelacakan pesanan pelanggan melalui website OPTIK LENTERA.";
            DashboardContent.Children.Clear();
            BuildStatusPage();
        }

        private void BuildStatusPage()
        {
            LoadOrders();
            var root = new StackPanel();
            var panel = MakePanel();
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = "PELACAKAN PESANAN PELANGGAN", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,5) });
            stack.Children.Add(new TextBlock { Text = "Pilih pesanan lalu buka halaman tracking website. Status yang tampil mengikuti data pesanan pelanggan; halaman ini tidak mengubah status internal.", FontSize = 11, Foreground = Brush("#777168"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,12) });

            statusMessage = new TextBlock { Text = orders.Count + " pesanan tersedia. Pilih satu pesanan untuk melihat tracking.", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,10), TextWrapping = TextWrapping.Wrap };
            var open = MakeActionButton("Buka Tracking Website");
            open.Margin = new Thickness(0,0,0,4);
            open.Click += (sender, args) =>
            {
                if (selectedStatusOrder == null)
                {
                    statusMessage.Text = "Pilih pesanan terlebih dahulu.";
                    return;
                }
                var url = BuildCustomerTrackingUrl(selectedStatusOrder);
                if (String.IsNullOrWhiteSpace(url))
                {
                    statusMessage.Text = "Link tracking belum dapat dibuat. Pastikan nomor invoice dan nomor WhatsApp tersedia.";
                    return;
                }
                try
                {
                    Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
                    statusMessage.Text = "Halaman tracking dibuka untuk invoice " + selectedStatusOrder.InvoiceNumber + ".";
                }
                catch (Exception ex)
                {
                    statusMessage.Text = "Website tracking tidak dapat dibuka: " + ex.Message;
                }
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.Children.Add(statusMessage);
            Grid.SetColumn(open, 1);
            grid.Children.Add(open);
            stack.Children.Add(grid);
            panel.Child = stack;
            root.Children.Add(panel);

            var list = MakePanel();
            list.Margin = new Thickness(0,14,0,0);
            var listStack = new StackPanel();
            listStack.Children.Add(new TextBlock { Text = "DAFTAR PESANAN", FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,10) });
            statusOrderGrid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column, RowHeaderWidth = 0, Height = 360, ItemsSource = orders, SelectionMode = DataGridSelectionMode.Single };
            statusOrderGrid.Columns.Add(new DataGridTextColumn { Header = "Invoice", Binding = new System.Windows.Data.Binding("InvoiceNumber"), Width = 165 });
            statusOrderGrid.Columns.Add(new DataGridTextColumn { Header = "Tanggal", Binding = new System.Windows.Data.Binding("Date"), Width = 105 });
            statusOrderGrid.Columns.Add(new DataGridTextColumn { Header = "Pelanggan", Binding = new System.Windows.Data.Binding("CustomerName"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            statusOrderGrid.Columns.Add(new DataGridTextColumn { Header = "Status Website", Binding = new System.Windows.Data.Binding("Status"), Width = 175 });
            statusOrderGrid.SelectionChanged += (sender, args) =>
            {
                selectedStatusOrder = statusOrderGrid.SelectedItem as Order;
                if (selectedStatusOrder == null)
                    statusMessage.Text = "Pilih pesanan untuk membuka tracking website.";
                else
                    statusMessage.Text = "Terpilih: " + selectedStatusOrder.InvoiceNumber + " • " + selectedStatusOrder.CustomerName + " • " + (String.IsNullOrWhiteSpace(selectedStatusOrder.Status) ? "Status mengikuti website" : selectedStatusOrder.Status);
            };
            listStack.Children.Add(statusOrderGrid);
            list.Child = listStack;
            root.Children.Add(list);
            DashboardContent.Children.Add(root);
            if (orders.Count > 0) statusOrderGrid.SelectedIndex = 0;
            else statusMessage.Text = "Belum ada pesanan yang dapat dilacak.";
        }

        private static string NormalizeTrackingPhone(string raw)
        {
            var digits = new String((raw ?? "").Where(Char.IsDigit).ToArray());
            if (digits.StartsWith("00", StringComparison.Ordinal)) digits = digits.Substring(2);
            if (digits.StartsWith("62", StringComparison.Ordinal))
                digits = "62" + digits.Substring(2).TrimStart('0');
            else if (digits.StartsWith("0", StringComparison.Ordinal))
                digits = "62" + digits.Substring(1);
            else if (digits.StartsWith("8", StringComparison.Ordinal))
                digits = "62" + digits;
            if (digits.Length < 8 || digits.Length > 15) return "";
            if (digits.StartsWith("62", StringComparison.Ordinal) && (digits.Length < 10 || digits.Length > 15)) return "";
            return digits;
        }

        private static string BuildCustomerTrackingUrl(Order order)
        {
            if (order == null || String.IsNullOrWhiteSpace(order.InvoiceNumber)) return "";
            var phone = NormalizeTrackingPhone(order.CustomerPhone);
            if (String.IsNullOrWhiteSpace(phone)) return "";
            return "https://optik-lentera.pages.dev/?invoice=" + Uri.EscapeDataString(order.InvoiceNumber.Trim()) +
                "&phone=" + Uri.EscapeDataString(phone) + "#tracking";
        }

        private void NavigateSettings_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Pengaturan";
            PageSubtitle.Text = "Koneksi database, sinkronisasi, dan informasi aplikasi desktop.";
            DashboardContent.Children.Clear();
            BuildSettingsPage();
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