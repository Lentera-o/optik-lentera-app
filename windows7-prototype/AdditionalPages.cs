using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OptikLentera.Win7
{
    public partial class MainWindow
    {
        private DataGrid statusOrderGrid;
        private ComboBox statusChoice;
        private TextBlock statusMessage;
        private Order selectedStatusOrder;

        private void NavigateStatus_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Status Pesanan";
            PageSubtitle.Text = "Pantau dan perbarui proses pengerjaan pesanan bersama Android.";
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
            stack.Children.Add(new TextBlock { Text = "PEMANTAUAN PENGERJAAN", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,5) });
            stack.Children.Add(new TextBlock { Text = "Pilih pesanan, tentukan tahap pengerjaan, lalu simpan. Perubahan dikirim ke database operasional yang sama dengan Android.", FontSize = 11, Foreground = Brush("#777168"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,12) });

            var controls = new Grid();
            controls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
            controls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            controls.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var selection = new StackPanel { Margin = new Thickness(0,0,10,0) };
            selection.Children.Add(new TextBlock { Text = "Tahap pengerjaan", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,5) });
            statusChoice = new ComboBox { Height = 35, FontSize = 12, Padding = new Thickness(8,5,8,5) };
            statusChoice.Items.Add("Menunggu diproses");
            statusChoice.Items.Add("Sedang dikerjakan");
            statusChoice.Items.Add("Siap diambil");
            statusChoice.Items.Add("Sudah diserahkan");
            statusChoice.SelectedIndex = 0;
            selection.Children.Add(statusChoice);
            controls.Children.Add(selection);
            var action = MakeActionButton("Simpan status");
            action.VerticalAlignment = VerticalAlignment.Bottom;
            action.Margin = new Thickness(10,0,0,0);
            action.Click += SaveOrderStatus_Click;
            Grid.SetColumn(action, 2);
            controls.Children.Add(action);
            statusMessage = new TextBlock { Text = SharedApi.StatusText, FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,10,0,0), TextWrapping = TextWrapping.Wrap };
            stack.Children.Add(controls);
            stack.Children.Add(statusMessage);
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
            statusOrderGrid.Columns.Add(new DataGridTextColumn { Header = "Status", Binding = new System.Windows.Data.Binding("Status"), Width = 175 });
            statusOrderGrid.Columns.Add(new DataGridTextColumn { Header = "Sisa tagihan", Binding = new System.Windows.Data.Binding("Remaining"), Width = 125 });
            statusOrderGrid.SelectionChanged += StatusOrder_SelectionChanged;
            listStack.Children.Add(statusOrderGrid);
            list.Child = listStack;
            root.Children.Add(list);
            DashboardContent.Children.Add(root);

            if (orders.Count > 0) statusOrderGrid.SelectedIndex = 0;
            else statusMessage.Text = "Belum ada pesanan yang dapat ditampilkan.";
        }

        private void StatusOrder_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedStatusOrder = statusOrderGrid == null ? null : statusOrderGrid.SelectedItem as Order;
            if (selectedStatusOrder == null || statusChoice == null) return;
            var current = String.IsNullOrWhiteSpace(selectedStatusOrder.Status) ? "Menunggu diproses" : selectedStatusOrder.Status;
            statusChoice.SelectedItem = current;
            if (statusChoice.SelectedIndex < 0) statusChoice.SelectedIndex = 0;
        }

        private void SaveOrderStatus_Click(object sender, RoutedEventArgs e)
        {
            if (selectedStatusOrder == null || String.IsNullOrWhiteSpace(selectedStatusOrder.InvoiceNumber))
            {
                statusMessage.Text = "Pilih pesanan yang sudah memiliki nomor invoice.";
                return;
            }
            if (!SharedApi.IsConfigured)
            {
                statusMessage.Text = "Koneksi API belum dikonfigurasi. Status tidak diubah.";
                return;
            }
            try
            {
                var next = Convert.ToString(statusChoice.SelectedItem ?? "");
                SharedApi.Send("updateOrderStatus", new Dictionary<string, object>
                {
                    { "invoice", selectedStatusOrder.InvoiceNumber },
                    { "status", next }
                }, Guid.NewGuid().ToString("N"));
                selectedStatusOrder.Status = next;
                SaveOrders();
                statusOrderGrid.Items.Refresh();
                statusMessage.Text = "Status " + selectedStatusOrder.InvoiceNumber + " berhasil diperbarui: " + next + ".";
            }
            catch (Exception ex)
            {
                statusMessage.Text = "Status belum tersimpan di server: " + ex.Message;
            }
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