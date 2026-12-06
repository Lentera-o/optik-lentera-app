using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Path = System.IO.Path;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Web.Script.Serialization;
using QRCoder;

namespace OptikLentera.Win7
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Customer> customers = new ObservableCollection<Customer>();
        private string customerFile;
        private string examinationFile;
        private TextBox nameBox, phoneBox, addressBox, searchBox;
        private DataGrid customerGrid;
        private TextBlock customerStatus, customerCount;
        private string customerLoadMessage = "Data pelanggan belum dimuat.";

        private readonly ObservableCollection<Examination> examinations = new ObservableCollection<Examination>();
        private readonly Dictionary<Control, Control> enterNextControls = new Dictionary<Control, Control>();
        private TextBox examCustomerBox, examDateBox, odSphBox, odCylBox, odAxisBox, odAddBox, odPdBox;
        private TextBox osSphBox, osCylBox, osAxisBox, osAddBox, osPdBox, examNotesBox, examSearchBox;
        private DataGrid examGrid;
        private TextBlock examStatus, examCount;

        private readonly ObservableCollection<Order> orders = new ObservableCollection<Order>();
        private string orderFile;
        private ComboBox orderCustomerBox;
        private TextBox orderDateBox, frameBrandBox, frameModelBox, frameColorBox, framePriceBox;
        private TextBox orderDoctorBox, orderRxNoteBox, orderOdSphBox, orderOdCylBox, orderOdAxisBox, orderOdAddBox, orderOdPdBox;
        private TextBox orderOsSphBox, orderOsCylBox, orderOsAxisBox, orderOsAddBox, orderOsPdBox;
        private TextBox lensTypeBox, lensSizeBox, lensCoatingBox, lensPriceBox, otherItemBox, otherPriceBox, orderNotesBox, orderSearchBox;
        private TextBlock orderTotalText, orderStatus, orderCount;
        private DataGrid orderGrid;

        private readonly ObservableCollection<Payment> payments = new ObservableCollection<Payment>();
        private string paymentFile;
        private ComboBox paymentOrderBox, paymentMethodBox, paymentCategoryBox;
        private TextBox paymentDateBox, paymentAmountBox, paymentNotesBox, paymentSearchBox;
        private TextBlock paymentTotalText, paymentPaidText, paymentRemainingText, paymentStatus, paymentCount;
        private DataGrid paymentGrid;
        private ComboBox documentOrderBox, documentPaymentBox, documentExamBox;
        private Border documentPreview;
        private TextBlock documentStatus;

        public MainWindow()
        {
            InitializeComponent();
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OptikLenteraWin7");
            customerFile = Path.Combine(folder, "pelanggan.json");
            examinationFile = Path.Combine(folder, "pemeriksaan.json");
            orderFile = Path.Combine(folder, "pesanan.json");
            paymentFile = Path.Combine(folder, "pembayaran.json");
            ClearDummyLocalDataOnce(folder);
            DashboardContent.Children.Clear();
            BuildDashboardPlaceholder();
        }

        // Hanya membersihkan data contoh Windows satu kali. Data Android/Sheets tidak disentuh.
        // Marker mencegah penghapusan ulang setelah aplikasi dipakai untuk transaksi sungguhan.
        private void ClearDummyLocalDataOnce(string folder)
        {
            var marker = Path.Combine(folder, "dummy-local-data-cleared-v1.flag");
            if (File.Exists(marker)) return;
            try
            {
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var files = new[] { customerFile, examinationFile, orderFile, paymentFile };
                foreach (var path in files)
                {
                    if (File.Exists(path)) File.Delete(path);
                }
                File.WriteAllText(marker, "Dummy Windows data cleared once.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data contoh Windows belum seluruhnya dapat dibersihkan: " + ex.Message,
                    "OPTIK LENTERA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Navigate_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            var page = button.Tag as string ?? "Dashboard";
            PageTitle.Text = page;
            DashboardContent.Children.Clear();

            if (page == "Dashboard")
            {
                PageSubtitle.Text = "Ringkasan aktivitas OPTIK LENTERA";
                BuildDashboardPlaceholder();
                return;
            }
            if (page == "Pelanggan")
            {
                PageSubtitle.Text = "Data pelanggan dari database bersama Android / Google Sheets";
                BuildCustomerPage();
                return;
            }
            if (page == "WhatsApp Center")
            {
                PageSubtitle.Text = "Hubungi pelanggan dengan template pesan WhatsApp yang siap ditinjau";
                BuildWhatsAppPage();
                return;
            }
            if (page == "Pemeriksaan Mata")
            {
                PageSubtitle.Text = "Riwayat pemeriksaan tersinkron dengan database bersama";
                BuildExaminationPage();
                return;
            }
            if (page == "Pesanan")
            {
                PageSubtitle.Text = "Pesanan tersimpan pada database bersama Android / Google Sheets";
                BuildOrderPage();
                return;
            }
            if (page == "Pembayaran")
            {
                PageSubtitle.Text = "Catat DP dan pelunasan, saldo dihitung otomatis";
                BuildPaymentPage();
                return;
            }
            if (page == "Invoice & Kuitansi")
            {
                PageSubtitle.Text = "Cetak invoice pesanan dan kuitansi pembayaran";
                BuildInvoicePage();
                return;
            }
            if (page == "Laporan")
            {
                PageSubtitle.Text = "Ringkasan data pesanan dan pembayaran bersama";
                BuildReportPage();
                return;
            }

            PageSubtitle.Text = "Pratinjau menu " + page + " • Fitur transaksi belum diaktifkan";
            var panel = MakePanel();
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = page, FontSize = 21, FontWeight = FontWeights.Bold, Foreground = Brush("#23221E"), Margin = new Thickness(0,0,0,10) });
            stack.Children.Add(new TextBlock { Text = "Menu ini sudah masuk dalam rancangan prototipe OPTIK LENTERA.", FontSize = 13, Foreground = Brush("#69645B"), Margin = new Thickness(0,0,0,8) });
            stack.Children.Add(new TextBlock { Text = "Menu transaksi yang sudah aktif menggunakan database bersama Android / Google Sheets. Menu ini belum diaktifkan pada versi desktop.", FontSize = 12, TextWrapping = TextWrapping.Wrap, Foreground = Brush("#847D72"), MaxWidth = 680 });
            panel.Child = stack;
            DashboardContent.Children.Add(panel);
        }

        private void BuildDashboardPlaceholder()
        {
            LoadCustomers();
            LoadOrders();
            LoadPayments();
            LoadExaminations();

            var today = DateTime.Today;
            var todayOrders = orders.Where(o => DashboardDate(o.Date).Date == today).ToList();
            var todayPayments = payments.Where(p => DashboardDate(p.Date).Date == today).ToList();
            var totalSales = todayOrders.Sum(o => o.Total);
            var totalPaid = todayPayments.Sum(p => p.Amount);
            var outstanding = orders.Sum(o => Math.Max(0, o.Total - PaidForOrder(o)));
            var root = new StackPanel();

            // New dashboard composition: editorial welcome header, prominent business pulse,
            // compact KPI tiles, wide performance chart, and a separate learning area.
            var masthead = new Grid { Margin = new Thickness(0, 0, 0, 16) };
            masthead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            masthead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var mastTitle = new StackPanel();
            mastTitle.Children.Add(new TextBlock { Text = "OPTIK LENTERA  /  RUANG KENDALI", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#A78342") });
            mastTitle.Children.Add(new TextBlock { Text = "Selamat datang kembali.", FontSize = 25, FontWeight = FontWeights.Bold, Foreground = Brush("#25251F"), Margin = new Thickness(0,4,0,2) });
            mastTitle.Children.Add(new TextBlock { Text = today.ToString("dddd, dd MMMM yyyy", new System.Globalization.CultureInfo("id-ID")) + "  •  Jelas lihatnya, jelas rejekinya.", FontSize = 11, Foreground = Brush("#81796C") });
            masthead.Children.Add(mastTitle);
            var refresh = MakeActionButton("↻  Segarkan");
            refresh.Padding = new Thickness(17,10,17,10);
            refresh.VerticalAlignment = VerticalAlignment.Center;
            refresh.Click += RefreshDashboard_Click;
            Grid.SetColumn(refresh, 1);
            masthead.Children.Add(refresh);
            root.Children.Add(masthead);

            var connection = new Border { Background = SharedApi.IsOnline ? Brush("#EAF4EC") : Brush("#FBECE9"), BorderBrush = SharedApi.IsOnline ? Brush("#B6D4BB") : Brush("#E5BDB5"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12,8,12,8), Margin = new Thickness(0,0,0,14) };
            connection.Child = new TextBlock { Text = SharedApi.StatusText, FontSize = 10, FontWeight = FontWeights.SemiBold, Foreground = SharedApi.IsOnline ? Brush("#316B43") : Brush("#913D32") };
            root.Children.Add(connection);

            var hero = new Border { Background = new LinearGradientBrush(Brush("#25251F").Color, Brush("#49402F").Color, 0), BorderBrush = Brush("#B99550"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(18), Padding = new Thickness(23), Margin = new Thickness(0,0,0,15) };
            var heroGrid = new Grid();
            heroGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.4, GridUnitType.Star) });
            heroGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var heroCopy = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0,0,20,0) };
            heroCopy.Children.Add(new TextBlock { Text = "BANGUN USAHA, SATU LANGKAH SETIAP HARI", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#E8CB8C") });
            heroCopy.Children.Add(new TextBlock { Text = "Setiap pelanggan adalah awal cerita baik.", FontSize = 22, FontWeight = FontWeights.Bold, Foreground = Brush("#FFFDF7"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,8,0,7) });
            heroCopy.Children.Add(new TextBlock { Text = "Layani dengan hati, catat dengan rapi, dan tumbuh bersama OPTIK LENTERA.", FontSize = 12, Foreground = Brush("#E0D8C9"), TextWrapping = TextWrapping.Wrap, LineHeight = 18 });
            heroGrid.Children.Add(heroCopy);

            var pulse = new Border { Background = new SolidColorBrush(Color.FromArgb(38,255,255,255)), BorderBrush = new SolidColorBrush(Color.FromArgb(65,255,255,255)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(13), Padding = new Thickness(17), VerticalAlignment = VerticalAlignment.Center };
            var pulseStack = new StackPanel();
            pulseStack.Children.Add(new TextBlock { Text = "DENYUT USAHA HARI INI", FontSize = 9, FontWeight = FontWeights.Bold, Foreground = Brush("#E8CB8C") });
            pulseStack.Children.Add(new TextBlock { Text = todayOrders.Count.ToString("N0") + " pesanan", FontSize = 21, FontWeight = FontWeights.Bold, Foreground = Brushes.White, Margin = new Thickness(0,5,0,1) });
            pulseStack.Children.Add(new TextBlock { Text = "Rp " + totalPaid.ToString("N0") + " pembayaran masuk", FontSize = 11, Foreground = Brush("#F1E8D8") });
            pulseStack.Children.Add(new TextBlock { Text = customers.Count.ToString("N0") + " pelanggan • " + orders.Count.ToString("N0") + " pesanan tersimpan", FontSize = 10, Foreground = Brush("#D9CDB8"), Margin = new Thickness(0,8,0,0) });
            pulse.Child = pulseStack;
            Grid.SetColumn(pulse, 1);
            heroGrid.Children.Add(pulse);
            hero.Child = heroGrid;
            root.Children.Add(hero);

            var metrics = new Grid { Margin = new Thickness(0,0,0,16) };
            for (int i = 0; i < 4; i++) metrics.ColumnDefinitions.Add(new ColumnDefinition());
            string[] metricNames = { "PENJUALAN HARI INI", "PEMBAYARAN MASUK", "PELANGGAN", "SISA TAGIHAN" };
            string[] metricValues = { "Rp " + totalSales.ToString("N0"), "Rp " + totalPaid.ToString("N0"), customers.Count.ToString("N0"), "Rp " + outstanding.ToString("N0") };
            string[] metricNotes = { todayOrders.Count + " pesanan hari ini", todayPayments.Count + " transaksi hari ini", "database pelanggan", orders.Count + " pesanan tercatat" };
            string[] accents = { "#B99550", "#6F9B87", "#C58D9B", "#8D887E" };
            for (int i = 0; i < 4; i++)
            {
                var cardStack = new StackPanel();
                cardStack.Children.Add(new TextBlock { Text = metricNames[i], FontSize = 9, FontWeight = FontWeights.Bold, Foreground = Brush("#81796C") });
                cardStack.Children.Add(new TextBlock { Text = metricValues[i], FontSize = 18, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,8,0,3), TextTrimming = TextTrimming.CharacterEllipsis });
                cardStack.Children.Add(new TextBlock { Text = metricNotes[i], FontSize = 9, Foreground = Brush("#91897D") });
                var card = new Border { Background = Brushes.White, BorderBrush = Brush("#E9E2D6"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(11), Padding = new Thickness(14,13,12,13), Margin = new Thickness(0,0,9,0), Child = cardStack };
                cardStack.Children.Insert(0, new Border { Height = 3, Width = 30, Background = Brush(accents[i]), HorizontalAlignment = HorizontalAlignment.Left, CornerRadius = new CornerRadius(2), Margin = new Thickness(0,0,0,9) });
                Grid.SetColumn(card, i);
                metrics.Children.Add(card);
            }
            root.Children.Add(metrics);

            var workRow = new Grid { Margin = new Thickness(0,0,0,16) };
            workRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.55, GridUnitType.Star) });
            workRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var chartCard = MakePanel();
            chartCard.Margin = new Thickness(0,0,12,0);
            var chartBody = new StackPanel();
            chartBody.Children.Add(new TextBlock { Text = "PERJALANAN USAHA", FontSize = 14, FontWeight = FontWeights.Bold, Foreground = Brush("#292823") });
            chartBody.Children.Add(new TextBlock { Text = "Pesanan dan pembayaran selama enam bulan terakhir", FontSize = 10, Foreground = Brush("#827A6E"), Margin = new Thickness(0,4,0,10) });
            chartBody.Children.Add(BuildDashboardChart());
            chartCard.Child = chartBody;
            workRow.Children.Add(chartCard);

            var focusCard = new Border { Background = Brush("#F8F1E7"), BorderBrush = Brush("#E8D9BE"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(13), Padding = new Thickness(18) };
            var focus = new StackPanel();
            focus.Children.Add(new TextBlock { Text = "LANGKAH KECIL HARI INI", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#A78342") });
            focus.Children.Add(new TextBlock { Text = "Rapikan pelayanan, kuatkan kepercayaan.", FontSize = 19, FontWeight = FontWeights.Bold, Foreground = Brush("#302D26"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,8,0,7) });
            focus.Children.Add(new TextBlock { Text = "• Pastikan data resep terisi lengkap.\n• Konfirmasi detail pesanan sebelum diproses.\n• Catat setiap DP dan pelunasan.", FontSize = 11, Foreground = Brush("#665F54"), TextWrapping = TextWrapping.Wrap, LineHeight = 21 });
            var quick = MakeActionButton("Buka pesanan  →");
            quick.HorizontalAlignment = HorizontalAlignment.Left;
            quick.Margin = new Thickness(0,14,0,0);
            quick.Click += (s,e) => { PageTitle.Text = "Pesanan"; PageSubtitle.Text = "Pesanan tersimpan pada database bersama Android / Google Sheets"; DashboardContent.Children.Clear(); BuildOrderPage(); };
            focus.Children.Add(quick);
            focusCard.Child = focus;
            Grid.SetColumn(focusCard, 1);
            workRow.Children.Add(focusCard);
            root.Children.Add(workRow);

            var learning = new Border { Background = Brush("#25251F"), BorderBrush = Brush("#B99550"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(15), Padding = new Thickness(20), Margin = new Thickness(0,0,0,10) };
            var learnGrid = new Grid();
            learnGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star) });
            learnGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var lessons = new[] {
                new { Title = "Aturan 20-20-20", Body = "Setelah 20 menit melihat layar, alihkan pandangan ke objek sekitar 20 kaki selama 20 detik untuk membantu mengurangi kelelahan mata." },
                new { Title = "Kenali lensa sesuai kebutuhan", Body = "Pilihan lensa perlu mempertimbangkan resep, aktivitas harian, kenyamanan, dan kebutuhan visual pelanggan." },
                new { Title = "Frame yang nyaman itu penting", Body = "Pastikan lebar frame, posisi nose pad, dan panjang gagang sesuai agar kacamata stabil dan nyaman dipakai." },
                new { Title = "Resep mata perlu dibaca utuh", Body = "SPH, CYL, AXIS, ADD, dan PD memiliki fungsi berbeda. Periksa setiap kolom sebelum pesanan lensa diproses." },
                new { Title = "Dengarkan kebutuhan pelanggan", Body = "Tanyakan aktivitas utama pelanggan, kebiasaan memakai kacamata, serta keluhan yang paling mengganggu penglihatannya." },
                new { Title = "Perawatan kacamata", Body = "Bersihkan lensa dengan cairan dan kain khusus, lalu simpan kacamata dalam kotak saat tidak digunakan." },
                new { Title = "Pahami coating lensa", Body = "Coating memiliki fungsi berbeda. Jelaskan manfaat dan batasannya sesuai jenis lapisan yang dipilih." }
            };
            var lesson = lessons[(today.DayOfYear - 1) % lessons.Length];
            var lessonPanel = new StackPanel { Margin = new Thickness(0,0,20,0) };
            lessonPanel.Children.Add(new TextBlock { Text = "✦  LENTERA HARI INI", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#E8CB8C") });
            lessonPanel.Children.Add(new TextBlock { Text = lesson.Title, FontSize = 22, FontWeight = FontWeights.Bold, Foreground = Brushes.White, Margin = new Thickness(0,8,0,6), TextWrapping = TextWrapping.Wrap });
            lessonPanel.Children.Add(new TextBlock { Text = lesson.Body, FontSize = 11, Foreground = Brush("#E1D9CA"), TextWrapping = TextWrapping.Wrap, LineHeight = 18 });
            lessonPanel.Children.Add(new TextBlock { Text = "Wawasan baru, pelayanan makin bermutu.", FontSize = 10, FontWeight = FontWeights.SemiBold, Foreground = Brush("#E8CB8C"), Margin = new Thickness(0,10,0,0) });
            var openLearning = MakeActionButton("Buka ruang belajar  →");
            openLearning.HorizontalAlignment = HorizontalAlignment.Left;
            openLearning.Margin = new Thickness(0,12,0,0);
            openLearning.Click += (s,e) => OpenLearningRoom("01  Pemeriksaan & resep");
            lessonPanel.Children.Add(openLearning);
            learnGrid.Children.Add(lessonPanel);
            var topics = new StackPanel { Margin = new Thickness(18,0,0,0) };
            topics.Children.Add(new TextBlock { Text = "RUANG BELAJAR LENTERA", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#E8CB8C"), Margin = new Thickness(0,0,0,10) });
            AddLearningTopicDark(topics, "01  Pemeriksaan & resep", "Memahami OD, OS, SPH, CYL, AXIS, ADD dan PD.");
            AddLearningTopicDark(topics, "02  Jenis lensa & coating", "Mengenal indeks, bahan lensa, dan lapisan.");
            AddLearningTopicDark(topics, "03  Frame & pelayanan", "Panduan fitting, kenyamanan, dan komunikasi pelanggan.");
            Grid.SetColumn(topics, 1);
            learnGrid.Children.Add(topics);
            learning.Child = learnGrid;
            root.Children.Add(learning);

            DashboardContent.Children.Add(root);
        }

        private void AddLearningTopicDark(Panel panel, string title, string description)
        {
            var item = new Button
            {
                Content = new StackPanel
                {
                    Children =
                    {
                        new TextBlock { Text = title, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Brush("#FFFDF7") },
                        new TextBlock { Text = description, FontSize = 10, Foreground = Brush("#D4CCBE"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,3,0,0) },
                        new TextBlock { Text = "Buka materi  →", FontSize = 9, FontWeight = FontWeights.Bold, Foreground = Brush("#E8CB8C"), Margin = new Thickness(0,6,0,0) }
                    }
                },
                Background = new SolidColorBrush(Color.FromArgb(22,255,255,255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(65,232,203,140)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10,9,10,9),
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Cursor = System.Windows.Input.Cursors.Hand,
                Margin = new Thickness(0,0,0,8)
            };
            item.Click += (s,e) => OpenLearningRoom(title);
            panel.Children.Add(item);
        }

        private void OpenLearningRoom(string selectedTopic)
        {
            var lessons = new List<Tuple<string,string,string>>
            {
                Tuple.Create("01  Pemeriksaan & resep", "Membaca resep dengan teliti", "OD adalah mata kanan dan OS adalah mata kiri. SPH menunjukkan kekuatan lensa sferis, CYL menunjukkan besar koreksi silinder, sedangkan AXIS menunjukkan arah koreksi silinder dalam derajat. ADD adalah tambahan kekuatan untuk kebutuhan dekat, dan PD adalah jarak antarpupil yang membantu menentukan pusat optik lensa.\n\nLANGKAH PRAKTIS\n1. Pastikan resep mencantumkan mata kanan dan kiri dengan benar.\n2. Periksa SPH, CYL, dan AXIS sebagai satu rangkaian; AXIS relevan ketika ada nilai CYL.\n3. Cocokkan ADD dan PD dengan kebutuhan pemakaian.\n4. Jika ada angka atau tulisan yang tidak jelas, konfirmasi sebelum lensa dipesan.\n\nCATATAN PELAYANAN\nJangan menebak atau mengubah angka resep. Bila resep meragukan, minta klarifikasi dari pemeriksa yang berwenang."),
                Tuple.Create("02  Jenis lensa & coating", "Memilih lensa berdasarkan kebutuhan", "Pemilihan lensa sebaiknya dimulai dari resep, aktivitas harian, kenyamanan, dan anggaran pelanggan. Bahan serta indeks lensa memengaruhi ketebalan dan bobot. Coating dapat membantu mengurangi pantulan atau memudahkan perawatan, bergantung pada jenis lapisannya.\n\nLANGKAH PRAKTIS\n1. Tanyakan aktivitas utama: bekerja di depan layar, berkendara, membaca, atau aktivitas luar ruang.\n2. Jelaskan pilihan bahan dan indeks dengan bahasa sederhana.\n3. Terangkan fungsi coating beserta batasannya; hindari janji bahwa satu coating cocok untuk semua orang.\n4. Ulangi pilihan dan harga sebelum pesanan dikonfirmasi.\n\nCATATAN PELAYANAN\nUtamakan kecocokan kebutuhan, bukan sekadar menawarkan fitur paling banyak."),
                Tuple.Create("03  Frame & pelayanan", "Fitting frame yang nyaman", "Frame yang baik bukan hanya terlihat menarik, tetapi juga stabil dan nyaman. Lebar frame, posisi nose pad, panjang gagang, serta keselarasan frame memengaruhi kenyamanan saat dipakai.\n\nLANGKAH PRAKTIS\n1. Periksa apakah frame terlalu menekan pelipis atau terlalu longgar.\n2. Pastikan nose pad menopang dengan nyaman dan tidak meninggalkan tekanan berlebihan.\n3. Periksa posisi frame agar tidak mudah melorot.\n4. Minta pelanggan mencoba menoleh dan menunduk perlahan untuk memastikan kestabilan.\n\nCATATAN PELAYANAN\nBerikan waktu kepada pelanggan untuk mencoba dan sampaikan bahwa penyetelan akhir dapat diperlukan."),
                Tuple.Create("04  Kebiasaan sehat melihat", "Istirahatkan mata saat bekerja", "Saat menggunakan layar dalam waktu lama, terapkan aturan 20-20-20 sebagai pengingat untuk beristirahat: setiap 20 menit, lihat objek sekitar 20 kaki atau 6 meter selama 20 detik. Atur pencahayaan dan jarak layar agar nyaman.\n\nLANGKAH PRAKTIS\n1. Atur posisi layar sedikit di bawah garis pandang.\n2. Sesuaikan ukuran teks dan pencahayaan ruangan.\n3. Sering berkedip dan ambil jeda secara berkala.\n4. Jika keluhan menetap atau mengganggu, sarankan pemeriksaan oleh tenaga kesehatan mata.\n\nCATATAN PELAYANAN\nSampaikan tips sebagai edukasi umum, bukan diagnosis atau pengganti pemeriksaan."),
                Tuple.Create("05  Perawatan kacamata", "Menjaga lensa dan frame tetap awet", "Perawatan sederhana membantu menjaga kebersihan dan kondisi kacamata. Debu yang digosok dalam keadaan kering dapat menggores permukaan lensa. Simpan kacamata dengan aman ketika tidak digunakan.\n\nLANGKAH PRAKTIS\n1. Bilas debu dengan air bersih sebelum mengelap bila memungkinkan.\n2. Gunakan cairan pembersih lensa dan kain microfiber yang bersih.\n3. Hindari meletakkan lensa menghadap ke bawah.\n4. Simpan di dalam kotak dan jauhkan dari panas berlebihan.\n\nCATATAN PELAYANAN\nIngatkan pelanggan untuk melepas kacamata menggunakan kedua tangan agar gagang tidak cepat longgar."),
                Tuple.Create("06  Komunikasi pelanggan", "Membangun kepercayaan lewat pelayanan", "Pelayanan yang baik dimulai dengan mendengarkan. Pahami keluhan, aktivitas, dan harapan pelanggan sebelum menawarkan pilihan. Gunakan kalimat sederhana dan pastikan pelanggan memahami perbedaan produk.\n\nLANGKAH PRAKTIS\n1. Ajukan pertanyaan terbuka tentang kebutuhan penglihatan sehari-hari.\n2. Dengarkan tanpa memotong pembicaraan.\n3. Berikan dua atau tiga pilihan yang relevan beserta perbedaannya.\n4. Ulangi kesepakatan produk, harga, dan estimasi proses.\n\nCATATAN PELAYANAN\nKejujuran tentang manfaat dan batasan produk adalah dasar kepercayaan jangka panjang.")
            };
            var chosen = lessons.FirstOrDefault(x => x.Item1 == selectedTopic) ?? lessons[0];
            PageTitle.Text = "Ruang Belajar Lentera";
            PageSubtitle.Text = "Wawasan optik, keterampilan pelayanan, dan pengetahuan produk";
            DashboardContent.Children.Clear();

            var root = new StackPanel();
            var header = new Grid { Margin = new Thickness(0,0,0,16) };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1,GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var heading = new StackPanel();
            heading.Children.Add(new TextBlock { Text = "LENTERA ACADEMY  /  KNOWLEDGE SPACE", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#A78342") });
            heading.Children.Add(new TextBlock { Text = "Ruang Belajar Lentera", FontSize = 27, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,4,0,2) });
            heading.Children.Add(new TextBlock { Text = "Belajar sedikit demi sedikit, tumbuh dalam setiap pelayanan.", FontSize = 11, Foreground = Brush("#81796C") });
            header.Children.Add(heading);
            var back = MakeActionButton("←  Kembali ke dashboard");
            back.VerticalAlignment = VerticalAlignment.Center;
            back.Click += (s,e) => { PageTitle.Text = "Dashboard"; PageSubtitle.Text = "Ringkasan aktivitas OPTIK LENTERA"; DashboardContent.Children.Clear(); BuildDashboardPlaceholder(); };
            Grid.SetColumn(back,1);
            header.Children.Add(back);
            root.Children.Add(header);

            var hero = new Border { Background = new LinearGradientBrush(Brush("#25251F").Color, Brush("#51432D").Color, 0), BorderBrush = Brush("#B99550"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(17), Padding = new Thickness(22), Margin = new Thickness(0,0,0,16) };
            var heroStack = new StackPanel();
            heroStack.Children.Add(new TextBlock { Text = "✦  BELAJAR • MEMAHAMI • MELAYANI", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#E8CB8C") });
            heroStack.Children.Add(new TextBlock { Text = "Pengetahuan yang baik membuat pelayanan lebih berarti.", FontSize = 22, FontWeight = FontWeights.Bold, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,8,0,5) });
            heroStack.Children.Add(new TextBlock { Text = "Pilih materi di samping. Setiap topik berisi penjelasan singkat, langkah praktis, dan catatan pelayanan yang bisa diterapkan sehari-hari.", FontSize = 11, Foreground = Brush("#E1D9CA"), TextWrapping = TextWrapping.Wrap });
            hero.Child = heroStack;
            root.Children.Add(hero);

            var content = new Grid();
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.85,GridUnitType.Star) });
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.7,GridUnitType.Star) });
            var menu = new Border { Background = Brush("#25251F"), BorderBrush = Brush("#B99550"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14), Padding = new Thickness(14), Margin = new Thickness(0,0,14,0) };
            var menuStack = new StackPanel();
            menuStack.Children.Add(new TextBlock { Text = "DAFTAR MATERI", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#E8CB8C"), Margin = new Thickness(0,0,0,10) });
            var topicSearch = new TextBox { Height = 32, Padding = new Thickness(8,5,8,5), FontSize = 11, Margin = new Thickness(0,0,0,10), ToolTip = "Cari materi belajar" };
            menuStack.Children.Add(topicSearch);
            var topicButtons = new List<Button>();
            foreach (var topic in lessons)
            {
                var topicButton = new Button { Content = topic.Item1, Tag = topic.Item1, Background = topic.Item1 == chosen.Item1 ? Brush("#51432D") : Brushes.Transparent, Foreground = Brushes.White, BorderBrush = topic.Item1 == chosen.Item1 ? Brush("#B99550") : Brushes.Transparent, BorderThickness = new Thickness(1), Padding = new Thickness(10,11,10,11), HorizontalContentAlignment = HorizontalAlignment.Left, Margin = new Thickness(0,0,0,6), Cursor = System.Windows.Input.Cursors.Hand };
                topicButton.Click += (s,e) => OpenLearningRoom(topic.Item1);
                topicButtons.Add(topicButton);
                menuStack.Children.Add(topicButton);
            }
            topicSearch.TextChanged += (s,e) =>
            {
                var term = (topicSearch.Text ?? "").Trim();
                foreach (var item in topicButtons)
                    item.Visibility = String.IsNullOrWhiteSpace(term) || item.Content.ToString().IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ? Visibility.Visible : Visibility.Collapsed;
            };
            menu.Child = menuStack;
            content.Children.Add(menu);

            var article = new Border { Background = Brushes.White, BorderBrush = Brush("#E9E2D6"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14), Padding = new Thickness(24) };
            var articleStack = new StackPanel();
            articleStack.Children.Add(new TextBlock { Text = "MATERI PEMBELAJARAN", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#A78342") });
            articleStack.Children.Add(new TextBlock { Text = chosen.Item2, FontSize = 23, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,8,0,14) });
            articleStack.Children.Add(new TextBlock { Text = chosen.Item3, FontSize = 13, Foreground = Brush("#514D45"), TextWrapping = TextWrapping.Wrap, LineHeight = 23 });
            var completedLessons = LoadAcademyCompleted();
            var progressText = new TextBlock { Text = "PROGRES BELAJAR  •  " + completedLessons.Count + " dari " + lessons.Count + " materi selesai", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#8A744C"), Margin = new Thickness(0,20,0,8) };
            articleStack.Children.Add(progressText);
            var lessonActions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0,4,0,0) };
            var doneButton = MakeActionButton(completedLessons.Contains(chosen.Item1) ? "✓  Materi sudah dipelajari" : "Tandai materi selesai");
            doneButton.Click += (s,e) =>
            {
                var updated = LoadAcademyCompleted();
                if (!updated.Contains(chosen.Item1))
                {
                    updated.Add(chosen.Item1);
                    SaveAcademyCompleted(updated);
                }
                progressText.Text = "PROGRES BELAJAR  •  " + updated.Count + " dari " + lessons.Count + " materi selesai";
                doneButton.Content = "✓  Materi sudah dipelajari";
            };
            lessonActions.Children.Add(doneButton);
            var quizButton = MakeActionButton("Mulai latihan singkat  →");
            quizButton.Margin = new Thickness(10,0,0,0);
            quizButton.Click += (s,e) => RunAcademyQuiz(chosen.Item1);
            lessonActions.Children.Add(quizButton);
            articleStack.Children.Add(lessonActions);
            article.Child = articleStack;
            Grid.SetColumn(article,1);
            content.Children.Add(article);
            root.Children.Add(content);
            DashboardContent.Children.Add(root);
        }

        private string AcademyProgressFile()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OptikLenteraWin7", "academy-progress.txt");
        }

        private HashSet<string> LoadAcademyCompleted()
        {
            try
            {
                var file = AcademyProgressFile();
                if (File.Exists(file)) return new HashSet<string>(File.ReadAllLines(file).Where(x => !String.IsNullOrWhiteSpace(x)));
            }
            catch { }
            return new HashSet<string>();
        }

        private void SaveAcademyCompleted(HashSet<string> completed)
        {
            try
            {
                var file = AcademyProgressFile();
                var folder = Path.GetDirectoryName(file);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                File.WriteAllLines(file, completed.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Progres belajar belum dapat disimpan: " + ex.Message, "Lentera Academy", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RunAcademyQuiz(string topic)
        {
            string question = "Apa prinsip paling penting dari materi ini?";
            string[] options = new[] { "Mengutamakan kebutuhan dan keselamatan pelanggan", "Selalu memilih produk dengan harga tertinggi", "Menebak jika informasi belum jelas" };
            int correct = 0;
            if (topic.Contains("resep")) { question = "Jika angka AXIS pada resep tidak terbaca, apa tindakan yang tepat?"; options = new[] { "Menebak angka yang paling umum", "Meminta klarifikasi sebelum memesan lensa", "Mengosongkan data tanpa konfirmasi" }; }
            else if (topic.Contains("lensa")) { question = "Apa dasar awal memilih jenis lensa?"; options = new[] { "Fitur yang paling mahal", "Resep, aktivitas, kenyamanan, dan anggaran", "Warna kemasan produk" }; }
            else if (topic.Contains("Frame")) { question = "Apa yang perlu diperiksa saat fitting frame?"; options = new[] { "Hanya warna frame", "Tekanan di pelipis, nose pad, dan kestabilan", "Merek yang sedang tren saja" }; }
            else if (topic.Contains("sehat")) { question = "Apa pengingat sederhana saat lama menggunakan layar?"; options = new[] { "Tidak perlu jeda", "Melihat objek jauh secara berkala", "Mendekatkan layar terus-menerus" }; }
            else if (topic.Contains("Perawatan")) { question = "Bagaimana cara aman membersihkan lensa?"; options = new[] { "Menggosok debu saat lensa kering", "Menggunakan kain baju", "Bilas debu lalu gunakan microfiber bersih" }; }
            else if (topic.Contains("Komunikasi")) { question = "Apa langkah awal pelayanan yang baik?"; options = new[] { "Mendengarkan kebutuhan pelanggan", "Langsung menawarkan produk termahal", "Memotong pembicaraan pelanggan" }; }
            var dialog = new Window { Title = "Latihan Lentera Academy", Width = 510, Height = 360, WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this, ResizeMode = ResizeMode.NoResize, Background = Brush("#F8F5EF") };
            var panel = new StackPanel { Margin = new Thickness(24) };
            panel.Children.Add(new TextBlock { Text = "LATIHAN SINGKAT  •  " + topic, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#A78342") });
            panel.Children.Add(new TextBlock { Text = question, FontSize = 19, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,12,0,18) });
            var choices = new List<RadioButton>();
            foreach (var option in options)
            {
                var radio = new RadioButton { Content = option, FontSize = 13, Foreground = Brush("#514D45"), Margin = new Thickness(0,0,0,12), GroupName = "academyQuiz" };
                choices.Add(radio);
                panel.Children.Add(radio);
            }
            var submit = MakeActionButton("Periksa jawaban");
            submit.Margin = new Thickness(0,12,0,0);
            submit.Click += (s,e) =>
            {
                var selected = choices.FindIndex(x => x.IsChecked == true);
                if (selected < 0) { MessageBox.Show(dialog, "Pilih satu jawaban terlebih dahulu.", "Latihan Lentera Academy", MessageBoxButton.OK, MessageBoxImage.Information); return; }
                MessageBox.Show(dialog, selected == correct ? "Tepat! Pertahankan kebiasaan belajar dan terapkan dalam pelayanan." : "Belum tepat. Baca kembali materi, lalu coba lagi. Jawaban yang benar: " + options[correct], "Hasil latihan", MessageBoxButton.OK, MessageBoxImage.Information);
                if (selected == correct) dialog.Close();
            };
            panel.Children.Add(submit);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        private void RefreshDashboard_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SharedApi.Invalidate("DATA_PESANAN");
                SharedApi.Invalidate("DATA_PEMBAYARAN");
                SharedApi.Invalidate("DATA_PEMERIKSAAN");
                BuildDashboardPlaceholder();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Penyegaran dashboard belum berhasil: " + ex.Message,
                    "OPTIK LENTERA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private DateTime DashboardDate(string value)
        {
            DateTime parsed;
            var formats = new[] { "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy" };
            if (DateTime.TryParseExact(value ?? "", formats, new System.Globalization.CultureInfo("id-ID"), System.Globalization.DateTimeStyles.None, out parsed)) return parsed.Date;
            if (DateTime.TryParse(value, out parsed)) return parsed.Date;
            return DateTime.MinValue;
        }

        private void AddDashboardMetric(System.Windows.Controls.Primitives.UniformGrid grid, string caption, string value, string note)
        {
            var panel = new Border { Background = Brushes.White, BorderBrush = Brush("#ECE6DA"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(15), Margin = new Thickness(0,0,10,0) };
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = caption, FontSize = 9, FontWeight = FontWeights.Bold, Foreground = Brush("#8A847A") });
            stack.Children.Add(new TextBlock { Text = value, FontSize = 19, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,8,0,3), TextTrimming = TextTrimming.CharacterEllipsis });
            stack.Children.Add(new TextBlock { Text = note, FontSize = 10, Foreground = Brush("#8A847A") });
            panel.Child = stack;
            grid.Children.Add(panel);
        }

        private FrameworkElement BuildDashboardChart()
        {
            var months = Enumerable.Range(0, 6).Select(i => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(i - 5)).ToList();
            var max = 1m;
            foreach (var month in months)
            {
                var amount = orders.Where(o => { var d = DashboardDate(o.Date); return d.Year == month.Year && d.Month == month.Month; }).Sum(o => o.Total);
                var paid = payments.Where(p => { var d = DashboardDate(p.Date); return d.Year == month.Year && d.Month == month.Month; }).Sum(p => p.Amount);
                if (amount > max) max = amount;
                if (paid > max) max = paid;
            }
            var root = new Grid { Height = 168 };
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var bars = new Grid { VerticalAlignment = VerticalAlignment.Stretch };
            for (int i = 0; i < 6; i++) bars.ColumnDefinitions.Add(new ColumnDefinition());
            for (int i = 0; i < 3; i++) bars.RowDefinitions.Add(new RowDefinition());
            for (int i = 0; i < 6; i++)
            {
                var month = months[i];
                var amount = orders.Where(o => { var d = DashboardDate(o.Date); return d.Year == month.Year && d.Month == month.Month; }).Sum(o => o.Total);
                var paid = payments.Where(p => { var d = DashboardDate(p.Date); return d.Year == month.Year && d.Month == month.Month; }).Sum(p => p.Amount);
                var group = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom, Height = 112 };
                var orderBar = new Border { Width = 15, Height = Math.Max(2, (double)(amount / max) * 100), Background = Brush("#B18D4D"), CornerRadius = new CornerRadius(3,3,0,0), VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(1,0,2,0), ToolTip = "Nilai pesanan: Rp " + amount.ToString("N0") };
                var paidBar = new Border { Width = 15, Height = Math.Max(2, (double)(paid / max) * 100), Background = Brush("#6F9B87"), CornerRadius = new CornerRadius(3,3,0,0), VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(2,0,1,0), ToolTip = "Pembayaran: Rp " + paid.ToString("N0") };
                group.Children.Add(orderBar); group.Children.Add(paidBar);
                Grid.SetColumn(group, i); bars.Children.Add(group);
                var label = new TextBlock { Text = month.ToString("MMM", new System.Globalization.CultureInfo("id-ID")), FontSize = 9, Foreground = Brush("#817B70"), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0,2,0,0) };
                Grid.SetRow(label, 1); Grid.SetColumn(label, i); bars.Children.Add(label);
            }
            Grid.SetRow(bars, 0); root.Children.Add(bars);
            var legend = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0,8,0,0) };
            legend.Children.Add(new Border { Width = 9, Height = 9, Background = Brush("#B18D4D"), CornerRadius = new CornerRadius(2), Margin = new Thickness(0,0,5,0) });
            legend.Children.Add(new TextBlock { Text = "Nilai pesanan", FontSize = 9, Foreground = Brush("#6D675D"), Margin = new Thickness(0,0,14,0) });
            legend.Children.Add(new Border { Width = 9, Height = 9, Background = Brush("#6F9B87"), CornerRadius = new CornerRadius(2), Margin = new Thickness(0,0,5,0) });
            legend.Children.Add(new TextBlock { Text = "Pembayaran", FontSize = 9, Foreground = Brush("#6D675D") });
            Grid.SetRow(legend, 1); root.Children.Add(legend);
            return root;
        }

        private void AddDashboardAction(Panel panel, string caption, string page)
        {
            var button = MakeActionButton(caption);
            button.HorizontalContentAlignment = HorizontalAlignment.Left;
            button.Margin = new Thickness(0,0,0,8);
            button.Click += (sender, args) =>
            {
                PageTitle.Text = page;
                DashboardContent.Children.Clear();
                if (page == "Pesanan") { PageSubtitle.Text = "Kelola pesanan pelanggan"; BuildOrderPage(); }
                else if (page == "Pelanggan") { PageSubtitle.Text = "Data pelanggan tersimpan lokal"; BuildCustomerPage(); }
                else if (page == "Invoice & Kuitansi") { PageSubtitle.Text = "Cetak dokumen transaksi"; BuildInvoicePage(); }
                else if (page == "Pemeriksaan Mata") { PageSubtitle.Text = "Catat resep dan hasil pemeriksaan"; BuildExaminationPage(); }
            };
            panel.Children.Add(button);
        }

        private void AddLearningTopic(Panel panel, string title, string description)
        {
            var item = new StackPanel { Margin = new Thickness(0,0,0,10) };
            item.Children.Add(new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.Bold, Foreground = Brush("#35322B") });
            item.Children.Add(new TextBlock { Text = description, FontSize = 10, Foreground = Brush("#777168"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,3,0,0) });
            panel.Children.Add(item);
        }

        private void BuildCustomerPage()
        {
            LoadCustomers();
            var root = new StackPanel();
            var form = MakePanel();
            var formStack = new StackPanel();
            formStack.Children.Add(new TextBlock { Text = "TAMBAH PELANGGAN", FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,14) });

            var fields = new Grid();
            fields.ColumnDefinitions.Add(new ColumnDefinition());
            fields.ColumnDefinitions.Add(new ColumnDefinition());
            fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            nameBox = AddField(fields, "Nama pelanggan", 0, 0);
            phoneBox = AddField(fields, "Nomor WhatsApp", 0, 1);
            addressBox = AddField(fields, "Alamat (opsional)", 1, 0);
            Grid.SetColumnSpan(addressBox, 2);
            formStack.Children.Add(fields);

            var actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0,14,0,0) };
            var addButton = MakeActionButton("Simpan pelanggan");
            addButton.Click += AddCustomer_Click;
            actions.Children.Add(addButton);
            customerStatus = new TextBlock { Text = customerLoadMessage, Foreground = Brush("#777168"), FontSize = 11, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14,0,0,0) };
            actions.Children.Add(customerStatus);
            formStack.Children.Add(actions);
            form.Child = formStack;
            root.Children.Add(form);

            var listPanel = MakePanel();
            listPanel.Margin = new Thickness(0,16,0,0);
            var listStack = new StackPanel();
            var header = new Grid();
            header.ColumnDefinitions.Add(new ColumnDefinition());
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(260) });
            customerCount = new TextBlock { Text = "DAFTAR PELANGGAN", FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), VerticalAlignment = VerticalAlignment.Center };
            header.Children.Add(customerCount);
            searchBox = new TextBox { Height = 32, Padding = new Thickness(9,5,9,5), FontSize = 12, ToolTip = "Cari nama atau nomor WhatsApp" };
            EnableEnterToNext(searchBox);
            searchBox.TextChanged += SearchCustomers_Changed;
            Grid.SetColumn(searchBox, 1);
            header.Children.Add(searchBox);
            listStack.Children.Add(header);

            customerGrid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column, RowHeaderWidth = 0, Height = 300, Margin = new Thickness(0,14,0,0), Background = Brushes.White, BorderBrush = Brush("#ECE6DA"), BorderThickness = new Thickness(1), ItemsSource = customers };
            customerGrid.Columns.Add(new DataGridTextColumn { Header = "Nama", Binding = new System.Windows.Data.Binding("Name"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            customerGrid.Columns.Add(new DataGridTextColumn { Header = "WhatsApp", Binding = new System.Windows.Data.Binding("Phone"), Width = new DataGridLength(180) });
            customerGrid.Columns.Add(new DataGridTextColumn { Header = "Alamat", Binding = new System.Windows.Data.Binding("Address"), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
            listStack.Children.Add(customerGrid);
            listPanel.Child = listStack;
            root.Children.Add(listPanel);
            DashboardContent.Children.Add(root);
            ApplyCustomerSearch();
        }

        private void BuildExaminationPage()
        {
            LoadExaminations();
            var root = new StackPanel();
            var form = MakePanel();
            var formStack = new StackPanel();
            formStack.Children.Add(new TextBlock { Text = "FORM PEMERIKSAAN MATA", FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,12) });
            formStack.Children.Add(new TextBlock { Text = "Isi data sesuai hasil pemeriksaan. Kolom yang tidak digunakan boleh dikosongkan.", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,12) });

            var identity = new Grid();
            identity.ColumnDefinitions.Add(new ColumnDefinition());
            identity.ColumnDefinitions.Add(new ColumnDefinition());
            identity.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            examCustomerBox = AddField(identity, "Nama pelanggan", 0, 0);
            examDateBox = AddField(identity, "Tanggal (contoh: 25-11-2026)", 0, 1);
            examDateBox.Text = DateTime.Now.ToString("dd-MM-yyyy");
            formStack.Children.Add(identity);

            var eyeGrid = new Grid { Margin = new Thickness(0,4,0,0) };
            eyeGrid.ColumnDefinitions.Add(new ColumnDefinition());
            eyeGrid.ColumnDefinitions.Add(new ColumnDefinition());
            eyeGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            eyeGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var odPanel = MakeEyePanel("OD  •  MATA KANAN");
            var osPanel = MakeEyePanel("OS  •  MATA KIRI");
            Grid.SetColumn(odPanel, 0);
            Grid.SetColumn(osPanel, 1);
            eyeGrid.Children.Add(odPanel);
            eyeGrid.Children.Add(osPanel);
            odSphBox = AddEyeField(odPanel, "SPH", 0);
            odCylBox = AddEyeField(odPanel, "CYL", 1);
            odAxisBox = AddEyeField(odPanel, "AXIS", 2);
            odAddBox = AddEyeField(odPanel, "ADD", 3);
            odPdBox = AddEyeField(odPanel, "PD", 4);
            osSphBox = AddEyeField(osPanel, "SPH", 0);
            osCylBox = AddEyeField(osPanel, "CYL", 1);
            osAxisBox = AddEyeField(osPanel, "AXIS", 2);
            osAddBox = AddEyeField(osPanel, "ADD", 3);
            osPdBox = AddEyeField(osPanel, "PD", 4);
            // Urutan resep dibuat eksplisit: seluruh OD dahulu, kemudian seluruh OS.
            enterNextControls[examCustomerBox] = examDateBox;
            enterNextControls[examDateBox] = odSphBox;
            enterNextControls[odSphBox] = odCylBox;
            enterNextControls[odCylBox] = odAxisBox;
            enterNextControls[odAxisBox] = odAddBox;
            enterNextControls[odAddBox] = odPdBox;
            enterNextControls[odPdBox] = osSphBox;
            enterNextControls[osSphBox] = osCylBox;
            enterNextControls[osCylBox] = osAxisBox;
            enterNextControls[osAxisBox] = osAddBox;
            enterNextControls[osAddBox] = osPdBox;
            formStack.Children.Add(eyeGrid);

            examNotesBox = new TextBox { Height = 58, Padding = new Thickness(9,7,9,7), FontSize = 12, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(0,8,0,0) };
            var notesStack = new StackPanel { Margin = new Thickness(0,6,0,0) };
            notesStack.Children.Add(new TextBlock { Text = "Catatan pemeriksaan (opsional)", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,5) });
            notesStack.Children.Add(examNotesBox);
            formStack.Children.Add(notesStack);

            var actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0,14,0,0) };
            var save = MakeActionButton("Simpan pemeriksaan");
            examNotesBox.KeyDown += (sender, e) =>
            {
                if (e.Key != System.Windows.Input.Key.Enter || (System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Shift) == System.Windows.Input.ModifierKeys.Shift) return;
                e.Handled = true;
                save.Focus();
            };
            save.Click += AddExamination_Click;
            actions.Children.Add(save);
            examStatus = new TextBlock { Text = "Data hanya tersimpan di komputer ini.", Foreground = Brush("#777168"), FontSize = 11, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14,0,0,0) };
            actions.Children.Add(examStatus);
            formStack.Children.Add(actions);
            form.Child = formStack;
            root.Children.Add(form);

            var listPanel = MakePanel();
            listPanel.Margin = new Thickness(0,16,0,0);
            var listStack = new StackPanel();
            var header = new Grid();
            header.ColumnDefinitions.Add(new ColumnDefinition());
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(250) });
            examCount = new TextBlock { Text = "RIWAYAT PEMERIKSAAN", FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), VerticalAlignment = VerticalAlignment.Center };
            header.Children.Add(examCount);
            examSearchBox = new TextBox { Height = 32, Padding = new Thickness(9,5,9,5), FontSize = 12, ToolTip = "Cari nama pelanggan" };
            EnableEnterToNext(examSearchBox);
            examSearchBox.TextChanged += SearchExaminations_Changed;
            Grid.SetColumn(examSearchBox, 1);
            header.Children.Add(examSearchBox);
            listStack.Children.Add(header);

            examGrid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column, RowHeaderWidth = 0, Height = 230, Margin = new Thickness(0,14,0,0), Background = Brushes.White, BorderBrush = Brush("#ECE6DA"), BorderThickness = new Thickness(1), ItemsSource = examinations };
            examGrid.Columns.Add(new DataGridTextColumn { Header = "Tanggal", Binding = new System.Windows.Data.Binding("Date"), Width = 110 });
            examGrid.Columns.Add(new DataGridTextColumn { Header = "Pelanggan", Binding = new System.Windows.Data.Binding("CustomerName"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            examGrid.Columns.Add(new DataGridTextColumn { Header = "OD (SPH/CYL/AXIS)", Binding = new System.Windows.Data.Binding("ODSummary"), Width = 180 });
            examGrid.Columns.Add(new DataGridTextColumn { Header = "OS (SPH/CYL/AXIS)", Binding = new System.Windows.Data.Binding("OSSummary"), Width = 180 });
            listStack.Children.Add(examGrid);
            var printExam = MakeActionButton("Cetak Resep Terpilih");
            printExam.Margin = new Thickness(0,12,0,0);
            printExam.HorizontalAlignment = HorizontalAlignment.Left;
            printExam.Click += PrintExamination_Click;
            listStack.Children.Add(printExam);
            listPanel.Child = listStack;
            root.Children.Add(listPanel);
            DashboardContent.Children.Add(root);
            ApplyExaminationSearch();
        }

        private void BuildOrderPage()
        {
            LoadCustomers();
            LoadOrders();
            var root = new StackPanel();

            var form = MakePanel();
            var formStack = new StackPanel();
            formStack.Children.Add(new TextBlock { Text = "BUAT PESANAN BARU", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,5) });
            formStack.Children.Add(new TextBlock { Text = "Pilih pelanggan, lengkapi frame dan lensa. Total dihitung otomatis.", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,14) });

            var identity = new Grid();
            identity.ColumnDefinitions.Add(new ColumnDefinition());
            identity.ColumnDefinitions.Add(new ColumnDefinition());
            identity.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var customerWrap = new StackPanel { Margin = new Thickness(0,0,10,10) };
            customerWrap.Children.Add(new TextBlock { Text = "Pelanggan", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,5) });
            orderCustomerBox = new ComboBox { Height = 34, Padding = new Thickness(7,5,7,5), FontSize = 12, ItemsSource = customers, DisplayMemberPath = "OrderLookupLabel", IsEditable = true, IsTextSearchEnabled = true, StaysOpenOnEdit = true, ToolTip = "Ketik nama atau nomor WhatsApp, lalu pilih pelanggan lama" };
            System.Windows.Controls.TextSearch.SetTextPath(orderCustomerBox, "OrderLookupLabel");
            orderCustomerBox.SelectionChanged += OrderCustomer_Changed;
            EnableEnterToNext(orderCustomerBox);
            customerWrap.Children.Add(orderCustomerBox);
            identity.Children.Add(customerWrap);
            orderDateBox = AddField(identity, "Tanggal pesanan", 0, 1);
            orderDateBox.Text = DateTime.Now.ToString("dd-MM-yyyy");
            formStack.Children.Add(identity);

            formStack.Children.Add(SectionCaption("DATA RESEP MATA — SAMA SEPERTI ANDROID"));
            var rxDoctorGrid = MakeInputGrid();
            orderDoctorBox = AddField(rxDoctorGrid, "Dokter / optometris", 0, 0);
            formStack.Children.Add(rxDoctorGrid);
            var odGrid = MakeInputGrid();
            orderOdSphBox = AddField(odGrid, "OD SPH", 0, 0);
            orderOdCylBox = AddField(odGrid, "OD CYL", 0, 1);
            orderOdAxisBox = AddField(odGrid, "OD AXIS", 0, 2);
            orderOdAddBox = AddField(odGrid, "OD ADD", 1, 0);
            orderOdPdBox = AddField(odGrid, "OD PD", 1, 1);
            formStack.Children.Add(odGrid);
            var osGrid = MakeInputGrid();
            orderOsSphBox = AddField(osGrid, "OS SPH", 0, 0);
            orderOsCylBox = AddField(osGrid, "OS CYL", 0, 1);
            orderOsAxisBox = AddField(osGrid, "OS AXIS", 0, 2);
            orderOsAddBox = AddField(osGrid, "OS ADD", 1, 0);
            orderOsPdBox = AddField(osGrid, "OS PD", 1, 1);
            formStack.Children.Add(osGrid);
            var rxNoteGrid = MakeInputGrid();
            orderRxNoteBox = AddField(rxNoteGrid, "Catatan resep", 0, 0);
            formStack.Children.Add(rxNoteGrid);

            formStack.Children.Add(SectionCaption("DETAIL FRAME"));
            var frameGrid = MakeInputGrid();
            frameBrandBox = AddField(frameGrid, "Merek frame", 0, 0);
            frameModelBox = AddField(frameGrid, "Model", 0, 1);
            frameColorBox = AddField(frameGrid, "Warna", 0, 2);            framePriceBox = AddField(frameGrid, "Harga frame (Rp)", 1, 0);
            formStack.Children.Add(frameGrid);

            formStack.Children.Add(SectionCaption("DETAIL LENSA"));
            var lensGrid = MakeInputGrid();
            lensTypeBox = AddField(lensGrid, "Jenis lensa", 0, 0);
            lensSizeBox = AddField(lensGrid, "Ukuran / indeks", 0, 1);
            lensCoatingBox = AddField(lensGrid, "Coating", 0, 2);
            lensPriceBox = AddField(lensGrid, "Harga lensa (Rp)", 1, 0);
            formStack.Children.Add(lensGrid);

            formStack.Children.Add(SectionCaption("TAMBAHAN & CATATAN"));
            var otherGrid = MakeInputGrid();
            otherItemBox = AddField(otherGrid, "Barang / biaya tambahan", 0, 0);
            otherPriceBox = AddField(otherGrid, "Harga tambahan (Rp)", 0, 1);
            orderNotesBox = AddField(otherGrid, "Catatan pesanan (opsional)", 0, 2);
            formStack.Children.Add(otherGrid);

            var footer = new Grid { Margin = new Thickness(0,12,0,0) };
            footer.ColumnDefinitions.Add(new ColumnDefinition());
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            var save = MakeActionButton("Simpan pesanan");
            save.Click += AddOrder_Click;
            actions.Children.Add(save);
            orderStatus = new TextBlock { Text = "Data pesanan tersimpan lokal di komputer ini.", Foreground = Brush("#777168"), FontSize = 11, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12,0,0,0) };
            actions.Children.Add(orderStatus);
            footer.Children.Add(actions);
            var totalPanel = new Border { Background = Brush("#20211F"), CornerRadius = new CornerRadius(10), Padding = new Thickness(18,10,18,10), Margin = new Thickness(12,0,0,0) };
            var totalStack = new StackPanel();
            totalStack.Children.Add(new TextBlock { Text = "TOTAL PESANAN", Foreground = Brush("#C8A45D"), FontSize = 10, FontWeight = FontWeights.Bold });
            orderTotalText = new TextBlock { Text = "Rp 0", Foreground = Brush("#F7F3EA"), FontSize = 21, FontWeight = FontWeights.Bold, Margin = new Thickness(0,3,0,0) };
            totalStack.Children.Add(orderTotalText);
            totalPanel.Child = totalStack;
            Grid.SetColumn(totalPanel, 1);
            footer.Children.Add(totalPanel);
            formStack.Children.Add(footer);
            form.Child = formStack;
            root.Children.Add(form);

            var listPanel = MakePanel();
            listPanel.Margin = new Thickness(0,16,0,0);
            var listStack = new StackPanel();
            var header = new Grid();
            header.ColumnDefinitions.Add(new ColumnDefinition());
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(250) });
            orderCount = new TextBlock { Text = "DAFTAR PESANAN", FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), VerticalAlignment = VerticalAlignment.Center };
            header.Children.Add(orderCount);
            orderSearchBox = new TextBox { Height = 32, Padding = new Thickness(9,5,9,5), FontSize = 12, ToolTip = "Cari pelanggan, frame, atau lensa" };
            EnableEnterToNext(orderSearchBox);
            orderSearchBox.TextChanged += SearchOrders_Changed;
            Grid.SetColumn(orderSearchBox, 1);
            header.Children.Add(orderSearchBox);
            listStack.Children.Add(header);

            orderGrid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column, RowHeaderWidth = 0, Height = 250, Margin = new Thickness(0,14,0,0), Background = Brushes.White, BorderBrush = Brush("#ECE6DA"), BorderThickness = new Thickness(1), ItemsSource = orders };
            orderGrid.Columns.Add(new DataGridTextColumn { Header = "Tanggal", Binding = new System.Windows.Data.Binding("Date"), Width = 105 });
            orderGrid.Columns.Add(new DataGridTextColumn { Header = "Pelanggan", Binding = new System.Windows.Data.Binding("CustomerName"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            orderGrid.Columns.Add(new DataGridTextColumn { Header = "Frame", Binding = new System.Windows.Data.Binding("FrameDescription"), Width = 170 });
            orderGrid.Columns.Add(new DataGridTextColumn { Header = "Lensa", Binding = new System.Windows.Data.Binding("LensDescription"), Width = 170 });
            orderGrid.Columns.Add(new DataGridTextColumn { Header = "OD (SPH/CYL/AXIS)", Binding = new System.Windows.Data.Binding("ODSummary"), Width = 155 });
            orderGrid.Columns.Add(new DataGridTextColumn { Header = "OS (SPH/CYL/AXIS)", Binding = new System.Windows.Data.Binding("OSSummary"), Width = 155 });
            orderGrid.Columns.Add(new DataGridTextColumn { Header = "Total", Binding = new System.Windows.Data.Binding("TotalDisplay"), Width = 130 });
            listStack.Children.Add(orderGrid);
            listPanel.Child = listStack;
            root.Children.Add(listPanel);
            DashboardContent.Children.Add(root);

            framePriceBox.TextChanged += OrderPrice_Changed;
            lensPriceBox.TextChanged += OrderPrice_Changed;
            otherPriceBox.TextChanged += OrderPrice_Changed;
            UpdateOrderTotal();
            ApplyOrderSearch();
        }

        private void OrderCustomer_Changed(object sender, SelectionChangedEventArgs e)
        {
            var customer = orderCustomerBox == null ? null : orderCustomerBox.SelectedItem as Customer;
            if (customer == null) return;

            // Reuse the existing customer record; do not create a second customer for repeat orders.
            var sameCustomer = new Func<string, string, bool>((name, phone) =>
                (!String.IsNullOrWhiteSpace(customer.Phone) && !String.IsNullOrWhiteSpace(phone) && NormalizePhone(customer.Phone) == NormalizePhone(phone)) ||
                (!String.IsNullOrWhiteSpace(customer.Name) && String.Equals(customer.Name.Trim(), (name ?? "").Trim(), StringComparison.OrdinalIgnoreCase)));
            var latestExam = examinations.Where(x => sameCustomer(x.CustomerName, x.Phone))
                .OrderByDescending(x => ParseDateForSort(x.Date)).FirstOrDefault();
            var latestOrder = orders.Where(x => sameCustomer(x.CustomerName, x.CustomerPhone))
                .OrderByDescending(x => ParseDateForSort(x.Date)).FirstOrDefault();

            if (orderDoctorBox != null) orderDoctorBox.Text = latestOrder == null ? "" : latestOrder.Doctor ?? "";
            Action<TextBox, string, string> fill = (box, examValue, orderValue) =>
            {
                if (box != null) box.Text = !String.IsNullOrWhiteSpace(examValue) ? examValue : (orderValue ?? "");
            };
            fill(orderOdSphBox, latestExam == null ? "" : latestExam.ODSPH, latestOrder == null ? "" : latestOrder.ODSPH);
            fill(orderOdCylBox, latestExam == null ? "" : latestExam.ODCYL, latestOrder == null ? "" : latestOrder.ODCYL);
            fill(orderOdAxisBox, latestExam == null ? "" : latestExam.ODAXIS, latestOrder == null ? "" : latestOrder.ODAXIS);
            fill(orderOdAddBox, latestExam == null ? "" : latestExam.ODADD, latestOrder == null ? "" : latestOrder.ODADD);
            fill(orderOdPdBox, latestExam == null ? "" : latestExam.ODPD, latestOrder == null ? "" : latestOrder.ODPD);
            fill(orderOsSphBox, latestExam == null ? "" : latestExam.OSSPH, latestOrder == null ? "" : latestOrder.OSSPH);
            fill(orderOsCylBox, latestExam == null ? "" : latestExam.OSCYL, latestOrder == null ? "" : latestOrder.OSCYL);
            fill(orderOsAxisBox, latestExam == null ? "" : latestExam.OSAXIS, latestOrder == null ? "" : latestOrder.OSAXIS);
            fill(orderOsAddBox, latestExam == null ? "" : latestExam.OSADD, latestOrder == null ? "" : latestOrder.OSADD);
            fill(orderOsPdBox, latestExam == null ? "" : latestExam.OSPD, latestOrder == null ? "" : latestOrder.OSPD);
            if (orderRxNoteBox != null) orderRxNoteBox.Text = latestExam != null && !String.IsNullOrWhiteSpace(latestExam.Notes)
                ? latestExam.Notes : (latestOrder == null ? "" : latestOrder.PrescriptionNotes ?? "");
            if (orderStatus != null)
            {
                var address = String.IsNullOrWhiteSpace(customer.Address) ? "alamat belum tercatat" : customer.Address;
                var rx = latestExam != null ? "Resep pemeriksaan terakhir ikut dimuat." : (latestOrder != null ? "Resep dari pesanan terakhir ikut dimuat." : "Belum ada riwayat resep.");
                orderStatus.Text = customer.Name + " • " + customer.Phone + " • " + address + " | " + rx;
            }
        }

        private void BuildPaymentPage()
        {
            LoadOrders();
            LoadPayments();
            LoadExaminations();
            var root = new StackPanel();
            var form = MakePanel();
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = "CATAT PEMBAYARAN", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,5) });
            stack.Children.Add(new TextBlock { Text = "Pilih jenis pembayaran: tambah DP, cicilan, atau pelunasan. Saldo dihitung otomatis dari seluruh pembayaran.", FontSize = 11, Foreground = Brush("#777168"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,12) });

            var identity = new Grid();
            identity.ColumnDefinitions.Add(new ColumnDefinition());
            identity.ColumnDefinitions.Add(new ColumnDefinition());
            identity.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var orderWrap = new StackPanel { Margin = new Thickness(0,0,10,10) };
            orderWrap.Children.Add(new TextBlock { Text = "Pesanan pelanggan", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,5) });
            paymentOrderBox = new ComboBox { Height = 34, Padding = new Thickness(7,5,7,5), FontSize = 12, DisplayMemberPath = "PaymentLabel" };
            EnableEnterToNext(paymentOrderBox);
            paymentOrderBox.ItemsSource = orders;
            paymentOrderBox.SelectionChanged += PaymentOrder_Changed;
            orderWrap.Children.Add(paymentOrderBox);
            identity.Children.Add(orderWrap);
            paymentDateBox = AddField(identity, "Tanggal pembayaran", 0, 1);
            paymentDateBox.Text = DateTime.Now.ToString("dd-MM-yyyy");
            stack.Children.Add(identity);

            var moneyGrid = MakeInputGrid();
            paymentAmountBox = AddField(moneyGrid, "Jumlah dibayar (Rp)", 0, 0);
            paymentMethodBox = new ComboBox { Height = 34, Padding = new Thickness(7,5,7,5), FontSize = 12, Margin = new Thickness(10,0,0,10) };
            EnableEnterToNext(paymentMethodBox);
            paymentMethodBox.Items.Add("Tunai");
            paymentMethodBox.Items.Add("Transfer");
            paymentMethodBox.Items.Add("QRIS");
            paymentMethodBox.Items.Add("Debit / Kredit");
            paymentMethodBox.Items.Add("Lainnya");
            paymentMethodBox.SelectedIndex = 0;
            var methodWrap = new StackPanel { Margin = new Thickness(10,0,0,10) };
            methodWrap.Children.Add(new TextBlock { Text = "Metode pembayaran", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,5) });
            methodWrap.Children.Add(paymentMethodBox);
            Grid.SetRow(methodWrap, 0);
            Grid.SetColumn(methodWrap, 1);
            moneyGrid.Children.Add(methodWrap);
            paymentNotesBox = AddField(moneyGrid, "Catatan (opsional)", 0, 2);
            paymentCategoryBox = new ComboBox { Height = 34, Padding = new Thickness(7,5,7,5), FontSize = 12, Margin = new Thickness(0,0,10,10) };
            EnableEnterToNext(paymentCategoryBox);
            paymentCategoryBox.Items.Add("DP tambahan");
            paymentCategoryBox.Items.Add("Cicilan");
            paymentCategoryBox.Items.Add("Pelunasan");
            paymentCategoryBox.SelectedIndex = 0;
            var categoryWrap = new StackPanel { Margin = new Thickness(0,0,10,0) };
            categoryWrap.Children.Add(new TextBlock { Text = "Jenis pembayaran", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,5) });
            categoryWrap.Children.Add(paymentCategoryBox);
            Grid.SetRow(categoryWrap, 1);
            Grid.SetColumn(categoryWrap, 0);
            moneyGrid.Children.Add(categoryWrap);
            stack.Children.Add(moneyGrid);

            var balance = new Border { Background = Brush("#20211F"), CornerRadius = new CornerRadius(10), Padding = new Thickness(16,12,16,12), Margin = new Thickness(0,5,0,0) };
            var balanceGrid = new Grid();
            for (int i = 0; i < 3; i++) balanceGrid.ColumnDefinitions.Add(new ColumnDefinition());
            paymentTotalText = BalanceValue(balanceGrid, "TOTAL PESANAN", "Rp 0", 0);
            paymentPaidText = BalanceValue(balanceGrid, "SUDAH DIBAYAR", "Rp 0", 1);
            paymentRemainingText = BalanceValue(balanceGrid, "SISA TAGIHAN", "Rp 0", 2);
            balance.Child = balanceGrid;
            stack.Children.Add(balance);

            var actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0,14,0,0) };
            var save = MakeActionButton("Simpan pembayaran");
            save.Click += AddPayment_Click;
            actions.Children.Add(save);
            paymentStatus = new TextBlock { Text = "Pembayaran tersimpan lokal di komputer ini.", Foreground = Brush("#777168"), FontSize = 11, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12,0,0,0) };
            actions.Children.Add(paymentStatus);
            stack.Children.Add(actions);
            form.Child = stack;
            root.Children.Add(form);

            var listPanel = MakePanel();
            listPanel.Margin = new Thickness(0,16,0,0);
            var listStack = new StackPanel();
            var header = new Grid();
            header.ColumnDefinitions.Add(new ColumnDefinition());
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(250) });
            paymentCount = new TextBlock { Text = "RIWAYAT PEMBAYARAN", FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), VerticalAlignment = VerticalAlignment.Center };
            header.Children.Add(paymentCount);
            paymentSearchBox = new TextBox { Height = 32, Padding = new Thickness(9,5,9,5), FontSize = 12, ToolTip = "Cari nomor kuitansi atau pelanggan" };
            EnableEnterToNext(paymentSearchBox);
            paymentSearchBox.TextChanged += SearchPayments_Changed;
            Grid.SetColumn(paymentSearchBox, 1);            header.Children.Add(paymentSearchBox);
            listStack.Children.Add(header);

            paymentGrid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column, RowHeaderWidth = 0, Height = 260, Margin = new Thickness(0,14,0,0), Background = Brushes.White, BorderBrush = Brush("#ECE6DA"), BorderThickness = new Thickness(1), ItemsSource = payments };
            paymentGrid.Columns.Add(new DataGridTextColumn { Header = "No. Kuitansi", Binding = new System.Windows.Data.Binding("ReceiptNumber"), Width = 165 });
            paymentGrid.Columns.Add(new DataGridTextColumn { Header = "Tanggal", Binding = new System.Windows.Data.Binding("Date"), Width = 105 });
            paymentGrid.Columns.Add(new DataGridTextColumn { Header = "Pelanggan", Binding = new System.Windows.Data.Binding("CustomerName"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            paymentGrid.Columns.Add(new DataGridTextColumn { Header = "Jenis", Binding = new System.Windows.Data.Binding("Category"), Width = 115 });
            paymentGrid.Columns.Add(new DataGridTextColumn { Header = "Metode", Binding = new System.Windows.Data.Binding("Method"), Width = 120 });
            paymentGrid.Columns.Add(new DataGridTextColumn { Header = "Dibayar", Binding = new System.Windows.Data.Binding("AmountDisplay"), Width = 130 });
            listStack.Children.Add(paymentGrid);
            listPanel.Child = listStack;
            root.Children.Add(listPanel);
            DashboardContent.Children.Add(root);

            if (orders.Count > 0) paymentOrderBox.SelectedIndex = 0;
            UpdatePaymentBalance();
            ApplyPaymentSearch();
        }


        private void BuildInvoicePage()
        {
            LoadOrders();
            LoadPayments();
            var root = new StackPanel();
            var panel = MakePanel();
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = "DOKUMEN TRANSAKSI", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,5) });
            stack.Children.Add(new TextBlock { Text = "Invoice berasal dari pesanan. Setiap pembayaran DP atau pelunasan dapat dicetak sebagai kuitansi tersendiri dengan nomor invoice terkait, QR, jumlah diterima, total dibayar, dan sisa tagihan.", FontSize = 11, Foreground = Brush("#777168"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,12) });
            var selectors = new Grid();
            selectors.ColumnDefinitions.Add(new ColumnDefinition());
            selectors.ColumnDefinitions.Add(new ColumnDefinition());
            var ow = new StackPanel { Margin = new Thickness(0,0,10,10) };
            ow.Children.Add(new TextBlock { Text = "Pilih pesanan / invoice", FontSize = 11, Foreground = Brush("#777168") });
            documentOrderBox = new ComboBox { Height = 34, DisplayMemberPath = "PaymentLabel", ItemsSource = orders };
            EnableEnterToNext(documentOrderBox);
            documentOrderBox.SelectionChanged += DocumentOrder_Changed;
            ow.Children.Add(documentOrderBox);
            selectors.Children.Add(ow);
            var pw = new StackPanel { Margin = new Thickness(10,0,0,10) };
            pw.Children.Add(new TextBlock { Text = "Pilih kuitansi pembayaran", FontSize = 11, Foreground = Brush("#777168") });
            documentPaymentBox = new ComboBox { Height = 34, DisplayMemberPath = "ReceiptNumber" };
            EnableEnterToNext(documentPaymentBox);
            documentPaymentBox.SelectionChanged += DocumentPayment_Changed;
            pw.Children.Add(documentPaymentBox);
            Grid.SetColumn(pw, 1);
            selectors.Children.Add(pw);
            stack.Children.Add(selectors);
            // Resep tetap tersedia sebagai cetak terpisah bila pelanggan meminta.
            // Form resep memakai kanvas continuous paper 220 x 140 mm, bukan A4.
            var examWrap = new StackPanel { Margin = new Thickness(0,4,0,4) };
            examWrap.Children.Add(new TextBlock { Text = "Resep (opsional, cetak terpisah)", FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,5) });
            documentExamBox = new ComboBox { Height = 34, DisplayMemberPath = "ExamLabel", ItemsSource = examinations };
            EnableEnterToNext(documentExamBox);
            if (examinations.Count > 0) documentExamBox.SelectedIndex = examinations.Count - 1;
            examWrap.Children.Add(documentExamBox);
            stack.Children.Add(examWrap);
            var actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0,8,0,12) };
            var ib = MakeActionButton("Cetak Invoice"); ib.Click += PrintInvoice_Click; actions.Children.Add(ib);
            var rb = MakeActionButton("Cetak Kuitansi"); rb.Margin = new Thickness(10,0,0,0); rb.Click += PrintReceipt_Click; actions.Children.Add(rb);
            var eb = MakeActionButton("Cetak Resep"); eb.Margin = new Thickness(10,0,0,0); eb.Click += PrintSelectedExamination_Click; actions.Children.Add(eb);
            documentStatus = new TextBlock { Text = "Pilih pesanan, pembayaran, atau resep yang ingin dicetak.", FontSize = 11, Foreground = Brush("#777168"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12,0,0,0) };
            actions.Children.Add(documentStatus);
            stack.Children.Add(actions);
            panel.Child = stack; root.Children.Add(panel);
            var preview = MakePanel(); preview.Margin = new Thickness(0,14,0,0);
            documentPreview = new Border { Background = Brushes.White, Padding = new Thickness(28), BorderBrush = Brush("#D8CBAE"), BorderThickness = new Thickness(1), MinHeight = 280 };
            preview.Child = documentPreview; root.Children.Add(preview);
            DashboardContent.Children.Add(root);
            if (orders.Count > 0) documentOrderBox.SelectedIndex = 0;
            RefreshDocumentPayments(); UpdateDocumentPreview();
        }

        private void DocumentOrder_Changed(object sender, SelectionChangedEventArgs e) { RefreshDocumentPayments(); UpdateDocumentPreview(); }
        private void DocumentPayment_Changed(object sender, SelectionChangedEventArgs e) { UpdateDocumentPreview(); }

        private void RefreshDocumentPayments()
        {
            if (documentPaymentBox == null) return;
            var order = documentOrderBox == null ? null : documentOrderBox.SelectedItem as Order;
            documentPaymentBox.ItemsSource = order == null ? new List<Payment>() : payments.Where(p => p.OrderKey == order.OrderKey).OrderBy(p => p.Date).ToList();
            if (documentPaymentBox.Items.Count > 0) documentPaymentBox.SelectedIndex = documentPaymentBox.Items.Count - 1;
        }

        private Border MakeLetterhead(bool printMode)
        {
            // Compact centered letterhead for the physical 22 cm wide x 14 cm high form.
            // Keep the source logo aspect ratio; never stretch it to fill the header.
            var header = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                // Anchor the letterhead to the top of its reserved row so it
                // sits slightly higher on the printed 220 x 140 mm form.
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0,0,0,5)
            };
            var logo = new Image
            {
                Source = CreatePrintLogoSource(),
                Width = 96, Height = 42, Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            RenderOptions.SetBitmapScalingMode(logo, BitmapScalingMode.HighQuality);
            header.Children.Add(new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Center,
                Child = logo
            });

            header.Children.Add(new TextBlock
            {
                Text = "OPTIK LENTERA", FontSize = 20, FontWeight = FontWeights.Bold,
                Foreground = printMode ? Brushes.Black : Brush("#98752A"),
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0,0,0,0)
            });
            header.Children.Add(new TextBlock
            {
                Text = "Jl. Cibarengkok RT.03 RW.01 Peusar, Kec. Panongan, Kab. Tangerang",
                FontSize = 10, Foreground = printMode ? Brushes.Black : Brush("#51484A"),
                TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0,0,0,0)
            });
            header.Children.Add(new TextBlock
            {
                Text = "Telp/WA: 0858 9312 8257", FontSize = 10,
                Foreground = printMode ? Brushes.Black : Brush("#51484A"),
                TextAlignment = TextAlignment.Center, Margin = new Thickness(0,0,0,0)
            });
            return new Border
            {
                BorderBrush = printMode ? Brushes.Black : Brush("#98752A"),
                BorderThickness = new Thickness(0,0,0,1.5),
                Padding = new Thickness(0,0,0,4),
                Child = header
            };
        }

        // Match the Android QR verification contract exactly:
        // AppConfig.appsScriptUrl + ?verify=<invoice number>.
        // This endpoint verifies the linked invoice in the shared Google Sheets database.
        private const string VerificationWebAppBase = "https://script.google.com/macros/s/AKfycbz6LykoZH9w3LM9elrD5qRhDrEpPWfiK2vb1WYrAD9b-m1NIwLMfkph82EOFRrSZY4/exec";

        private static string BuildVerificationUrl(string invoiceNumber)
        {
            if (String.IsNullOrWhiteSpace(invoiceNumber)) return "";
            return VerificationWebAppBase + "?verify=" + Uri.EscapeDataString(invoiceNumber.Trim());
        }

        private StackPanel MakeDocumentContent(string heading, Order order, Payment payment, bool printMode)
        {
            // Enlarge invoice/receipt artwork to use the Epson LQ-300+II
            // imageable area for the 220 x 140 mm continuous form.
            // Maximum safe area: 203.2 x 131.5 mm = 768 x 497 DIP at 96 DPI.
            // The physical form remains 220 x 140 mm; nothing is printed outside
            // the driver-reported imageable rectangle.
            const double pageWidth = 768.0;
            // Keep the complete artwork inside the single 220 x 140 mm form.
            // The print pipeline rasterizes this fixed canvas as exactly one page.
            const double pageHeight = 497.0;
            var root = new StackPanel
            {
                Width = pageWidth,
                Height = pageHeight,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                ClipToBounds = true,
                Background = Brushes.White
            };

            var page = new Grid { Width = pageWidth, Height = pageHeight, Background = Brushes.White };
            // Allocate the limited 140 mm page height deliberately. The previous
            // fixed rows left only ~29 DIP for FRAME/LENSA, clipping their details.
            // Keep the centered letterhead readable and give the product row real space.
            // Reserve enough height for the complete letterhead: logo, business name,
            // address AND Telp/WA. The old 100-DIP row clipped the phone line.
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(108) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(36) });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(payment == null ? 118 : 178) });
            // Let product cards take only the height their text needs. The flexible
            // remainder belongs below them so the QR/signature footer stays at the
            // bottom of the fixed 220 x 140 mm form without giant empty product boxes.
            page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var header = MakeLetterhead(printMode);
            Grid.SetRow(header, 0);
            page.Children.Add(header);

            var title = new TextBlock
            {
                Text = heading, FontSize = 16, FontWeight = FontWeights.Bold,
                Foreground = printMode ? Brushes.Black : Brush("#25241F"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 4, 0, 4)
            };
            Grid.SetRow(title, 1);
            page.Children.Add(title);

            string invoiceSuffix = new string((order.OrderKey ?? order.OrderId ?? "ORDER").Where(char.IsLetterOrDigit).Take(6).ToArray()).ToUpperInvariant();
            string invoiceNo = !String.IsNullOrWhiteSpace(order.InvoiceNumber) ? order.InvoiceNumber : "BELUM TERSINKRON";

            var details = new Grid { Margin = new Thickness(12, 3, 12, 5) };
            details.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.55, GridUnitType.Star) });
            details.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var identity = new StackPanel { Margin = new Thickness(3, 1, 12, 2), VerticalAlignment = VerticalAlignment.Top };
            identity.Children.Add(new TextBlock
            {
                Text = payment == null ? "NO. INVOICE: " + invoiceNo : "NO. KUITANSI: " + payment.ReceiptNumber,
                FontSize = 12, FontWeight = FontWeights.Bold,
                Foreground = printMode ? Brushes.Black : Brush("#6F5428"),
                TextWrapping = TextWrapping.Wrap,
                TextTrimming = TextTrimming.None,
                MaxWidth = 440, Margin = new Thickness(0, 0, 0, 6)
            });
            if (payment != null)
                identity.Children.Add(new TextBlock
                {
                    Text = "No. Invoice terkait: " + invoiceNo,
                    FontSize = 11, Margin = new Thickness(0, 0, 0, 6),
                    TextWrapping = TextWrapping.Wrap, TextTrimming = TextTrimming.None,
                    MaxWidth = 440
                });
            identity.Children.Add(new TextBlock { Text = "Tanggal: " + (payment == null ? order.Date : payment.Date), FontSize = 10, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4) });
            identity.Children.Add(new TextBlock { Text = "Pelanggan: " + (String.IsNullOrWhiteSpace(order.CustomerName) ? "—" : order.CustomerName), FontSize = 14, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 3) });
            identity.Children.Add(new TextBlock { Text = "WhatsApp: " + (String.IsNullOrWhiteSpace(order.CustomerPhone) ? "—" : order.CustomerPhone), FontSize = 10, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 1, 0, 0) });
            identity.Children.Add(new TextBlock { Text = "Alamat: " + (String.IsNullOrWhiteSpace(order.Address) ? "—" : order.Address), FontSize = 10, TextWrapping = TextWrapping.Wrap, TextTrimming = TextTrimming.CharacterEllipsis, MaxHeight = 22, Margin = new Thickness(0, 1, 0, 0) });
            // Resep tidak dicetak pada formulir invoice/kuitansi 220 x 140 mm.
            // Data resep tetap tersimpan pada pesanan/pemeriksaan, tetapi tidak
            // mengambil ruang dokumen transaksi.
            Grid.SetColumn(identity, 0);
            details.Children.Add(identity);

            var summary = new Border
            {
                BorderBrush = printMode ? Brushes.Black : Brush("#D9C18D"),
                BorderThickness = new Thickness(0.8),
                Padding = new Thickness(8, 5, 8, 5),
                Margin = new Thickness(4, 0, 3, 0),
                VerticalAlignment = VerticalAlignment.Top
            };
            if (payment == null)
            {
                var totals = new StackPanel();
                totals.Children.Add(new TextBlock { Text = "TOTAL PESANAN", FontSize = 9, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Right });
                totals.Children.Add(new TextBlock
                {
                    Text = "Rp " + order.Total.ToString("N0"), FontSize = 15, FontWeight = FontWeights.Bold,
                    Foreground = printMode ? Brushes.Black : Brush("#A78342"), HorizontalAlignment = HorizontalAlignment.Right
                });
                summary.Child = totals;
            }
            else
            {
                // Pada kuitansi, kolom yang sebelumnya dipakai TOTAL PESANAN
                // dialihkan menjadi rincian barang. Tidak ada angka total pesanan.
                var items = new StackPanel();
                items.Children.Add(new TextBlock { Text = "RINCIAN PESANAN", FontSize = 9, FontWeight = FontWeights.Bold, Margin = new Thickness(0,0,0,4) });
                Action<string, string, decimal> itemLine = (label, description, price) =>
                {
                    var line = new StackPanel { Margin = new Thickness(0,2,0,3) };
                    line.Children.Add(new TextBlock { Text = label + ": " + (String.IsNullOrWhiteSpace(description) ? "—" : description), FontSize = 8, TextWrapping = TextWrapping.Wrap });
                    line.Children.Add(new TextBlock { Text = "Rp " + price.ToString("N0"), FontSize = 9, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Right });
                    items.Children.Add(line);
                };
                itemLine("FRAME", order.FrameDescription, order.FramePrice);
                itemLine("LENSA", order.LensDescription, order.LensPrice);
                if (!String.IsNullOrWhiteSpace(order.OtherItem) || order.OtherPrice > 0)
                    itemLine("TAMBAHAN", order.OtherItem, order.OtherPrice);
                items.Children.Add(new TextBlock { Text = "DIBAYAR SEKARANG: Rp " + payment.Amount.ToString("N0"), FontSize = 10, FontWeight = FontWeights.Bold, Margin = new Thickness(0,5,0,0) });
                items.Children.Add(new TextBlock { Text = "Total pembayaran: Rp " + PaidForOrder(order).ToString("N0") + "   |   Sisa: Rp " + Math.Max(0m, order.Total - PaidForOrder(order)).ToString("N0"), FontSize = 8, Margin = new Thickness(0,2,0,0) });
                items.Children.Add(new TextBlock { Text = "Metode: " + (payment.Method ?? "—"), FontSize = 8, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0,2,0,0) });
                summary.Child = items;
            }
            Grid.SetColumn(summary, 1);
            details.Children.Add(summary);
            Grid.SetRow(details, 2);
            page.Children.Add(details);

            // Invoice dan kuitansi sama-sama menampilkan rincian barang agar pelanggan
            // dapat melihat frame, lensa, dan tambahan yang menjadi bagian transaksi.
            if (payment == null)
            {
                var products = new Grid
                {
                    Margin = new Thickness(12, 2, 12, 4),
                    VerticalAlignment = VerticalAlignment.Top
                };
                products.ColumnDefinitions.Add(new ColumnDefinition());
                products.ColumnDefinitions.Add(new ColumnDefinition());
                products.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.72, GridUnitType.Star) });
                Action<int, string, string> addProduct = (column, label, value) =>
                {
                    var card = new Border
                    {
                        BorderBrush = printMode ? Brushes.Black : Brush("#D8CBAE"),
                        BorderThickness = new Thickness(0.8),
                        Margin = new Thickness(column == 0 ? 2 : 5, 2, 5, 2),
                        Padding = new Thickness(8, 5, 8, 5),
                        Background = printMode ? Brushes.White : Brush("#FFFCF6")
                    };
                    var stack = new StackPanel();
                    stack.Children.Add(new TextBlock { Text = label, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = printMode ? Brushes.Black : Brush("#8A6B32") });
                    stack.Children.Add(new TextBlock { Text = value, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 3) });
                    card.Child = stack;
                    Grid.SetColumn(card, column);
                    products.Children.Add(card);
                };
                addProduct(0, "FRAME", order.FrameDescription + "\nRp " + order.FramePrice.ToString("N0"));
                addProduct(1, "LENSA", order.LensDescription + "\nRp " + order.LensPrice.ToString("N0"));
                string extras = string.IsNullOrWhiteSpace(order.OtherItem) ? "—" : order.OtherItem;
                addProduct(2, "TAMBAHAN", extras + "\nRp " + order.OtherPrice.ToString("N0"));
                Grid.SetRow(products, 3);
                page.Children.Add(products);
            }
            else
            {
                // Area bawah kuitansi dikhususkan untuk TERBILANG.
                // Nominal pembayaran sudah tercatat pada data transaksi; di sini
                // tampilkan kalimat terbilang besar tanpa mengulang angka rupiah.
                var receiptPanel = new Border
                {
                    Margin = new Thickness(12, 3, 12, 4),
                    Padding = new Thickness(10, 5, 10, 5),
                    BorderBrush = printMode ? Brushes.Black : Brush("#DDCBA8"),
                    BorderThickness = new Thickness(0, 0.8, 0, 0.8),
                    Background = Brushes.White
                };
                var receiptStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                receiptStack.Children.Add(new TextBlock
                {
                    Text = "PEMBAYARAN DITERIMA",
                    FontSize = 8, FontWeight = FontWeights.SemiBold,
                    TextAlignment = TextAlignment.Center
                });
                receiptStack.Children.Add(new TextBlock
                {
                    Text = "# " + TerbilangRupiah(payment.Amount) + " #",
                    FontSize = 18, FontWeight = FontWeights.Bold,
                    TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(2, 3, 2, 3),
                    Foreground = printMode ? Brushes.Black : Brush("#8A6B32")
                });
                receiptPanel.Child = receiptStack;
                Grid.SetRow(receiptPanel, 3);
                Grid.SetColumnSpan(receiptPanel, 2);
                page.Children.Add(receiptPanel);
            }

            var footer = new Grid
            {
                Height = 98,
                Margin = new Thickness(10, 0, 10, 2),
                VerticalAlignment = VerticalAlignment.Bottom
            };
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.8, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.8, GridUnitType.Star) });

            var thanks = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            thanks.Children.Add(new TextBlock { Text = "Terima kasih atas kepercayaan Anda.", FontSize = 9, FontWeight = FontWeights.SemiBold });
            thanks.Children.Add(new TextBlock { Text = "OPTIK LENTERA • Jelas lihatnya, jelas rejekinya.", FontSize = 8, Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(thanks, 0);
            footer.Children.Add(thanks);

            // QR dokumen WAJIB berisi URL verifikasi Web App Apps Script.
            // Jangan pernah mengganti URL yang kosong dengan teks kuitansi/invoice.
            // Invoice and receipt both open the same Apps Script invoice verification
            // page used by the Android QR. A receipt is linked to its parent invoice.
            string candidateUrl = BuildVerificationUrl(invoiceNo);
            Uri qrUri;
            bool usableUrl = Uri.TryCreate(candidateUrl, UriKind.Absolute, out qrUri) &&
                (qrUri.Scheme == Uri.UriSchemeHttp || qrUri.Scheme == Uri.UriSchemeHttps) &&
                qrUri.Host.Equals("script.google.com", StringComparison.OrdinalIgnoreCase);
            var qrStack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            if (usableUrl)
            {
                qrStack.Children.Add(new Image
                {
                    Source = CreateQrImage(candidateUrl), Width = 78, Height = 78,
                    Stretch = Stretch.Uniform, HorizontalAlignment = HorizontalAlignment.Center,
                    SnapsToDevicePixels = true
                });
                qrStack.Children.Add(new TextBlock { Text = "SCAN VERIFIKASI WEB", FontSize = 9, TextAlignment = TextAlignment.Center });
            }
            else
            {
                qrStack.Children.Add(new TextBlock
                {
                    Text = "QR BELUM\nTERHUBUNG",
                    FontSize = 10, FontWeight = FontWeights.Bold,
                    TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                    Foreground = printMode ? Brushes.Black : Brush("#8B352B"),
                    Width = 108, Height = 108
                });
                qrStack.Children.Add(new TextBlock { Text = "URL VERIFIKASI BELUM ADA", FontSize = 7, TextAlignment = TextAlignment.Center });
            }
            Grid.SetColumn(qrStack, 1);
            footer.Children.Add(qrStack);

            var sign = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(5, 0, 0, 0) };
            sign.Children.Add(new TextBlock { Text = payment == null ? "Hormat kami, OPTIK LENTERA" : "Penerima pembayaran", FontSize = 9, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center });
            sign.Children.Add(new Border { Height = 25, BorderBrush = printMode ? Brushes.Black : Brush("#BDA56F"), BorderThickness = new Thickness(0, 0, 0, 0.8), Margin = new Thickness(0, 0, 0, 1) });
            sign.Children.Add(new TextBlock { Text = "Tanda tangan / cap", FontSize = 8, TextAlignment = TextAlignment.Center });
            Grid.SetColumn(sign, 2);
            footer.Children.Add(sign);

            Grid.SetRow(footer, 4);
            page.Children.Add(footer);
            root.Children.Add(page);
            return root;
        }


        private static string TerbilangRupiah(decimal amount)
        {
            long value = (long)Math.Round(Math.Abs(amount), 0, MidpointRounding.AwayFromZero);
            if (value == 0) return "Nol rupiah";
            string words = TerbilangBilangan(value).Trim();
            if (amount < 0) words = "Minus " + words;
            return System.Globalization.CultureInfo.GetCultureInfo("id-ID").TextInfo.ToTitleCase(words.ToLowerInvariant()) + " rupiah";
        }

        private static string TerbilangBilangan(long value)
        {
            string[] angka = { "Nol", "Satu", "Dua", "Tiga", "Empat", "Lima", "Enam", "Tujuh", "Delapan", "Sembilan", "Sepuluh", "Sebelas" };
            if (value < 12) return angka[value];
            if (value < 20) return TerbilangBilangan(value - 10) + " Belas";
            if (value < 100) return TerbilangBilangan(value / 10) + " Puluh" + (value % 10 == 0 ? "" : " " + TerbilangBilangan(value % 10));
            if (value < 200) return "Seratus" + (value == 100 ? "" : " " + TerbilangBilangan(value - 100));
            if (value < 1000) return TerbilangBilangan(value / 100) + " Ratus" + (value % 100 == 0 ? "" : " " + TerbilangBilangan(value % 100));
            if (value < 2000) return "Seribu" + (value == 1000 ? "" : " " + TerbilangBilangan(value - 1000));
            if (value < 1000000) return TerbilangBilangan(value / 1000) + " Ribu" + (value % 1000 == 0 ? "" : " " + TerbilangBilangan(value % 1000));
            if (value < 1000000000) return TerbilangBilangan(value / 1000000) + " Juta" + (value % 1000000 == 0 ? "" : " " + TerbilangBilangan(value % 1000000));
            if (value < 1000000000000) return TerbilangBilangan(value / 1000000000) + " Miliar" + (value % 1000000000 == 0 ? "" : " " + TerbilangBilangan(value % 1000000000));
            return TerbilangBilangan(value / 1000000000000) + " Triliun" + (value % 1000000000000 == 0 ? "" : " " + TerbilangBilangan(value % 1000000000000));
        }

        private ImageSource CreatePrintLogoSource()
        {
            // Use a clean white background while preserving the original logo colors.
            // Dark background pixels are replaced with white; gold/white logo details remain.
            var source = new BitmapImage(new Uri("pack://application:,,,/Assets/optik_lentera_app_logo.png", UriKind.Absolute));
            var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
            converted.Freeze();
            int stride = converted.PixelWidth * 4;
            byte[] pixels = new byte[stride * converted.PixelHeight];
            converted.CopyPixels(pixels, stride, 0);
            for (int i = 0; i < pixels.Length; i += 4)
            {
                byte blue = pixels[i];
                byte green = pixels[i + 1];
                byte red = pixels[i + 2];
                byte alpha = pixels[i + 3];
                int luminance = (red * 299 + green * 587 + blue * 114) / 1000;
                if (alpha == 0 || luminance < 42)
                {
                    pixels[i] = 255;
                    pixels[i + 1] = 255;
                    pixels[i + 2] = 255;
                    pixels[i + 3] = 255;
                }
                else
                {
                    pixels[i + 3] = 255;
                }
            }
            var result = BitmapSource.Create(converted.PixelWidth, converted.PixelHeight, 96, 96, PixelFormats.Bgra32, null, pixels, stride);
            result.Freeze();
            return result;
        }

        private ImageSource CreateQrImage(string payload)
        {
            // Build QR as frozen WPF vector geometry, not a raster bitmap.
            // Legacy Epson/Windows 7 printer drivers can fail when PrintVisual
            // contains bitmap image sources. Vector modules keep the QR sharp
            // and preserve the original, proven WPF PrintVisual document layout.
            // Medium error correction keeps the symbol less dense than level Q.
            // The printed QR is deliberately oversized for the Epson LQ dot matrix.
            using (var generator = new QRCodeGenerator())
            using (var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M))
            {
                var modules = data.ModuleMatrix;
                int count = modules.Count;
                const double quiet = 4.0;
                const double moduleSize = 4.5;
                double extent = (count + quiet * 2) * moduleSize;

                var geometry = new GeometryGroup();
                for (int y = 0; y < count; y++)
                {
                    for (int x = 0; x < modules[y].Length; x++)
                    {
                        if (modules[y][x])
                        {
                            geometry.Children.Add(new RectangleGeometry(new Rect(
                                (x + quiet) * moduleSize,
                                (y + quiet) * moduleSize,
                                moduleSize,
                                moduleSize)));
                        }                    }
                }

                var drawing = new DrawingGroup();
                drawing.Children.Add(new GeometryDrawing(Brushes.White, null,
                    new RectangleGeometry(new Rect(0, 0, extent, extent))));
                drawing.Children.Add(new GeometryDrawing(Brushes.Black, null, geometry));
                drawing.Freeze();

                var image = new DrawingImage(drawing);
                image.Freeze();
                return image;
            }
        }

        private void UpdateDocumentPreview()
        {
            if (documentPreview == null) return;
            var order = documentOrderBox == null ? null : documentOrderBox.SelectedItem as Order;
            var payment = documentPaymentBox == null ? null : documentPaymentBox.SelectedItem as Payment;
            if (order == null)
            {
                documentPreview.Child = new TextBlock { Text = "Belum ada pesanan. Buat pesanan terlebih dahulu.", Foreground = Brush("#777168") };
                if (documentStatus != null) documentStatus.Text = "Tidak ada data pesanan.";
                return;
            }
            try
            {
                documentPreview.Child = MakeDocumentContent(payment == null ? "INVOICE PESANAN" : "KUITANSI PEMBAYARAN", order, payment, false);
                if (documentStatus != null) documentStatus.Text = payment == null ? "Pratinjau invoice." : "Pratinjau kuitansi " + payment.ReceiptNumber + ".";
            }
            catch (Exception ex)
            {
                // Keep the invoice page usable even if preview rendering fails.
                documentPreview.Child = new TextBlock { Text = "Pratinjau dokumen belum dapat dibuat. Gunakan tombol cetak atau periksa data transaksi.\n" + ex.Message, Foreground = Brush("#9A5A42"), TextWrapping = TextWrapping.Wrap };
                if (documentStatus != null) documentStatus.Text = "Pratinjau mengalami kendala; halaman tetap bisa digunakan.";
            }
        }

        private void PrintInvoice_Click(object sender, RoutedEventArgs e)
        {
            var order = documentOrderBox == null ? null : documentOrderBox.SelectedItem as Order;
            if (order == null) { documentStatus.Text = "Pilih pesanan terlebih dahulu."; return; }
            if (!order.ApiSynced || String.IsNullOrWhiteSpace(order.InvoiceNumber)) { documentStatus.Text = "Invoice belum tersinkron ke server. Cetak setelah koneksi berhasil."; return; }
            PrintDocumentVisual(MakeDocumentContent("INVOICE PESANAN", order, null, true), "Invoice OPTIK LENTERA", true);
        }

        private void PrintReceipt_Click(object sender, RoutedEventArgs e)
        {
            var order = documentOrderBox == null ? null : documentOrderBox.SelectedItem as Order;
            var payment = documentPaymentBox == null ? null : documentPaymentBox.SelectedItem as Payment;
            if (order == null || payment == null) { documentStatus.Text = "Pilih pembayaran untuk mencetak kuitansi."; return; }
            if (!payment.ApiSynced || String.IsNullOrWhiteSpace(payment.ReceiptNumber) || payment.ReceiptNumber.StartsWith("MENUNGGU-", StringComparison.OrdinalIgnoreCase)) { documentStatus.Text = "Kuitansi belum tersinkron ke server. Cetak setelah koneksi berhasil."; return; }
            // Prevent issuing a zero-value receipt when payment data has not loaded correctly.
            if (payment.Amount <= 0) { documentStatus.Text = "Nominal pembayaran belum terbaca dari DATA_PEMBAYARAN. Kuitansi diblokir agar tidak tercetak Rp 0."; return; }
            PrintDocumentVisual(MakeDocumentContent("KUITANSI PEMBAYARAN", order, payment, true), "Kuitansi OPTIK LENTERA", true);
        }

        private void PrintExamination_Click(object sender, RoutedEventArgs e)
        {
            var exam = examGrid == null ? null : examGrid.SelectedItem as Examination;
            PrintSelectedExamination(exam);
        }

        private void PrintSelectedExamination_Click(object sender, RoutedEventArgs e)
        {
            // Dokumen resep dari halaman transaksi mengikuti pesanan yang sedang
            // dipilih, sehingga staf tidak perlu memilih riwayat pemeriksaan lain.
            var order = documentOrderBox == null ? null : documentOrderBox.SelectedItem as Order;
            if (order != null)
            {
                var exam = new Examination
                {
                    CustomerName = order.CustomerName,
                    Date = order.Date,
                    ODSPH = order.ODSPH, ODCYL = order.ODCYL, ODAXIS = order.ODAXIS,
                    ODADD = order.ODADD, ODPD = order.ODPD,
                    OSSPH = order.OSSPH, OSCYL = order.OSCYL, OSAXIS = order.OSAXIS,
                    OSADD = order.OSADD, OSPD = order.OSPD,
                    Notes = String.IsNullOrWhiteSpace(order.PrescriptionNotes) ? order.Notes : order.PrescriptionNotes
                };

                // Jika pesanan lama tidak menyimpan resep, cari pemeriksaan
                // pelanggan yang sama; jangan pernah mengambil pemeriksaan pelanggan lain.
                bool hasOrderRx = new[] { exam.ODSPH, exam.ODCYL, exam.ODAXIS, exam.ODADD, exam.ODPD,
                    exam.OSSPH, exam.OSCYL, exam.OSAXIS, exam.OSADD, exam.OSPD }
                    .Any(value => !String.IsNullOrWhiteSpace(value));
                if (!hasOrderRx)
                {
                    var matching = examinations
                        .Where(x => String.Equals((x.CustomerName ?? "").Trim(), (order.CustomerName ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(x => String.Equals((x.Date ?? "").Trim(), (order.Date ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
                        .FirstOrDefault();
                    if (matching != null) exam = matching;
                }

                bool hasRx = new[] { exam.ODSPH, exam.ODCYL, exam.ODAXIS, exam.ODADD, exam.ODPD,
                    exam.OSSPH, exam.OSCYL, exam.OSAXIS, exam.OSADD, exam.OSPD }
                    .Any(value => !String.IsNullOrWhiteSpace(value));
                if (!hasRx)
                {
                    if (documentStatus != null) documentStatus.Text = "Data resep belum diisi pada pesanan atau pemeriksaan pelanggan ini.";
                    return;
                }
                PrintDocumentVisual(MakePrescriptionContent(exam), "Resep OPTIK LENTERA", true);
                if (documentStatus != null) documentStatus.Text = "Resep dicetak mengikuti pesanan " + order.CustomerName + ".";
                return;
            }

            var selected = documentExamBox == null ? null : documentExamBox.SelectedItem as Examination;
            PrintSelectedExamination(selected);
        }

        private void PrintSelectedExamination(Examination exam)
        {
            if (exam == null)
            {
                if (documentStatus != null) documentStatus.Text = "Pilih hasil pemeriksaan terlebih dahulu.";
                if (examStatus != null) examStatus.Text = "Pilih satu riwayat pemeriksaan terlebih dahulu.";
                return;
            }
            PrintDocumentVisual(MakePrescriptionContent(exam), "Resep OPTIK LENTERA", true);
        }

        private StackPanel MakePrescriptionContent(Examination exam)
        {
            var root = new StackPanel
            {
                Width = 733,
                Height = 461,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                ClipToBounds = true,
                Background = Brushes.White
            };
            root.Children.Add(MakeLetterhead(true));
            root.Children.Add(new TextBlock { Text = "RESEP KACAMATA", FontSize = 18, FontWeight = FontWeights.Bold, Foreground = Brushes.Black, TextAlignment = TextAlignment.Center, Margin = new Thickness(0,2,0,2) });
            var identity = new Grid { Margin = new Thickness(0,0,0,4) };
            identity.ColumnDefinitions.Add(new ColumnDefinition());
            identity.ColumnDefinitions.Add(new ColumnDefinition());
            identity.Children.Add(new TextBlock { Text = "Nama: " + exam.CustomerName, FontSize = 12, Foreground = Brush("#292823") });
            var date = new TextBlock { Text = "Tanggal: " + exam.Date, FontSize = 12, Foreground = Brush("#292823"), TextAlignment = TextAlignment.Right };
            Grid.SetColumn(date,1); identity.Children.Add(date); root.Children.Add(identity);
            root.Children.Add(new TextBlock { Text = "HASIL PEMERIKSAAN", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Brush("#A7833F"), Margin = new Thickness(0,0,0,4) });
            root.Children.Add(BuildCylinderAxisDiagram(exam.ODAXIS, exam.OSAXIS));
            var table = new Grid { Margin = new Thickness(0,0,0,4) };
            for (int i=0;i<6;i++) table.ColumnDefinitions.Add(new ColumnDefinition());
            for (int i=0;i<3;i++) table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            string[][] values = new string[][] {
                new string[] { "MATA", "SPH", "CYL", "AXIS", "ADD", "PD" },
                new string[] { "OD • KANAN", exam.ODSPH, exam.ODCYL, exam.ODAXIS, exam.ODADD, exam.ODPD },
                new string[] { "OS • KIRI", exam.OSSPH, exam.OSCYL, exam.OSAXIS, exam.OSADD, exam.OSPD }
            };
            for (int r=0;r<3;r++) for (int col=0;col<6;col++)
            {
                var cell = new Border { BorderBrush = Brush("#D8D0C2"), BorderThickness = new Thickness(0,0,1,1), Padding = new Thickness(7,4,7,4), Background = r==0 ? Brush("#F2EBDD") : Brushes.White };
                cell.Child = new TextBlock { Text = values[r][col] ?? "", FontSize = 12, FontWeight = r==0 ? FontWeights.Bold : FontWeights.Normal, Foreground = Brush("#292823"), TextAlignment = col==0 ? TextAlignment.Left : TextAlignment.Center };
                Grid.SetRow(cell,r); Grid.SetColumn(cell,col); table.Children.Add(cell);
            }
            root.Children.Add(table);
            if (!string.IsNullOrWhiteSpace(exam.Notes))
            {
                root.Children.Add(new TextBlock { Text = "CATATAN", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brush("#A7833F"), Margin = new Thickness(0,2,0,3) });
                root.Children.Add(new TextBlock { Text = exam.Notes, FontSize = 10, Foreground = Brush("#292823"), TextWrapping = TextWrapping.Wrap, TextTrimming = TextTrimming.CharacterEllipsis, MaxHeight = 24, Margin = new Thickness(0,0,0,5) });
            }
            root.Children.Add(new TextBlock { Text = "Terima kasih telah mempercayakan kebutuhan penglihatan Anda kepada OPTIK LENTERA.", FontSize = 9, Foreground = Brush("#777168"), TextAlignment = TextAlignment.Center, Margin = new Thickness(0,4,0,0) });
            if (!String.IsNullOrWhiteSpace(exam.QrPayload))
            {
                var qrFooter = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0,5,0,0) };
                qrFooter.Children.Add(new Image { Source = CreateQrImage(exam.QrPayload), Width = 68, Height = 68, Stretch = Stretch.Uniform });
                qrFooter.Children.Add(new TextBlock { Text = "SCAN UNTUK VERIFIKASI RESEP", FontSize = 8, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8,0,0,0) });
                root.Children.Add(qrFooter);
            }
            return root;
        }

        private Border BuildCylinderAxisDiagram(string odAxis, string osAxis)
        {
            var panel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            panel.Children.Add(BuildAxisDial("OD • KANAN", odAxis));
            panel.Children.Add(BuildAxisDial("OS • KIRI", osAxis));
            var outer = new StackPanel();
            outer.Children.Add(new TextBlock
            {
                Text = "DIAGRAM SUMBU SILINDER (AXIS)",
                FontSize = 10, FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black, TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 5)
            });
            outer.Children.Add(panel);
            return new Border
            {
                BorderBrush = Brushes.Black, BorderThickness = new Thickness(1),
                Padding = new Thickness(6), Margin = new Thickness(0, 0, 0, 4),
                Child = outer
            };
        }

        private Border BuildAxisDial(string eye, string axisText)
        {
            double axis;
            bool hasAxis = double.TryParse(axisText, out axis);
            var canvas = new Canvas { Width = 116, Height = 94, Background = Brushes.White };
            const double cx = 58, cy = 47, radius = 37;
            canvas.Children.Add(new Ellipse
            {
                Width = radius * 2, Height = radius * 2,
                Stroke = Brushes.Black, StrokeThickness = 1,
                Fill = Brushes.White
            });
            Canvas.SetLeft(canvas.Children[0], cx - radius);
            Canvas.SetTop(canvas.Children[0], cy - radius);

            for (int degree = 0; degree < 180; degree += 15)
            {
                double angle = degree * Math.PI / 180.0;
                double dx = Math.Cos(angle) * radius;
                double dy = Math.Sin(angle) * radius;
                canvas.Children.Add(new Line
                {
                    X1 = cx - dx, Y1 = cy - dy, X2 = cx + dx, Y2 = cy + dy,
                    Stroke = Brushes.Black, StrokeThickness = degree % 30 == 0 ? 0.8 : 0.45,
                    Opacity = degree % 30 == 0 ? 0.8 : 0.45
                });
            }

            if (hasAxis && axis >= 0 && axis <= 180)
            {
                double angle = axis * Math.PI / 180.0;
                double dx = Math.Cos(angle) * (radius + 3);
                double dy = Math.Sin(angle) * (radius + 3);
                canvas.Children.Add(new Line
                {
                    X1 = cx - dx, Y1 = cy - dy, X2 = cx + dx, Y2 = cy + dy,
                    Stroke = Brushes.Black, StrokeThickness = 2.5
                });
            }

            var label = new TextBlock
            {
                Text = eye + "    AXIS: " + (hasAxis ? axisText + "°" : "—"),
                FontSize = 9, FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black, TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 2)
            };
            var content = new StackPanel();
            content.Children.Add(label);
            content.Children.Add(canvas);
            return new Border
            {
                BorderBrush = Brushes.Black, BorderThickness = new Thickness(0.6),
                Margin = new Thickness(5, 0, 5, 0), Padding = new Thickness(3),
                Child = content
            };
        }

        // Automated, printer-free layout proof used by GitHub Actions.
        // Generates exact-size 300 DPI PNGs for invoice, receipt and prescription.
        public static int RunPrintLayoutSmoke(string outputDirectory)
        {
            try
            {
                Directory.CreateDirectory(outputDirectory);
                var window = new MainWindow();
                var order = new Order
                {
                    OrderId = "SMOKE-20261127-001", InvoiceNumber = "INV-SMOKE-0001", Date = "27-11-2026",
                    InvoiceVerificationUrl = BuildVerificationUrl("SMOKE-INVOICE-TOKEN-001"),
                    CustomerName = "CONTOH PELANGGAN", CustomerPhone = "081234567890",
                    FrameBrand = "LENTERA", FrameModel = "CLASSIC 01", FrameColor = "HITAM",
                    FramePrice = 350000m, LensType = "BLUECUT", LensSize = "1.56",
                    LensCoating = "ANTI REFLEKSI", LensPrice = 450000m,
                    OtherItem = "KAIN PEMBERSIH", OtherPrice = 15000m
                };
                var payment = new Payment
                {
                    ReceiptNumber = "KW-SMOKE-0001", InvoiceNumber = order.InvoiceNumber, OrderKey = order.OrderKey,
                    ReceiptVerificationUrl = BuildVerificationUrl("SMOKE-RECEIPT-TOKEN-001"),
                    Date = "27-11-2026", Amount = 400000m, Method = "TRANSFER"
                };
                window.payments.Add(payment);
                var exam = new Examination
                {
                    CustomerName = order.CustomerName, Date = order.Date,
                    ODSPH = "-1.25", ODCYL = "-0.50", ODAXIS = "90", ODADD = "0.00", ODPD = "32",
                    OSSPH = "-1.00", OSCYL = "-0.25", OSAXIS = "85", OSADD = "0.00", OSPD = "31",
                    Notes = "Contoh pemeriksaan untuk validasi tata letak digital."
                };

                window.RenderSmokeDocument(window.MakeDocumentContent("INVOICE PESANAN", order, null, true), Path.Combine(outputDirectory, "01-invoice.png"));
                window.RenderSmokeDocument(window.MakeDocumentContent("KUITANSI PEMBAYARAN", order, payment, true), Path.Combine(outputDirectory, "02-kuitansi.png"));

                var prescription = window.MakePrescriptionContent(exam);
                double usedHeight = 0;
                foreach (UIElement child in prescription.Children)
                {
                    var element = child as FrameworkElement;
                    if (element == null) continue;
                    element.Measure(new Size(733, double.PositiveInfinity));
                    usedHeight += element.DesiredSize.Height;
                }
                if (usedHeight > 461.0)
                    throw new InvalidOperationException("Resep melebihi tinggi formulir: " + usedHeight.ToString("0.0") + " / 461 DIP.");
                window.RenderSmokeDocument(prescription, Path.Combine(outputDirectory, "03-resep.png"));
                File.WriteAllText(Path.Combine(outputDirectory, "VALIDATION.txt"),
                    "PASS\r\nCanvas: 220 x 140 mm landscape\r\nRaster: 2599 x 1654 px at 300 DPI\r\nInvoice, kuitansi, resep: rendered without printer access.\r\nPrescription content height: " + usedHeight.ToString("0.0") + " / 461 DIP.\r\n");
                return 0;
            }
            catch (Exception ex)
            {
                Directory.CreateDirectory(outputDirectory);
                File.WriteAllText(Path.Combine(outputDirectory, "VALIDATION-FAILED.txt"), ex.ToString());
                Console.Error.WriteLine(ex.ToString());
                return 1;
            }
        }

        private void RenderSmokeDocument(StackPanel content, string filePath)
        {
            const double formWidth = 22.0 * 96.0 / 2.54;
            const double formHeight = 14.0 * 96.0 / 2.54;
            const double horizontalMargin = 13.0 * 96.0 / 25.4;
            const double verticalMargin = 9.0 * 96.0 / 25.4;
            double safeWidth = formWidth - horizontalMargin * 2;
            double safeHeight = formHeight - verticalMargin * 2;

            content.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            if (content.DesiredSize.Width <= 0 || content.DesiredSize.Height <= 0 ||
                content.DesiredSize.Width > formWidth + 1 || content.DesiredSize.Height > formHeight + 1)
                throw new InvalidOperationException("Ukuran konten di luar kanvas 22 x 14 cm: " + content.DesiredSize);

            var fitted = new Viewbox
            {
                Width = safeWidth, Height = safeHeight,
                Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly,
                Child = content
            };
            var page = new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(horizontalMargin, verticalMargin, horizontalMargin, verticalMargin),
                Width = formWidth, Height = formHeight, ClipToBounds = true, Child = fitted
            };
            page.Measure(new Size(formWidth, formHeight));
            page.Arrange(new Rect(0, 0, formWidth, formHeight));
            page.UpdateLayout();

            const double dpi = 300.0;
            var bitmap = new RenderTargetBitmap(2599, 1654, dpi, dpi, PixelFormats.Pbgra32);
            bitmap.Render(page);
            bitmap.Freeze();
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (var stream = File.Create(filePath)) encoder.Save(stream);

            int stride = bitmap.PixelWidth * 4;
            byte[] pixels = new byte[stride * bitmap.PixelHeight];
            bitmap.CopyPixels(pixels, stride, 0);
            long darkPixels = 0;
            for (int i = 0; i < pixels.Length; i += 4)
                if (pixels[i + 3] > 0 && (pixels[i] < 235 || pixels[i + 1] < 235 || pixels[i + 2] < 235)) darkPixels++;
            if (darkPixels < 1000)
                throw new InvalidOperationException("Hasil render kosong atau hampir kosong: " + Path.GetFileName(filePath));
        }

        private async void PrintDocumentVisual(StackPanel content, string title, bool landscape)
        {
            try
            {
                // Digital preview is a fixed 220 x 140 mm sheet. It is not used
                // as the physical printer layout because every driver has a
                // different imageable area.
                double formWidth = (landscape ? 22.0 : 14.0) * 96.0 / 2.54;
                double formHeight = (landscape ? 14.0 : 22.0) * 96.0 / 2.54;

                content.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                if (content.DesiredSize.Width <= 0 || content.DesiredSize.Height <= 0 ||
                    content.DesiredSize.Width > formWidth + 1.0 ||
                    content.DesiredSize.Height > formHeight + 1.0)
                {
                    MessageBox.Show("Ukuran isi dokumen tidak valid untuk kertas 22 × 14 cm. Pencetakan dibatalkan.",
                        "OPTIK LENTERA", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var previewPage = new Viewbox
                {
                    Width = formWidth,
                    Height = formHeight,
                    Stretch = Stretch.Uniform,
                    StretchDirection = StretchDirection.DownOnly,
                    Child = content
                };
                previewPage.Measure(new Size(formWidth, formHeight));
                previewPage.Arrange(new Rect(0, 0, formWidth, formHeight));
                previewPage.UpdateLayout();

                // Render onto an opaque white sheet. Rendering the Viewbox
                // directly leaves transparent pixels outside the document;
                // legacy GDI/BMP conversion can dither those alpha pixels into
                // dark patterned bands on Epson dot-matrix output.
                var opaquePreviewPage = new Border
                {
                    Width = formWidth,
                    Height = formHeight,
                    Background = Brushes.White,
                    Child = previewPage
                };
                opaquePreviewPage.Measure(new Size(formWidth, formHeight));
                opaquePreviewPage.Arrange(new Rect(0, 0, formWidth, formHeight));
                opaquePreviewPage.UpdateLayout();

                const double previewDpi = 300.0;
                var previewBitmap = new RenderTargetBitmap(
                    (int)Math.Ceiling(formWidth * previewDpi / 96.0),
                    (int)Math.Ceiling(formHeight * previewDpi / 96.0),
                    previewDpi, previewDpi, PixelFormats.Pbgra32);
                previewBitmap.Render(opaquePreviewPage);
                previewBitmap.Freeze();

                // Detach both temporary parents so the document visual can be
                // safely reused by the physical-printer layout below.
                opaquePreviewPage.Child = null;
                previewPage.Child = null;

                var previewWindow = new Window
                {
                    Title = "Pratinjau 22 x 14 cm - " + title,
                    Width = 900, Height = 620, MinWidth = 720, MinHeight = 520,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = this, Background = Brush("#F1EEE8"),
                    ResizeMode = ResizeMode.CanResize
                };

                bool continueToPrint = false;
                var layout = new DockPanel { Margin = new Thickness(12) };
                var toolbar = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 0, 0, 12)
                };
                var saveButton = MakeActionButton("Simpan Pratinjau PNG");
                saveButton.Margin = new Thickness(0, 0, 8, 0);
                saveButton.Click += (sender, args) => SaveDocumentPreviewPng(previewBitmap, title);
                var cancelButton = MakeActionButton("Tutup");
                cancelButton.Margin = new Thickness(0, 0, 8, 0);
                cancelButton.Click += (sender, args) => previewWindow.Close();
                var printButton = MakeActionButton("Cetak Setelah Dicek");
                printButton.Click += (sender, args) => { continueToPrint = true; previewWindow.Close(); };
                toolbar.Children.Add(saveButton);
                toolbar.Children.Add(cancelButton);
                toolbar.Children.Add(printButton);
                DockPanel.SetDock(toolbar, Dock.Top);
                layout.Children.Add(toolbar);

                var previewImage = new Image
                {
                    Source = previewBitmap,
                    Width = formWidth,
                    Height = formHeight,
                    Stretch = Stretch.Fill,
                    SnapsToDevicePixels = true
                };
                var pageFrame = new Border
                {
                    Background = Brushes.White,
                    BorderBrush = Brush("#B9AD98"),                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(8),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Stretch,
                    Child = new Viewbox { Stretch = Stretch.Uniform, Child = previewImage }
                };
                layout.Children.Add(pageFrame);
                previewWindow.Content = layout;
                previewWindow.ShowDialog();

                if (!continueToPrint) return;

                var dialog = new PrintDialog();
                if (dialog.ShowDialog() != true) return;
                if (dialog.PrintQueue == null)
                    throw new InvalidOperationException("Printer belum dipilih.");

                // Explicitly request the application's required custom form.
                // The Epson driver can expose Letter as the PrintDialog ticket even
                // when the 220 x 140 mm user form exists in Printing Preferences.
                // Orientation alone therefore is not enough: request media size too.
                var selectedTicket = dialog.PrintTicket ?? dialog.PrintQueue.UserPrintTicket;
                var requestedTicket = new System.Printing.PrintTicket();
                requestedTicket.PageMediaSize = new System.Printing.PageMediaSize(formWidth, formHeight);
                requestedTicket.PageOrientation = landscape
                    ? System.Printing.PageOrientation.Landscape
                    : System.Printing.PageOrientation.Portrait;
                var validation = dialog.PrintQueue.MergeAndValidatePrintTicket(selectedTicket, requestedTicket);
                var validatedTicket = validation.ValidatedPrintTicket;
                if (validatedTicket == null)
                    throw new InvalidOperationException("Driver tidak menghasilkan pengaturan cetak yang valid.");

                validatedTicket.PageOrientation = landscape
                    ? System.Printing.PageOrientation.Landscape
                    : System.Printing.PageOrientation.Portrait;

                var media = validatedTicket.PageMediaSize;
                double mediaWidth = media == null || !media.Width.HasValue ? 0 : media.Width.Value;
                double mediaHeight = media == null || !media.Height.HasValue ? 0 : media.Height.Value;
                double expectedWidth = formWidth;
                double expectedHeight = formHeight;
                bool correctMedia =
                    (Math.Abs(mediaWidth - expectedWidth) <= 2.0 && Math.Abs(mediaHeight - expectedHeight) <= 2.0) ||
                    (Math.Abs(mediaWidth - expectedHeight) <= 2.0 && Math.Abs(mediaHeight - expectedWidth) <= 2.0);
                if (!correctMedia)
                {
                    MessageBox.Show(
                        "Ukuran kertas pada driver bukan 22 × 14 cm. Pilih ukuran formulir khusus 220 × 140 mm di pengaturan Epson. " +
                        "Ukuran yang terbaca: " + (mediaWidth * 25.4 / 96.0).ToString("0.0") + " × " +
                        (mediaHeight * 25.4 / 96.0).ToString("0.0") + " mm. Pencetakan dihentikan agar dokumen tidak salah skala.",
                        "Ukuran kertas Epson tidak cocok", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var capabilities = dialog.PrintQueue.GetPrintCapabilities(validatedTicket);
                var imageable = capabilities == null ? null : capabilities.PageImageableArea;
                if (imageable == null)
                    throw new InvalidOperationException("Driver Epson tidak memberikan data area cetak.");

                // Use the classic GDI PrintDocument pipeline for the physical print.
                // WPF FixedDocument has a known landscape pagination/orientation issue
                // on some .NET Framework / legacy printer-driver combinations: a
                // landscape FixedPage can still be sent as portrait. GDI exposes the
                // final printable bounds after applying DEVMODE Landscape.
                string printerName = dialog.PrintQueue.FullName;
                if (documentStatus != null)
                    documentStatus.Text = "Mengirim dokumen ke Epson...";

                // Do not block the WPF UI while the legacy Epson driver or
                // Windows spooler is processing the raster job. The frozen
                // preview bitmap is safe to read from this worker thread.
                Exception physicalPrintError = null;
                await System.Threading.Tasks.Task.Run(() =>
                {
                    var printerDocument = new System.Drawing.Printing.PrintDocument();
                    printerDocument.PrinterSettings.PrinterName = printerName;
                    if (!printerDocument.PrinterSettings.IsValid)
                        throw new InvalidOperationException("Printer Epson tidak tersedia pada jalur cetak Windows.");
    
                    int paperWidth = (int)Math.Round(220.0 / 25.4 * 100.0);
                    int paperHeight = (int)Math.Round(140.0 / 25.4 * 100.0);

                    // GDI must use a paper form actually registered in the Epson
                    // driver. A newly constructed PaperSize is only a request and
                    // can be silently replaced by the driver's default form,
                    // producing a trailing line-only sheet even when WPF validated
                    // the correct 220 x 140 mm print ticket.
                    System.Drawing.Printing.PaperSize selectedPaper = null;
                    bool driverLandscape = false;
                    foreach (System.Drawing.Printing.PaperSize candidate in printerDocument.PrinterSettings.PaperSizes)
                    {
                        bool directMatch = Math.Abs(candidate.Width - paperWidth) <= 3 &&
                                           Math.Abs(candidate.Height - paperHeight) <= 3;
                        bool rotatedMatch = Math.Abs(candidate.Width - paperHeight) <= 3 &&
                                            Math.Abs(candidate.Height - paperWidth) <= 3;
                        if (directMatch || rotatedMatch)
                        {
                            selectedPaper = candidate;
                            driverLandscape = rotatedMatch;
                            break;
                        }
                    }
                    if (selectedPaper == null)
                        throw new InvalidOperationException(
                            "Driver Epson tidak menyediakan formulir 220 x 140 mm untuk jalur cetak GDI. " +
                            "Pencetakan dihentikan agar tidak menghasilkan lembar kedua.");
                    printerDocument.DefaultPageSettings.PaperSize = selectedPaper;
                    printerDocument.DefaultPageSettings.Landscape = driverLandscape;
                    printerDocument.DefaultPageSettings.Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0);
                    printerDocument.OriginAtMargins = false;

                    // Submit a normal single-page print job. PrintPage below draws the
                    // single raster sheet and explicitly sets HasMorePages=false.
                    // Avoid PrintRange.SomePages here: this job has no page-range dialog,
                    // and legacy Epson continuous-form drivers can interpret that range
                    // state inconsistently when resolving the custom form.
                    printerDocument.PrinterSettings.PrintRange = System.Drawing.Printing.PrintRange.AllPages;

                    printerDocument.PrintController = new System.Drawing.Printing.StandardPrintController();

                    int physicalPageCount = 0;
                    var printDiagnostics = new System.Text.StringBuilder();
                    printerDocument.QueryPageSettings += (sender, queryArgs) =>
                    {
                        queryArgs.PageSettings.PaperSize = selectedPaper;
                        queryArgs.PageSettings.Landscape = driverLandscape;
                        queryArgs.PageSettings.Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0);
                    };
                    printerDocument.PrintPage += (sender, printArgs) =>
                    {
                        // This form is deliberately one page. Some legacy Epson
                        // continuous-form drivers report a trailing printable band
                        // as a second GDI page; never send that spill page.
                        physicalPageCount++;
                        printArgs.HasMorePages = false;
                        if (physicalPageCount > 1)
                        {
                            printArgs.Cancel = true;
                            return;
                        }
    
                        System.Drawing.RectangleF printable = printArgs.Graphics.VisibleClipBounds;
                        printDiagnostics.AppendLine("Page event: " + physicalPageCount);
                        printDiagnostics.AppendLine("PaperSize: " + selectedPaper.PaperName + " " +
                            selectedPaper.Width + "x" + selectedPaper.Height + " (1/100 inch)");
                        printDiagnostics.AppendLine("Landscape: " + driverLandscape);
                        printDiagnostics.AppendLine("PageBounds: " + printArgs.PageBounds);
                        printDiagnostics.AppendLine("MarginBounds: " + printArgs.MarginBounds);
                        printDiagnostics.AppendLine("VisibleClipBounds: " + printable);
                        printDiagnostics.AppendLine("DPI: " + printArgs.Graphics.DpiX + "x" + printArgs.Graphics.DpiY);
                        if (landscape && printable.Width <= printable.Height)
                        {
                            physicalPrintError = new InvalidOperationException(
                                "Windows/Epson masih memberikan bidang cetak tegak (" +
                                printable.Width.ToString("0") + " × " + printable.Height.ToString("0") +
                                " dalam 1/100 inci). Job dihentikan; desain tidak diputar paksa.");
                            printArgs.Cancel = true;
                            return;
                        }
    
                        // Fit the complete 220 x 140 mm preview inside the driver's
                        // actual landscape imageable area without stretching or cropping.
                        float scale = Math.Min(printable.Width / (float)previewBitmap.PixelWidth,
                                               printable.Height / (float)previewBitmap.PixelHeight);
                        float drawWidth = previewBitmap.PixelWidth * scale;
                        float drawHeight = previewBitmap.PixelHeight * scale;
                        float drawX = printable.Left + (printable.Width - drawWidth) / 2f;
                        float drawY = printable.Top + (printable.Height - drawHeight) / 2f;
    
                        // Hard-clip raster output to the single printable rectangle.
                        // This prevents edge pixels from overflowing into a second
                        // form feed on continuous stationery.
                        var graphicsState = printArgs.Graphics.Save();
                        printArgs.Graphics.SetClip(printable);
    
                        var bitmapEncoder = new BmpBitmapEncoder();
                        bitmapEncoder.Frames.Add(BitmapFrame.Create(previewBitmap));
                        using (var bitmapStream = new MemoryStream())
                        {
                            bitmapEncoder.Save(bitmapStream);
                            bitmapStream.Position = 0;
                            using (var sourceBitmap = new System.Drawing.Bitmap(bitmapStream))
                            using (var printBitmap = new System.Drawing.Bitmap(
                                sourceBitmap.Width,
                                sourceBitmap.Height,
                                System.Drawing.Imaging.PixelFormat.Format24bppRgb))
                            {
                                // Flatten to opaque 24-bit RGB before sending to the
                                // Epson driver. Avoid carrying premultiplied alpha from
                                // WPF's Pbgra32 raster into legacy GDI halftoning.
                                using (var flattenGraphics = System.Drawing.Graphics.FromImage(printBitmap))
                                {
                                    flattenGraphics.Clear(System.Drawing.Color.White);
                                    flattenGraphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
                                    flattenGraphics.DrawImage(
                                        sourceBitmap,
                                        new System.Drawing.Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height));
                                }
    
                                printArgs.Graphics.DrawImage(
                                    printBitmap,
                                    new System.Drawing.RectangleF(drawX, drawY, drawWidth, drawHeight));
                            }
                        }
                        printArgs.Graphics.Restore(graphicsState);
                        printArgs.HasMorePages = false;
                    };
    
                    printerDocument.DocumentName = title;
                    printerDocument.Print();
                    try
                    {
                        string diagnosticFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                        diagnosticFolder = Path.Combine(diagnosticFolder, "OptikLenteraWin7");
                        Directory.CreateDirectory(diagnosticFolder);
                        File.WriteAllText(Path.Combine(diagnosticFolder, "print-diagnostic.txt"),
                            "Document: " + title + Environment.NewLine +
                            "Requested form: 220x140 mm" + Environment.NewLine +
                            "PrintRange: " + printerDocument.PrinterSettings.PrintRange + Environment.NewLine +
                            "FromPage/ToPage: " + printerDocument.PrinterSettings.FromPage + "/" +
                                printerDocument.PrinterSettings.ToPage + Environment.NewLine +
                            "Page events: " + physicalPageCount + Environment.NewLine + printDiagnostics.ToString());
                    }
                    catch { /* Diagnostics must never interrupt printing. */ }
                    if (physicalPrintError != null)
                        throw physicalPrintError;
                });

                if (documentStatus != null)
                    documentStatus.Text = "Dokumen dikirim ke antrean printer (220 × 140 mm).";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pratinjau atau pencetakan gagal: " + ex.Message, "OPTIK LENTERA",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveDocumentPreviewPng(BitmapSource previewBitmap, string title)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Simpan bukti pratinjau dokumen 22 x 14 cm",
                FileName = (title ?? "Dokumen").Replace(" ", "-") + "-Preview-22x14cm.png",
                DefaultExt = ".png",
                Filter = "PNG Image (*.png)|*.png"
            };
            if (dialog.ShowDialog(this) != true) return;
            try
            {
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(previewBitmap));
                using (var stream = File.Create(dialog.FileName)) encoder.Save(stream);
                MessageBox.Show("Pratinjau digital berhasil disimpan. Periksa file PNG ini terlebih dahulu; tidak ada kertas atau tinta yang digunakan.", "OPTIK LENTERA",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan pratinjau: " + ex.Message, "OPTIK LENTERA",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BuildReportPage()
        {
            LoadOrders(); LoadPayments();
            var root = new StackPanel();
            var panel = MakePanel();
            var st = new StackPanel();
            var sales = orders.Sum(o => o.Total);
            var paid = orders.Sum(o => PaidForOrder(o));
            var due = orders.Sum(o => Math.Max(0m, o.Total - PaidForOrder(o)));
            st.Children.Add(new TextBlock { Text = "RINGKASAN USAHA", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = Brush("#292823"), Margin = new Thickness(0,0,0,14) });
            st.Children.Add(new TextBlock { Text = "Jumlah pesanan: " + orders.Count, FontSize = 13, Margin = new Thickness(0,4,0,4) });
            st.Children.Add(new TextBlock { Text = "Nilai seluruh pesanan: Rp " + sales.ToString("N0"), FontSize = 13, Margin = new Thickness(0,4,0,4) });
            st.Children.Add(new TextBlock { Text = "Pembayaran diterima: Rp " + paid.ToString("N0"), FontSize = 13, Margin = new Thickness(0,4,0,4) });
            st.Children.Add(new TextBlock { Text = "Sisa tagihan: Rp " + due.ToString("N0"), FontSize = 13, FontWeight = FontWeights.Bold, Foreground = Brush("#A78342"), Margin = new Thickness(0,4,0,4) });
            panel.Child = st; root.Children.Add(panel);
            var list = MakePanel(); list.Margin = new Thickness(0,14,0,0);
            var grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column, RowHeaderWidth = 0, Height = 320, ItemsSource = orders, Background = Brushes.White, BorderBrush = Brush("#ECE6DA"), BorderThickness = new Thickness(1) };
            grid.Columns.Add(new DataGridTextColumn { Header = "Tanggal", Binding = new System.Windows.Data.Binding("Date"), Width = 110 });
            grid.Columns.Add(new DataGridTextColumn { Header = "Pelanggan", Binding = new System.Windows.Data.Binding("CustomerName"), Width = new DataGridLength(1,DataGridLengthUnitType.Star) });
            grid.Columns.Add(new DataGridTextColumn { Header = "Total", Binding = new System.Windows.Data.Binding("TotalDisplay"), Width = 130 });
            list.Child = grid; root.Children.Add(list);
            DashboardContent.Children.Add(root);
        }

        private TextBlock BalanceValue(Grid grid, string caption, string value, int column)
        {
            var panel = new StackPanel { Margin = new Thickness(column == 0 ? 0 : 12,0,0,0) };
            panel.Children.Add(new TextBlock { Text = caption, Foreground = Brush("#C8A45D"), FontSize = 10, FontWeight = FontWeights.Bold });
            var result = new TextBlock { Text = value, Foreground = Brush("#F7F3EA"), FontSize = 18, FontWeight = FontWeights.Bold, Margin = new Thickness(0,4,0,0) };
            panel.Children.Add(result);
            Grid.SetColumn(panel, column);
            grid.Children.Add(panel);
            return result;
        }

        private void PaymentOrder_Changed(object sender, SelectionChangedEventArgs e) { UpdatePaymentBalance(); }

        private decimal PaidForOrder(Order order)
        {
            if (order == null) return 0;
            // DATA_PESANAN menyimpan ringkasan DP/total dibayar, sedangkan DATA_PEMBAYARAN
            // menyimpan rincian kuitansi. Gunakan nilai terbesar agar DP yang sudah
            // tercatat di pesanan tetap dihitung meski tabel kuitansi belum terbaca.
            var paymentRowsTotal = payments.Where(p =>
                String.Equals(p.OrderKey, order.OrderKey, StringComparison.OrdinalIgnoreCase) ||
                (!String.IsNullOrWhiteSpace(order.InvoiceNumber) && String.Equals(p.InvoiceNumber, order.InvoiceNumber, StringComparison.OrdinalIgnoreCase)))
                .Sum(p => p.Amount);
            return Math.Max(paymentRowsTotal, Math.Max(order.TotalPaid, order.InitialPayment));
        }

        private void UpdatePaymentBalance()
        {
            if (paymentTotalText == null) return;
            var order = paymentOrderBox == null ? null : paymentOrderBox.SelectedItem as Order;
            var total = order == null ? 0 : order.Total;
            var paid = PaidForOrder(order);
            paymentTotalText.Text = "Rp " + total.ToString("N0");
            paymentPaidText.Text = "Rp " + paid.ToString("N0");
            paymentRemainingText.Text = "Rp " + Math.Max(0, total - paid).ToString("N0");
        }

        private void AddPayment_Click(object sender, RoutedEventArgs e)
        {
            var order = paymentOrderBox == null ? null : paymentOrderBox.SelectedItem as Order;
            if (order == null) { paymentStatus.Text = "Belum ada pesanan. Buat pesanan terlebih dahulu."; return; }
            var amount = ParsePrice(paymentAmountBox.Text);
            if (amount <= 0) { paymentStatus.Text = "Masukkan jumlah pembayaran yang valid."; return; }
            var remaining = order.Total - PaidForOrder(order);
            if (remaining <= 0) { paymentStatus.Text = "Pesanan ini sudah lunas."; return; }
            if (amount > remaining) { paymentStatus.Text = "Jumlah melebihi sisa tagihan Rp " + remaining.ToString("N0") + "."; return; }
            var category = paymentCategoryBox == null || paymentCategoryBox.SelectedItem == null ? "DP tambahan" : paymentCategoryBox.SelectedItem.ToString();
            if (category == "Pelunasan" && amount != remaining) { paymentStatus.Text = "Untuk pelunasan, jumlah harus tepat sebesar sisa tagihan Rp " + remaining.ToString("N0") + "."; return; }
            if (category != "Pelunasan" && amount >= remaining) { paymentStatus.Text = "Jumlah ini akan melunasi tagihan. Pilih Pelunasan agar jenis kuitansi sesuai."; return; }
            if (String.IsNullOrWhiteSpace(order.InvoiceNumber))
            {
                TrySendOrder(order);
                if (String.IsNullOrWhiteSpace(order.InvoiceNumber)) { paymentStatus.Text = "Invoice belum tersambung ke database. Pembayaran belum dikirim."; return; }
            }
            var method = paymentMethodBox.SelectedItem == null ? "Tunai" : paymentMethodBox.SelectedItem.ToString();
            if (method == "Debit / Kredit") method = "Debit/kartu";
            var dateText = Read(paymentDateBox);
            var record = new Payment {
                ReceiptNumber = "MENUNGGU-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant(),
                OrderKey = order.OrderKey, InvoiceNumber = order.InvoiceNumber, ApiRequestId = Guid.NewGuid().ToString("N"), ApiSynced = false,
                OrderDate = order.Date, CustomerName = order.CustomerName, CustomerPhone = order.CustomerPhone,
                Date = dateText, Amount = amount, Method = method, Category = category,
                Notes = Read(paymentNotesBox), OrderTotal = order.Total
            };
            payments.Add(record);
            if (!SavePayments()) { payments.Remove(record); paymentStatus.Text = "Gagal menyimpan pembayaran lokal."; return; }
            var sent = TrySendPayment(record);
            SavePayments();
            if (!sent) { paymentStatus.Text = "Pembayaran tersimpan lokal, belum terkirim. Akan dicoba lagi saat data dimuat."; ApplyPaymentSearch(); return; }
            paymentAmountBox.Clear();
            paymentNotesBox.Clear();
            if (paymentCategoryBox != null) paymentCategoryBox.SelectedIndex = 0;
            UpdatePaymentBalance();
            ApplyPaymentSearch();
            paymentStatus.Text = "Pembayaran tersimpan. No. kuitansi: " + record.ReceiptNumber;
        }

        private void SearchPayments_Changed(object sender, TextChangedEventArgs e) { ApplyPaymentSearch(); }

        private void ApplyPaymentSearch()
        {
            if (paymentGrid == null) return;
            var query = paymentSearchBox == null ? "" : (paymentSearchBox.Text ?? "").Trim();
            paymentGrid.ItemsSource = payments.Where(p => query.Length == 0 ||
                p.ReceiptNumber.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                p.CustomerName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (paymentCount != null) paymentCount.Text = "RIWAYAT PEMBAYARAN  •  " + payments.Count + " transaksi";
        }

        private void LoadPayments()
        {
            payments.Clear();
            try { if (File.Exists(paymentFile)) { var loaded = new JavaScriptSerializer().Deserialize<List<Payment>>(File.ReadAllText(paymentFile)); if (loaded != null) foreach (var item in loaded) payments.Add(item); } }
            catch { MessageBox.Show("Data pembayaran lokal belum dapat dibaca. File tidak dihapus.", "OPTIK LENTERA", MessageBoxButton.OK, MessageBoxImage.Warning); }
            try
            {
                foreach (var row in SharedApi.ReadTable("DATA_PEMBAYARAN"))
                {
                    var receipt = SharedApi.Text(row, "Nomor Kuitansi", "No. Kuitansi", "Nomor Kwitansi", "No Kwitansi", "No Kuitansi", "Nomor Bukti Pembayaran");
                    if (String.IsNullOrWhiteSpace(receipt)) receipt = SharedApi.TextByTokens(row, "kuitansi");
                    var invoice = SharedApi.Text(row, "Nomor Invoice", "No. Invoice", "Invoice", "No Invoice");
                    if (String.IsNullOrWhiteSpace(invoice)) invoice = SharedApi.TextByTokens(row, "invoice");
                    if (receipt.Length == 0) continue;
                    var linked = orders.FirstOrDefault(x => String.Equals(x.InvoiceNumber, invoice, StringComparison.OrdinalIgnoreCase));
                    var amount = SharedApi.Money(row, "Jumlah Pembayaran", "Jumlah dibayar", "Nominal", "Nominal Pembayaran", "Jumlah Bayar", "Total Dibayar", "Dibayar Sekarang");
                    if (amount <= 0) amount = SharedApi.MoneyByTokens(row, "jumlah", "bayar");
                    if (amount <= 0) amount = SharedApi.MoneyByTokens(row, "nominal");
                    if (amount <= 0) amount = SharedApi.MoneyByTokens(row, "total", "dibayar");
                    var remotePayment = new Payment {
                        ReceiptNumber = receipt, InvoiceNumber = invoice, OrderKey = invoice, ApiSynced = true,
                        ReceiptPdf = SharedApi.Text(row, "PDF Kuitansi", "Link PDF Kuitansi", "Receipt PDF"),
                        ReceiptVerificationUrl = BuildVerificationUrl(SharedApi.Text(row, "Token Verifikasi")),
                        OrderDate = linked == null ? "" : linked.Date,
                        CustomerName = linked == null ? SharedApi.Text(row, "Nama pelanggan", "Nama Pelanggan") : linked.CustomerName,
                        CustomerPhone = linked == null ? "" : linked.CustomerPhone,
                        Date = SharedApi.Text(row, "Tanggal Pembayaran", "Tanggal"),
                        Category = SharedApi.Text(row, "Jenis Pembayaran", "Kategori Pembayaran", "Kategori", "Category"),
                        Amount = amount,
                        Method = SharedApi.Text(row, "Metode Pembayaran", "Metode"),
                        Notes = SharedApi.Text(row, "Catatan", "Keterangan Pembayaran"),
                        OrderTotal = linked == null ? 0 : linked.Total
                    };
                    // Data server adalah sumber utama. Perbarui cache lokal yang memiliki
                    // nomor kuitansi sama agar nilai Amount lama/kosong tidak menimpa nominal asli.
                    var existing = payments.FirstOrDefault(x => String.Equals(x.ReceiptNumber, receipt, StringComparison.OrdinalIgnoreCase));
                    if (existing == null) payments.Add(remotePayment);
                    else {
                        if (amount > 0) existing.Amount = amount;
                        if (!String.IsNullOrWhiteSpace(remotePayment.InvoiceNumber)) existing.InvoiceNumber = remotePayment.InvoiceNumber;
                        if (!String.IsNullOrWhiteSpace(remotePayment.Date)) existing.Date = remotePayment.Date;
                        if (!String.IsNullOrWhiteSpace(remotePayment.Method)) existing.Method = remotePayment.Method;
                        if (!String.IsNullOrWhiteSpace(remotePayment.Category)) existing.Category = remotePayment.Category;
                        if (!String.IsNullOrWhiteSpace(remotePayment.ReceiptPdf)) existing.ReceiptPdf = remotePayment.ReceiptPdf;
                        if (!String.IsNullOrWhiteSpace(remotePayment.ReceiptVerificationUrl)) existing.ReceiptVerificationUrl = remotePayment.ReceiptVerificationUrl;
                        if (!String.IsNullOrWhiteSpace(remotePayment.CustomerName)) existing.CustomerName = remotePayment.CustomerName;
                        existing.OrderKey = remotePayment.OrderKey;
                        existing.OrderTotal = remotePayment.OrderTotal;
                        existing.ApiSynced = true;
                    }
                }
            }
            catch { }
            foreach (var pending in payments.Where(x => !x.ApiSynced && !String.IsNullOrWhiteSpace(x.ApiRequestId)).ToList()) TrySendPayment(pending);
            SavePayments();
        }

        private bool SavePayments()
        {
            try
            {
                var folder = Path.GetDirectoryName(paymentFile);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                File.WriteAllText(paymentFile, new JavaScriptSerializer().Serialize(payments.ToList()));
                return true;
            }
            catch (Exception ex) { MessageBox.Show("Pembayaran gagal disimpan: " + ex.Message, "OPTIK LENTERA", MessageBoxButton.OK, MessageBoxImage.Error); return false; }
        }

        private Grid MakeInputGrid()
        {
            var grid = new Grid { Margin = new Thickness(0,0,0,3) };
            for (int i = 0; i < 3; i++) grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            return grid;
        }

        private TextBlock SectionCaption(string text)
        {
            return new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Brush("#A78342"), Margin = new Thickness(0,12,0,8) };
        }

        private decimal ParsePrice(string value)
        {
            decimal result;
            var cleaned = (value ?? "").Replace("Rp", "").Replace(".", "").Replace(",", "").Trim();
            return decimal.TryParse(cleaned, out result) && result > 0 ? result : 0;
        }

        private void OrderPrice_Changed(object sender, TextChangedEventArgs e) { UpdateOrderTotal(); }

        private void UpdateOrderTotal()
        {
            if (orderTotalText == null) return;
            var total = ParsePrice(framePriceBox == null ? "" : framePriceBox.Text) +
                        ParsePrice(lensPriceBox == null ? "" : lensPriceBox.Text) +
                        ParsePrice(otherPriceBox == null ? "" : otherPriceBox.Text);
            orderTotalText.Text = "Rp " + total.ToString("N0");
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            var customer = orderCustomerBox == null ? null : orderCustomerBox.SelectedItem as Customer;
            if (customer == null) { orderStatus.Text = "Pilih pelanggan terlebih dahulu. Tambahkan di menu Pelanggan jika belum ada."; return; }
            var framePrice = ParsePrice(framePriceBox.Text);
            var lensPrice = ParsePrice(lensPriceBox.Text);
            var otherPrice = ParsePrice(otherPriceBox.Text);
            if (framePrice <= 0 || lensPrice <= 0) { orderStatus.Text = "Harga frame dan lensa wajib diisi."; return; }
            var record = new Order {
                OrderId = Guid.NewGuid().ToString("N"), ApiRequestId = Guid.NewGuid().ToString("N"), ApiSynced = false,
                Date = Read(orderDateBox), CustomerName = customer.Name, CustomerPhone = customer.Phone, Address = customer.Address,
                Doctor = Read(orderDoctorBox), ODSPH = Read(orderOdSphBox), ODCYL = Read(orderOdCylBox), ODAXIS = Read(orderOdAxisBox), ODADD = Read(orderOdAddBox), ODPD = Read(orderOdPdBox),
                OSSPH = Read(orderOsSphBox), OSCYL = Read(orderOsCylBox), OSAXIS = Read(orderOsAxisBox), OSADD = Read(orderOsAddBox), OSPD = Read(orderOsPdBox), PrescriptionNotes = Read(orderRxNoteBox),
                FrameBrand = Read(frameBrandBox), FrameModel = Read(frameModelBox), FrameColor = Read(frameColorBox), FramePrice = framePrice,
                LensType = Read(lensTypeBox), LensSize = Read(lensSizeBox), LensCoating = Read(lensCoatingBox), LensPrice = lensPrice,
                OtherItem = Read(otherItemBox), OtherPrice = otherPrice, Notes = Read(orderNotesBox)
            };
            orders.Add(record);
            if (!SaveOrders()) { orders.Remove(record); orderStatus.Text = "Gagal menyimpan pesanan lokal."; return; }
            var sent = TrySendOrder(record);
            SaveOrders();
            orderDoctorBox.Clear(); orderOdSphBox.Clear(); orderOdCylBox.Clear(); orderOdAxisBox.Clear(); orderOdAddBox.Clear(); orderOdPdBox.Clear();
            orderOsSphBox.Clear(); orderOsCylBox.Clear(); orderOsAxisBox.Clear(); orderOsAddBox.Clear(); orderOsPdBox.Clear(); orderRxNoteBox.Clear();
            frameBrandBox.Clear(); frameModelBox.Clear(); frameColorBox.Clear(); framePriceBox.Clear();
            lensTypeBox.Clear(); lensSizeBox.Clear(); lensCoatingBox.Clear(); lensPriceBox.Clear();
            otherItemBox.Clear(); otherPriceBox.Clear(); orderNotesBox.Clear();
            ApplyOrderSearch();
            orderStatus.Text = sent ? "Pesanan terkirim ke database Android. Invoice: " + record.InvoiceNumber
                : "Pesanan tersimpan lokal, belum terkirim ke server. Akan dicoba lagi saat data dimuat.";
        }

        private void SearchOrders_Changed(object sender, TextChangedEventArgs e) { ApplyOrderSearch(); }

        private void ApplyOrderSearch()
        {
            if (orderGrid == null) return;
            var query = orderSearchBox == null ? "" : (orderSearchBox.Text ?? "").Trim();
            orderGrid.ItemsSource = orders.Where(x => query.Length == 0 ||
                x.CustomerName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                x.FrameDescription.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                x.LensDescription.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (orderCount != null) orderCount.Text = "DAFTAR PESANAN  •  " + orders.Count + " data";
        }

        private void LoadOrders()
        {
            if (examinations.Count == 0) LoadExaminations();
            orders.Clear();
            try
            {
                if (File.Exists(orderFile))
                {
                    var loaded = new JavaScriptSerializer().Deserialize<List<Order>>(File.ReadAllText(orderFile));
                    if (loaded != null) foreach (var saved in loaded) orders.Add(saved);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data pesanan lokal belum dapat dibaca. File tidak dihapus. " + ex.Message,
                    "OPTIK LENTERA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            try
            {
                var sheetRowIndex = 1;
                foreach (var row in SharedApi.ReadTable("DATA_PESANAN"))
                {
                    sheetRowIndex++;
                    var invoice = SharedApi.Text(row, "Nomor Invoice", "No. Invoice", "No Invoice", "Invoice", "Nomor Faktur", "No Faktur");
                    var item = new Order
                    {
                        // A row remains visible even when a legacy invoice header is blank or named differently.
                        OrderId = !String.IsNullOrWhiteSpace(invoice) ? invoice : "SHEET-" + sheetRowIndex.ToString("D5"),
                        InvoiceNumber = invoice, ApiSynced = true,
                        InvoicePdf = SharedApi.Text(row, "PDF Invoice", "Link PDF Invoice", "Invoice PDF"),
                        InvoiceVerificationUrl = String.IsNullOrWhiteSpace(SharedApi.Text(row, "URL Verifikasi Invoice", "Link Verifikasi Invoice", "QR Invoice"))
                            ? BuildVerificationUrl(SharedApi.Text(row, "Token Verifikasi Invoice", "Token Invoice"))
                            : SharedApi.Text(row, "URL Verifikasi Invoice", "Link Verifikasi Invoice", "QR Invoice"),
                        Date = SharedApi.Text(row, "Cap waktu", "Tanggal Pesanan", "Tanggal", "Timestamp"),
                        CustomerName = SharedApi.Text(row, "Nama pelanggan", "Nama Pelanggan", "Nama"),
                        CustomerPhone = SharedApi.Text(row, "Nomor HP / WhatsApp", "Nomor HP/WA", "Nomor WhatsApp", "No HP", "No. HP"),
                        FrameBrand = SharedApi.Text(row, "Frame - merek model warna", "Frame - merek / model / warna", "Frame - Keterangan", "Deskripsi frame", "Frame", "Merek frame"),
                        FramePrice = SharedApi.Money(row, "Harga frame", "Harga Frame", "Harga frame (Rp)", "Harga Frame (Rp)", "Frame - Harga", "Frame - harga", "Biaya frame", "Harga bingkai"),
                        LensType = SharedApi.Text(row, "Jenis lensa", "Tipe lensa"),
                        LensSize = SharedApi.Text(row, "Lensa - jenis ukuran coating", "Lensa - jenis / ukuran / coating", "Lensa - Keterangan", "Deskripsi lensa", "Lensa", "Ukuran lensa", "Indeks lensa"),
                        LensPrice = SharedApi.Money(row, "Harga lensa", "Harga Lensa", "Harga lensa (Rp)", "Harga Lensa (Rp)", "Lensa - Harga", "Lensa - harga", "Biaya lensa"),
                        OtherItem = SharedApi.Text(row, "Lain-lain", "Lain-lain - Keterangan", "Lain-lain - keterangan", "Keterangan biaya lain", "Barang tambahan", "Item tambahan"),
                        OtherPrice = SharedApi.Money(row, "Harga lain-lain", "Harga lain lain", "Lain-lain - Harga", "Lain-lain - harga", "Harga tambahan", "Harga lainnya", "Biaya tambahan"),
                        StoredTotal = SharedApi.Money(row, "Total", "Total Pesanan", "Total harga", "Jumlah total"),
                        InitialPayment = SharedApi.Money(row, "DP Awal", "Uang muka", "DP"),
                        TotalPaid = SharedApi.Money(row, "Total Dibayar", "Total pembayaran", "Sudah Dibayar"),
                        Remaining = SharedApi.Money(row, "Sisa Tagihan", "Sisa", "Belum Dibayar"),
                        Status = SharedApi.Text(row, "Status Pengerjaan", "Status Pesanan", "Status"),
                        Doctor = SharedApi.Text(row, "Dokter / Optometris", "Dokter", "Optometris", "Pemeriksa"),
                        Address = SharedApi.Text(row, "Alamat pelanggan", "Alamat"),
                        ODSPH = SharedApi.Text(row, "OD SPH", "SPH OD", "SPH (OD)", "OD - SPH"),
                        ODCYL = SharedApi.Text(row, "OD CYL", "CYL OD", "CYL (OD)", "OD - CYL"),
                        ODAXIS = SharedApi.Text(row, "OD AXIS", "AXIS OD", "AXIS (OD)", "OD - AXIS"),
                        ODADD = SharedApi.Text(row, "OD ADD", "ADD OD", "ADD (OD)", "OD - ADD"),
                        ODPD = SharedApi.Text(row, "OD PD", "PD OD", "PD (OD)", "OD - PD"),
                        OSSPH = SharedApi.Text(row, "OS SPH", "SPH OS", "SPH (OS)", "OS - SPH"),
                        OSCYL = SharedApi.Text(row, "OS CYL", "CYL OS", "CYL (OS)", "OS - CYL"),
                        OSAXIS = SharedApi.Text(row, "OS AXIS", "AXIS OS", "AXIS (OS)", "OS - AXIS"),
                        OSADD = SharedApi.Text(row, "OS ADD", "ADD OS", "ADD (OS)", "OS - ADD"),
                        OSPD = SharedApi.Text(row, "OS PD", "PD OS", "PD (OS)", "OS - PD"),
                        PrescriptionNotes = SharedApi.Text(row, "Catatan resep", "Catatan Pemeriksaan"),
                        Notes = SharedApi.Text(row, "Catatan invoice", "Catatan", "Catatan pesanan")
                    };

                    // Fallback alias untuk variasi judul kolom dari Google Form/Sheets lama.
                    if (String.IsNullOrWhiteSpace(item.Address)) item.Address = SharedApi.TextByTokens(row, "alamat");
                    if (item.InitialPayment == 0) item.InitialPayment = SharedApi.MoneyByTokens(row, "dp");
                    if (item.TotalPaid == 0) item.TotalPaid = SharedApi.MoneyByTokens(row, "total", "dibayar");
                    if (item.TotalPaid == 0) item.TotalPaid = SharedApi.MoneyByTokens(row, "jumlah", "dibayar");
                    if (item.Remaining == 0) item.Remaining = SharedApi.MoneyByTokens(row, "sisa", "tagihan");
                    if (String.IsNullOrWhiteSpace(item.Doctor)) item.Doctor = SharedApi.TextByTokens(row, "dokter");
                    if (String.IsNullOrWhiteSpace(item.FrameBrand)) item.FrameBrand = SharedApi.TextByTokens(row, "frame", "merek");
                    if (String.IsNullOrWhiteSpace(item.LensSize)) item.LensSize = SharedApi.TextByTokens(row, "lensa", "jenis");
                    // Header lama kadang menaruh OD/OS di belakang nama parameter.
                    if (item.FramePrice == 0) item.FramePrice = SharedApi.MoneyByTokens(row, "harga", "frame");
                    if (item.LensPrice == 0) item.LensPrice = SharedApi.MoneyByTokens(row, "harga", "lensa");
                    if (item.OtherPrice == 0) item.OtherPrice = SharedApi.MoneyByTokens(row, "harga", "lain");
                    if (String.IsNullOrWhiteSpace(item.ODSPH)) item.ODSPH = SharedApi.TextByTokens(row, "od", "sph");
                    if (String.IsNullOrWhiteSpace(item.ODCYL)) item.ODCYL = SharedApi.TextByTokens(row, "od", "cyl");
                    if (String.IsNullOrWhiteSpace(item.ODAXIS)) item.ODAXIS = SharedApi.TextByTokens(row, "od", "axis");
                    if (String.IsNullOrWhiteSpace(item.ODADD)) item.ODADD = SharedApi.TextByTokens(row, "od", "add");
                    if (String.IsNullOrWhiteSpace(item.ODPD)) item.ODPD = SharedApi.TextByTokens(row, "od", "pd");
                    if (String.IsNullOrWhiteSpace(item.OSSPH)) item.OSSPH = SharedApi.TextByTokens(row, "os", "sph");
                    if (String.IsNullOrWhiteSpace(item.OSCYL)) item.OSCYL = SharedApi.TextByTokens(row, "os", "cyl");
                    if (String.IsNullOrWhiteSpace(item.OSAXIS)) item.OSAXIS = SharedApi.TextByTokens(row, "os", "axis");
                    if (String.IsNullOrWhiteSpace(item.OSADD)) item.OSADD = SharedApi.TextByTokens(row, "os", "add");
                    if (String.IsNullOrWhiteSpace(item.OSPD)) item.OSPD = SharedApi.TextByTokens(row, "os", "pd");

                    // Jangan buang pesanan lama hanya karena nomor invoice kosong.
                    // Untuk baris tanpa invoice, cegah duplikasi cache berdasarkan pelanggan,
                    // tanggal, dan nominal produk yang sama.
                    var duplicate = !String.IsNullOrWhiteSpace(invoice)
                        ? orders.FirstOrDefault(x => String.Equals(x.InvoiceNumber, invoice, StringComparison.OrdinalIgnoreCase))
                        : orders.FirstOrDefault(x =>
                            String.IsNullOrWhiteSpace(x.InvoiceNumber) &&
                            String.Equals((x.CustomerName ?? "").Trim(), (item.CustomerName ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                            String.Equals((x.Date ?? "").Trim(), (item.Date ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                            x.FramePrice == item.FramePrice && x.LensPrice == item.LensPrice && x.OtherPrice == item.OtherPrice);
                    if (duplicate == null && !String.IsNullOrWhiteSpace(item.CustomerName))
                        orders.Add(item);
                    else if (duplicate != null)
                    {
                        // Server data wins over stale local cache, without deleting local records.
                        duplicate.OrderId = item.OrderId;
                        duplicate.ApiSynced = true;
                        duplicate.InvoiceNumber = item.InvoiceNumber;
                        duplicate.InvoicePdf = item.InvoicePdf;
                        duplicate.InvoiceVerificationUrl = item.InvoiceVerificationUrl;
                        duplicate.Date = item.Date;
                        duplicate.CustomerName = item.CustomerName;
                        duplicate.CustomerPhone = item.CustomerPhone;
                        duplicate.Address = item.Address;
                        duplicate.FrameBrand = item.FrameBrand;
                        duplicate.FrameModel = item.FrameModel;
                        duplicate.FrameColor = item.FrameColor;
                        duplicate.FramePrice = item.FramePrice;
                        duplicate.LensType = item.LensType;
                        duplicate.LensSize = item.LensSize;
                        duplicate.LensCoating = item.LensCoating;
                        duplicate.LensPrice = item.LensPrice;
                        duplicate.OtherItem = item.OtherItem;
                        duplicate.OtherPrice = item.OtherPrice;
                        duplicate.StoredTotal = item.StoredTotal;
                        duplicate.InitialPayment = item.InitialPayment;
                        duplicate.TotalPaid = item.TotalPaid;
                        duplicate.Remaining = item.Remaining;
                        duplicate.Status = item.Status;
                        duplicate.Notes = item.Notes;
                        duplicate.Doctor = item.Doctor;
                        duplicate.ODSPH = item.ODSPH; duplicate.ODCYL = item.ODCYL; duplicate.ODAXIS = item.ODAXIS; duplicate.ODADD = item.ODADD; duplicate.ODPD = item.ODPD;
                        duplicate.OSSPH = item.OSSPH; duplicate.OSCYL = item.OSCYL; duplicate.OSAXIS = item.OSAXIS; duplicate.OSADD = item.OSADD; duplicate.OSPD = item.OSPD;
                        duplicate.PrescriptionNotes = item.PrescriptionNotes;
                    }
                }
                foreach (var pending in orders.Where(x => !x.ApiSynced && !String.IsNullOrWhiteSpace(x.ApiRequestId)).ToList())
                    TrySendOrder(pending);
                SaveOrders();
            }
            catch (Exception ex)
            {
                if (orderStatus != null) orderStatus.Text = "Gagal membaca pesanan: " + ex.Message;
            }
        }

        private bool SaveOrders()
        {
            try
            {
                var folder = Path.GetDirectoryName(orderFile);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                File.WriteAllText(orderFile, new JavaScriptSerializer().Serialize(orders.ToList()));
                return true;
            }
            catch (Exception ex) { MessageBox.Show("Pesanan gagal disimpan: " + ex.Message, "OPTIK LENTERA", MessageBoxButton.OK, MessageBoxImage.Error); return false; }
        }

        private Border MakeEyePanel(string title)
        {
            var panel = MakePanel();
            panel.Margin = new Thickness(0,0,10,0);
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = title, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Brush("#A78342"), Margin = new Thickness(0,0,0,8) });
            var grid = new Grid();
            for (int i = 0; i < 5; i++) grid.ColumnDefinitions.Add(new ColumnDefinition());
            stack.Children.Add(grid);
            panel.Child = stack;
            panel.Tag = grid;
            return panel;
        }

        private void EnableEnterToNext(Control control)
        {
            if (control == null) return;
            control.KeyDown += (sender, e) =>
            {
                if (e.Key != System.Windows.Input.Key.Enter) return;
                var combo = control as ComboBox;
                if (combo != null && combo.IsDropDownOpen) return;

                e.Handled = true;
                Control next;
                if (enterNextControls.TryGetValue(control, out next) && next != null) next.Focus();
                else control.MoveFocus(new System.Windows.Input.TraversalRequest(
                    System.Windows.Input.FocusNavigationDirection.Next));
            };
        }

        private TextBox AddEyeField(Border panel, string label, int column)
        {
            var grid = panel.Tag as Grid;
            var stack = new StackPanel { Margin = new Thickness(0,0,6,0) };
            stack.Children.Add(new TextBlock { Text = label, FontSize = 10, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,4) });
            var box = new TextBox { Height = 31, Padding = new Thickness(5,5,5,5), FontSize = 11 };
            EnableEnterToNext(box);
            stack.Children.Add(box);
            Grid.SetColumn(stack, column);
            grid.Children.Add(stack);
            return box;
        }

        private TextBox AddField(Grid grid, string hint, int row, int column)
        {
            var wrap = new StackPanel { Margin = new Thickness(column == 0 ? 0 : 10, 0, 0, 10) };
            wrap.Children.Add(new TextBlock { Text = hint, FontSize = 11, Foreground = Brush("#777168"), Margin = new Thickness(0,0,0,5) });
            var box = new TextBox { Height = 34, Padding = new Thickness(9,6,9,6), FontSize = 12 };
            EnableEnterToNext(box);
            wrap.Children.Add(box);
            Grid.SetRow(wrap, row);
            Grid.SetColumn(wrap, column);
            grid.Children.Add(wrap);
            return box;
        }

        private Button MakeActionButton(string caption)
        {
            var button = new Button
            {
                Content = caption,
                Padding = new Thickness(19,10,19,10),
                Background = Brush("#20211F"),
                Foreground = Brush("#E6C982"),
                BorderThickness = new Thickness(0),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Cursor = System.Windows.Input.Cursors.Hand,
                FocusVisualStyle = null,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            var template = new ControlTemplate(typeof(Button));
            var border = new FrameworkElementFactory(typeof(Border));
            border.Name = "buttonBorder";
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(9));
            border.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));
            border.SetValue(Border.SnapsToDevicePixelsProperty, true);
            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            presenter.SetValue(ContentPresenter.RecognizesAccessKeyProperty, true);
            border.AppendChild(presenter);
            template.VisualTree = border;
            var hover = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, Brush("#3A3428"), "buttonBorder"));
            hover.Setters.Add(new Setter(Button.ForegroundProperty, Brushes.White));
            template.Triggers.Add(hover);
            var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(Border.BackgroundProperty, Brush("#A78342"), "buttonBorder"));
            pressed.Setters.Add(new Setter(Button.ForegroundProperty, Brushes.White));
            template.Triggers.Add(pressed);
            button.Template = template;
            return button;
        }

        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            var name = (nameBox.Text ?? "").Trim();
            var phone = (phoneBox.Text ?? "").Trim();
            var address = (addressBox.Text ?? "").Trim();
            if (name.Length == 0 || phone.Length == 0) { customerStatus.Text = "Nama dan nomor WhatsApp wajib diisi."; return; }
            if (customers.Any(c => string.Equals(c.Phone, phone, StringComparison.OrdinalIgnoreCase))) { customerStatus.Text = "Nomor WhatsApp sudah terdaftar."; return; }
            customers.Add(new Customer { Name = name, Phone = phone, Address = address });
            SaveCustomers();
            nameBox.Clear(); phoneBox.Clear(); addressBox.Clear();
            ApplyCustomerSearch();
            customerStatus.Text = "Pelanggan berhasil disimpan secara lokal.";
        }

        private void AddExamination_Click(object sender, RoutedEventArgs e)
        {
            var name = (examCustomerBox.Text ?? "").Trim();
            if (name.Length == 0) { examStatus.Text = "Nama pelanggan wajib diisi."; return; }
            var customer = customers.FirstOrDefault(c => String.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
            var record = new Examination {
                ApiRequestId = Guid.NewGuid().ToString("N"), ApiSynced = false,
                CustomerName = name, Date = (examDateBox.Text ?? "").Trim(),
                Phone = customer == null ? "" : customer.Phone, Address = customer == null ? "" : customer.Address,
                ODSPH = Read(odSphBox), ODCYL = Read(odCylBox), ODAXIS = Read(odAxisBox), ODADD = Read(odAddBox), ODPD = Read(odPdBox),
                OSSPH = Read(osSphBox), OSCYL = Read(osCylBox), OSAXIS = Read(osAxisBox), OSADD = Read(osAddBox), OSPD = Read(osPdBox),
                Notes = Read(examNotesBox)
            };
            examinations.Add(record);
            SaveExaminations();
            TrySendExamination(record);
            SaveExaminations();
            examCustomerBox.Clear(); odSphBox.Clear(); odCylBox.Clear(); odAxisBox.Clear(); odAddBox.Clear(); odPdBox.Clear();
            osSphBox.Clear(); osCylBox.Clear(); osAxisBox.Clear(); osAddBox.Clear(); osPdBox.Clear(); examNotesBox.Clear();
            ApplyExaminationSearch();
            examStatus.Text = record.ApiSynced
                ? "Pemeriksaan tersimpan di database bersama. ID: " + record.ExamId
                : "Pemeriksaan tersimpan lokal, belum terkirim ke server. Akan dicoba lagi saat data dimuat.";
        }

        private string Read(TextBox box) { return (box.Text ?? "").Trim(); }
        private void SearchCustomers_Changed(object sender, TextChangedEventArgs e) { ApplyCustomerSearch(); }
        private void SearchExaminations_Changed(object sender, TextChangedEventArgs e) { ApplyExaminationSearch(); }

        private void ApplyCustomerSearch()
        {
            if (customerGrid == null) return;
            var query = searchBox == null ? "" : (searchBox.Text ?? "").Trim();
            customerGrid.ItemsSource = customers.Where(c => query.Length == 0 || c.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 || c.Phone.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 || c.Address.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (customerCount != null) customerCount.Text = "DAFTAR PELANGGAN  •  " + customers.Count + " data";
        }

        private void ApplyExaminationSearch()
        {
            if (examGrid == null) return;
            var query = examSearchBox == null ? "" : (examSearchBox.Text ?? "").Trim();
            examGrid.ItemsSource = examinations.Where(x => query.Length == 0 || x.CustomerName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 || x.Date.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (examCount != null) examCount.Text = "RIWAYAT PEMERIKSAAN  •  " + examinations.Count + " data";
        }

        private static string ApiResultText(Dictionary<string, object> result, string key)
        {
            object value;
            return result != null && result.TryGetValue(key, out value) && value != null ? Convert.ToString(value) : "";
        }

        private static DateTime ParseLocalDate(string value)
        {
            DateTime parsed;
            var formats = new[] { "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy" };
            if (DateTime.TryParseExact(value ?? "", formats, new System.Globalization.CultureInfo("id-ID"), System.Globalization.DateTimeStyles.None, out parsed)) return parsed;
            if (DateTime.TryParse(value, out parsed)) return parsed;
            throw new InvalidOperationException("Format tanggal tidak valid. Gunakan dd-MM-yyyy.");
        }

        private static string NormalizePhone(string value)
        {
            var digits = new String((value ?? "").Where(Char.IsDigit).ToArray());
            if (digits.StartsWith("62", StringComparison.Ordinal)) return "0" + digits.Substring(2);
            if (digits.StartsWith("8", StringComparison.Ordinal)) return "0" + digits;
            return digits;
        }

        private bool TrySendOrder(Order order)
        {
            if (order == null || order.ApiSynced || String.IsNullOrWhiteSpace(order.ApiRequestId)) return order != null && order.ApiSynced;
            try
            {
                var exam = examinations.Where(x => String.Equals(x.CustomerName, order.CustomerName, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(x => ParseDateForSort(x.Date)).FirstOrDefault();
                var customer = customers.FirstOrDefault(c => NormalizePhone(c.Phone) == NormalizePhone(order.CustomerPhone));
                var data = new Dictionary<string, object>
                {
                    { "orderDate", ParseLocalDate(order.Date).ToString("yyyy-MM-dd") },
                    { "name", order.CustomerName ?? "" }, { "phone", order.CustomerPhone ?? "" },
                    { "address", customer == null ? order.Address ?? "" : customer.Address ?? "" }, { "doctor", order.Doctor ?? "" },
                    { "odSph", !String.IsNullOrWhiteSpace(order.ODSPH) ? order.ODSPH : (exam == null ? "" : exam.ODSPH) }, { "odCyl", !String.IsNullOrWhiteSpace(order.ODCYL) ? order.ODCYL : (exam == null ? "" : exam.ODCYL) }, { "odAxis", !String.IsNullOrWhiteSpace(order.ODAXIS) ? order.ODAXIS : (exam == null ? "" : exam.ODAXIS) }, { "odAdd", !String.IsNullOrWhiteSpace(order.ODADD) ? order.ODADD : (exam == null ? "" : exam.ODADD) }, { "odPd", !String.IsNullOrWhiteSpace(order.ODPD) ? order.ODPD : (exam == null ? "" : exam.ODPD) },
                    { "osSph", !String.IsNullOrWhiteSpace(order.OSSPH) ? order.OSSPH : (exam == null ? "" : exam.OSSPH) }, { "osCyl", !String.IsNullOrWhiteSpace(order.OSCYL) ? order.OSCYL : (exam == null ? "" : exam.OSCYL) }, { "osAxis", !String.IsNullOrWhiteSpace(order.OSAXIS) ? order.OSAXIS : (exam == null ? "" : exam.OSAXIS) }, { "osAdd", !String.IsNullOrWhiteSpace(order.OSADD) ? order.OSADD : (exam == null ? "" : exam.OSADD) }, { "osPd", !String.IsNullOrWhiteSpace(order.OSPD) ? order.OSPD : (exam == null ? "" : exam.OSPD) },
                    { "lensType", order.LensType ?? "" }, { "rxNote", !String.IsNullOrWhiteSpace(order.PrescriptionNotes) ? order.PrescriptionNotes : (exam == null ? "" : exam.Notes ?? "") },
                    { "frameDescription", order.FrameDescription }, { "framePrice", Convert.ToInt64(order.FramePrice) },
                    { "lensDescription", order.LensDescription }, { "lensPrice", Convert.ToInt64(order.LensPrice) },
                    { "otherDescription", order.OtherItem ?? "" }, { "otherPrice", Convert.ToInt64(order.OtherPrice) },
                    { "initialPayment", 0 }, { "initialPaymentMethod", "" }, { "note", order.Notes ?? "" }
                };
                var result = SharedApi.Send("createOrder", data, order.ApiRequestId);
                order.InvoiceNumber = ApiResultText(result, "invoice");
                order.InvoicePdf = ApiResultText(result, "invoicePdf");
                order.InvoiceVerificationUrl = ApiResultText(result, "invoiceVerificationUrl");
                if (String.IsNullOrWhiteSpace(order.InvoiceVerificationUrl)) order.InvoiceVerificationUrl = ApiResultText(result, "verificationUrl");
                if (String.IsNullOrWhiteSpace(order.InvoiceNumber)) throw new InvalidOperationException("Server tidak mengembalikan nomor invoice.");
                order.ApiSynced = true;
                SharedApi.Invalidate("DATA_PESANAN");
                return true;
            }
            catch { return false; }
        }

        private bool TrySendPayment(Payment payment)
        {
            if (payment == null || payment.ApiSynced || String.IsNullOrWhiteSpace(payment.ApiRequestId) || String.IsNullOrWhiteSpace(payment.InvoiceNumber)) return payment != null && payment.ApiSynced;
            try
            {
                var result = SharedApi.Send("createPayment", new Dictionary<string, object>
                {
                    { "invoice", payment.InvoiceNumber }, { "paymentDate", ParseLocalDate(payment.Date).ToString("yyyy-MM-dd") },
                    { "amount", Convert.ToInt64(payment.Amount) }, { "method", payment.Method ?? "Tunai" },
                    { "category", String.IsNullOrWhiteSpace(payment.Category) ? "DP tambahan" : payment.Category }, { "note", payment.Notes ?? "" }
                }, payment.ApiRequestId);
                var receipt = ApiResultText(result, "receipt");
                if (String.IsNullOrWhiteSpace(receipt)) throw new InvalidOperationException("Server tidak mengembalikan nomor kuitansi.");
                payment.ReceiptNumber = receipt;
                payment.ReceiptPdf = ApiResultText(result, "receiptPdf");
                payment.ReceiptVerificationUrl = ApiResultText(result, "receiptVerificationUrl");
                // Payment processing writes the receipt token to DATA_PEMBAYARAN.
                // Clear the table cache BEFORE reading it, otherwise this lookup can
                // see the pre-payment snapshot and leave the receipt QR disconnected.
                SharedApi.Invalidate("DATA_PEMBAYARAN");
                if (String.IsNullOrWhiteSpace(payment.ReceiptVerificationUrl))
                {
                    var paymentRow = SharedApi.ReadTable("DATA_PEMBAYARAN").FirstOrDefault(row =>
                        String.Equals(SharedApi.Text(row, "Nomor Kuitansi", "No. Kuitansi", "Nomor Kwitansi", "No Kuitansi"), receipt, StringComparison.OrdinalIgnoreCase));
                    if (paymentRow != null) payment.ReceiptVerificationUrl = BuildVerificationUrl(SharedApi.Text(paymentRow, "Token Verifikasi"));
                }
                payment.ApiSynced = true;
                return true;
            }
            catch { return false; }
        }

        private bool TrySendExamination(Examination exam)
        {
            if (exam == null || exam.ApiSynced || String.IsNullOrWhiteSpace(exam.ApiRequestId)) return exam != null && exam.ApiSynced;
            try
            {
                var result = SharedApi.Send("saveExamination", new Dictionary<string, object>
                {
                    { "examDate", ParseLocalDate(exam.Date).ToString("yyyy-MM-dd") }, { "name", exam.CustomerName ?? "" },
                    { "phone", exam.Phone ?? "" }, { "address", exam.Address ?? "" },
                    { "odSph", exam.ODSPH ?? "" }, { "odCyl", exam.ODCYL ?? "" }, { "odAxis", exam.ODAXIS ?? "" }, { "odAdd", exam.ODADD ?? "" }, { "odPd", exam.ODPD ?? "" },
                    { "osSph", exam.OSSPH ?? "" }, { "osCyl", exam.OSCYL ?? "" }, { "osAxis", exam.OSAXIS ?? "" }, { "osAdd", exam.OSADD ?? "" }, { "osPd", exam.OSPD ?? "" },
                    { "lensType", exam.LensType ?? "" }, { "note", exam.Notes ?? "" }
                }, exam.ApiRequestId);
                exam.ExamId = ApiResultText(result, "examId"); exam.QrPayload = ApiResultText(result, "qrPayload");
                exam.ApiSynced = !String.IsNullOrWhiteSpace(exam.ExamId);
                SharedApi.Invalidate("DATA_PEMERIKSAAN");
                return exam.ApiSynced;
            }
            catch { return false; }
        }

        private static DateTime ParseDateForSort(string value)
        {
            DateTime date;
            return DateTime.TryParse(value, new System.Globalization.CultureInfo("id-ID"), System.Globalization.DateTimeStyles.None, out date) ? date : DateTime.MinValue;
        }

        private void LoadCustomers()
        {
            customers.Clear();
            int orderRows = 0;
            int examRows = 0;
            var errors = new List<string>();
            try
            {
                if (File.Exists(customerFile))
                {
                    var loaded = new JavaScriptSerializer().Deserialize<List<Customer>>(File.ReadAllText(customerFile));
                    if (loaded != null) foreach (var item in loaded) customers.Add(item);
                }
            }
            catch (Exception ex)
            {
                errors.Add("cache lokal: " + ex.Message);
            }

            try
            {
                var rows = SharedApi.ReadTable("DATA_PESANAN");
                orderRows = rows.Count;
                foreach (var row in rows)
                {
                    var name = SharedApi.Text(row, "Nama pelanggan", "Nama Pelanggan", "Nama", "Nama Konsumen", "Nama Customer", "Customer Name", "Nama Lengkap");
                    var phone = SharedApi.Text(row, "Nomor HP / WhatsApp", "Nomor HP/WA", "No. HP", "No HP", "Nomor HP", "No. WhatsApp", "Nomor WhatsApp", "No WA", "WhatsApp", "Telepon", "Nomor Telepon", "No. Telepon", "Phone");
                    var address = SharedApi.Text(row, "Alamat pelanggan", "Alamat", "Alamat Customer", "Alamat Konsumen", "Address");
                    if (name.Length == 0) continue;
                    var existing = customers.FirstOrDefault(c =>
                        (!String.IsNullOrWhiteSpace(phone) && NormalizePhone(c.Phone) == NormalizePhone(phone)) ||
                        String.Equals((c.Name ?? "").Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (existing == null)
                        customers.Add(new Customer { Name = name, Phone = phone, Address = address });
                    else
                    {
                        if (String.IsNullOrWhiteSpace(existing.Phone)) existing.Phone = phone;
                        if (String.IsNullOrWhiteSpace(existing.Address)) existing.Address = address;
                        if (String.IsNullOrWhiteSpace(existing.Name)) existing.Name = name;
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add("pesanan: " + ex.Message);
            }

            try
            {
                var rows = SharedApi.ReadTable("DATA_PEMERIKSAAN");
                examRows = rows.Count;
                foreach (var row in rows)
                {
                    var name = SharedApi.Text(row, "Nama Pelanggan", "Nama pelanggan", "Nama", "Nama Konsumen", "Nama Lengkap", "Customer Name");
                    var phone = SharedApi.Text(row, "Nomor HP/WA", "Nomor HP / WhatsApp", "No. HP", "No HP", "Nomor HP", "No WA", "WhatsApp", "Nomor Telepon", "Phone");
                    var address = SharedApi.Text(row, "Alamat", "Alamat pelanggan", "Address");
                    if (name.Length == 0) continue;
                    var existing = customers.FirstOrDefault(c =>
                        (!String.IsNullOrWhiteSpace(phone) && NormalizePhone(c.Phone) == NormalizePhone(phone)) ||
                        String.Equals((c.Name ?? "").Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (existing == null)
                        customers.Add(new Customer { Name = name, Phone = phone, Address = address });
                    else
                    {
                        if (String.IsNullOrWhiteSpace(existing.Phone)) existing.Phone = phone;
                        if (String.IsNullOrWhiteSpace(existing.Address)) existing.Address = address;
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add("pemeriksaan: " + ex.Message);
            }

            customerLoadMessage = "Database bersama • " + orderRows + " pesanan, " + examRows + " pemeriksaan • " + customers.Count + " pelanggan terbaca.";
            if (errors.Count > 0) customerLoadMessage += " Gagal membaca: " + String.Join(" | ", errors.ToArray());
            if (customerStatus != null) customerStatus.Text = customerLoadMessage;
        }

        private void SaveCustomers()
        {
            try { var folder = Path.GetDirectoryName(customerFile); if (!Directory.Exists(folder)) Directory.CreateDirectory(folder); File.WriteAllText(customerFile, new JavaScriptSerializer().Serialize(customers.ToList())); }
            catch (Exception ex) { customerStatus.Text = "Gagal menyimpan: " + ex.Message; }
        }

        private void LoadExaminations()
        {
            examinations.Clear();
            try { if (File.Exists(examinationFile)) { var loaded = new JavaScriptSerializer().Deserialize<List<Examination>>(File.ReadAllText(examinationFile)); if (loaded != null) foreach (var item in loaded) examinations.Add(item); } }
            catch { MessageBox.Show("Riwayat pemeriksaan lokal belum dapat dibaca. File tidak dihapus.", "OPTIK LENTERA", MessageBoxButton.OK, MessageBoxImage.Warning); }
            try
            {
                foreach (var row in SharedApi.ReadTable("DATA_PEMERIKSAAN"))
                {
                    var id = SharedApi.Text(row, "ID Pemeriksaan");
                    var item = new Examination {
                        ExamId = id, ApiSynced = true,
                        CustomerName = SharedApi.Text(row, "Nama Pelanggan", "Nama pelanggan"),
                        Date = SharedApi.Text(row, "Tanggal Pemeriksaan", "Tanggal"),
                        Phone = SharedApi.Text(row, "Nomor HP/WA", "Nomor HP / WhatsApp"),
                        Address = SharedApi.Text(row, "Alamat"),
                        ODSPH = SharedApi.Text(row, "OD SPH"), ODCYL = SharedApi.Text(row, "OD CYL"), ODAXIS = SharedApi.Text(row, "OD AXIS"), ODADD = SharedApi.Text(row, "OD ADD"), ODPD = SharedApi.Text(row, "OD PD"),
                        OSSPH = SharedApi.Text(row, "OS SPH"), OSCYL = SharedApi.Text(row, "OS CYL"), OSAXIS = SharedApi.Text(row, "OS AXIS"), OSADD = SharedApi.Text(row, "OS ADD"), OSPD = SharedApi.Text(row, "OS PD"),
                        LensType = SharedApi.Text(row, "Jenis Lensa", "Jenis lensa"), Notes = SharedApi.Text(row, "Catatan Pemeriksaan", "Catatan pemeriksaan"),
                        QrPayload = SharedApi.Text(row, "QR Payload")
                    };
                    if (item.CustomerName.Length > 0 && !examinations.Any(x => id.Length > 0 && x.ExamId == id)) examinations.Add(item);
                }
                foreach (var pending in examinations.Where(x => !x.ApiSynced && !String.IsNullOrWhiteSpace(x.ApiRequestId)).ToList()) TrySendExamination(pending);
                SaveExaminations();
            }
            catch { }
        }

        private void SaveExaminations()
        {
            try { var folder = Path.GetDirectoryName(examinationFile); if (!Directory.Exists(folder)) Directory.CreateDirectory(folder); File.WriteAllText(examinationFile, new JavaScriptSerializer().Serialize(examinations.ToList())); }
            catch (Exception ex) { examStatus.Text = "Gagal menyimpan: " + ex.Message; }
        }

        private Border MakePanel()
        {
            return new Border { Background = Brushes.White, BorderBrush = Brush("#ECE6DA"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14), Padding = new Thickness(22) };
        }

        private SolidColorBrush Brush(string hex) { return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)); }

        public class Customer { public string Name { get; set; } public string Phone { get; set; } public string Address { get; set; } public string OrderLookupLabel { get { return (Name ?? "") + (String.IsNullOrWhiteSpace(Phone) ? "" : " • " + Phone); } } }

        public class Order
        {
            public string OrderId { get; set; }
            public string InvoiceNumber { get; set; }
            public string InvoicePdf { get; set; }
            public string InvoiceVerificationUrl { get; set; }
            public string ApiRequestId { get; set; }
            public bool ApiSynced { get; set; }
            public string PaymentLabel { get { return Date + " • " + CustomerName + " • Rp " + Total.ToString("N0"); } }
            public string Date { get; set; }
            public string CustomerName { get; set; }
            public string CustomerPhone { get; set; }
            public string FrameBrand { get; set; }
            public string FrameModel { get; set; }
            public string FrameColor { get; set; }
            public decimal FramePrice { get; set; }
            public string LensType { get; set; }
            public string LensSize { get; set; }
            public string LensCoating { get; set; }
            public decimal LensPrice { get; set; }
            public string OtherItem { get; set; }
            public decimal OtherPrice { get; set; }
            public decimal StoredTotal { get; set; }
            public decimal InitialPayment { get; set; }
            public decimal TotalPaid { get; set; }
            public decimal Remaining { get; set; }
            public string Status { get; set; }
            public string Doctor { get; set; }
            public string Address { get; set; }
            public string ODSPH { get; set; } public string ODCYL { get; set; } public string ODAXIS { get; set; } public string ODADD { get; set; } public string ODPD { get; set; }
            public string OSSPH { get; set; } public string OSCYL { get; set; } public string OSAXIS { get; set; } public string OSADD { get; set; } public string OSPD { get; set; }
            public string PrescriptionNotes { get; set; }
            public string Notes { get; set; }
            public decimal Total { get { return StoredTotal > 0 ? StoredTotal : FramePrice + LensPrice + OtherPrice; } }
            public string TotalDisplay { get { return "Rp " + Total.ToString("N0"); } }
            public string ODSummary { get { return String.Join(" / ", new[] { ODSPH, ODCYL, ODAXIS }.Where(v => !String.IsNullOrWhiteSpace(v))); } }
            public string OSSummary { get { return String.Join(" / ", new[] { OSSPH, OSCYL, OSAXIS }.Where(v => !String.IsNullOrWhiteSpace(v))); } }
            public string FrameDescription { get { return string.Join(" ", new[] { FrameBrand, FrameModel, FrameColor }.Where(v => !string.IsNullOrWhiteSpace(v))); } }
            public string OrderKey { get { return !String.IsNullOrWhiteSpace(InvoiceNumber) ? InvoiceNumber : (!String.IsNullOrWhiteSpace(OrderId) ? OrderId : Date + "|" + CustomerPhone + "|" + CustomerName + "|" + FrameBrand + "|" + FrameModel + "|" + Total.ToString(System.Globalization.CultureInfo.InvariantCulture)); } }
            public string LensDescription { get { return string.Join(" ", new[] { LensType, LensSize, LensCoating }.Where(v => !string.IsNullOrWhiteSpace(v))); } }
        }

        public class Payment
        {
            public string ReceiptNumber { get; set; }
            public string InvoiceNumber { get; set; }
            public string ApiRequestId { get; set; }
            public bool ApiSynced { get; set; }
            public string Category { get; set; }
            public string ReceiptPdf { get; set; }
            public string ReceiptVerificationUrl { get; set; }
            public string OrderKey { get; set; }
            public string OrderDate { get; set; }
            public string CustomerName { get; set; }
            public string CustomerPhone { get; set; }
            public string Date { get; set; }
            public decimal Amount { get; set; }
            public string Method { get; set; }
            public string Notes { get; set; }
            public decimal OrderTotal { get; set; }
            public string AmountDisplay { get { return "Rp " + Amount.ToString("N0"); } }
        }

        public class Examination
        {
            public string ExamId { get; set; }
            public string ApiRequestId { get; set; }
            public bool ApiSynced { get; set; }
            public string QrPayload { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
            public string LensType { get; set; }
            public string CustomerName { get; set; } public string Date { get; set; }
            public string ODSPH { get; set; } public string ODCYL { get; set; } public string ODAXIS { get; set; } public string ODADD { get; set; } public string ODPD { get; set; }
            public string OSSPH { get; set; } public string OSCYL { get; set; } public string OSAXIS { get; set; } public string OSADD { get; set; } public string OSPD { get; set; }
            public string Notes { get; set; }
            public string ODSummary { get { return ODSPH + " / " + ODCYL + " / " + ODAXIS; } }
            public string OSSummary { get { return OSSPH + " / " + OSCYL + " / " + OSAXIS; } }
        }
    }
}