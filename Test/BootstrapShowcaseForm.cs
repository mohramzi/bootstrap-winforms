using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bootstrap;
using Bootstrap.Controls;

namespace Bootstrap.Controls
{
    public partial class BootstrapShowcaseForm : BootstrapForm
    {
        public BootstrapShowcaseForm()
        {
            InitializeComponent();
            SetupRuntimeItems();
        }

        private void SetupRuntimeItems()
        {
            bootstrapToolTip1.SetBootstrapTooltip(btnPrimary, "Tombol utama Bootstrap 5");
            bootstrapToolTip1.SetBootstrapTooltip(bootstrapAvatar1, "Budi Santoso (Online)");

            // Menu Navbar
            var mFile = new BootstrapMenuItem { Text = "File" };
            var mInfo = new BootstrapMenuItem { Text = "Dialog Info" };
            mInfo.Click += (s, e) => BootstrapDialog.Show("Contoh BootstrapDialog Information!", "Informasi", BootstrapDialogType.Information, BootstrapDialogButtons.OK, this);
            var mExit = new BootstrapMenuItem { Text = "Keluar" };
            mExit.Click += (s, e) => Close();

            mFile.DropDownItems.Add(mInfo);
            mFile.DropDownItems.Add(new BootstrapMenuItem { IsSeparator = true });
            mFile.DropDownItems.Add(mExit);

            bootstrapMenu1.Items.Add(mFile);
            bootstrapMenu1.Items.Add(new BootstrapMenuItem { Text = "Bantuan", BadgeText = "v1.0", BadgeVariant = BootstrapVariant.Success });

            // ContextMenu (Klik Kanan pada Card)
            var ctxRefresh = new BootstrapContextMenuItem { Text = "Muat Ulang Data", ShortcutText = "F5" };
            ctxRefresh.Click += (s, e) => BootstrapToast.Show("Refresh", "Data berhasil dimuat ulang.", BootstrapVariant.Success, BootstrapToastPosition.BottomRight, 3000, this);
            bootstrapContextMenu1.Items.Add(ctxRefresh);
            bootstrapContextMenu1.Items.Add(new BootstrapContextMenuItem { IsSeparator = true });
            bootstrapContextMenu1.Items.Add(new BootstrapContextMenuItem { Text = "Tutup" });

            cardButtons.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                    bootstrapContextMenu1.Show(cardButtons, e.Location);
            };

            // Select & MultiSelect
            bootstrapSelect1.Items.Add("Teknologi Informasi");
            bootstrapSelect1.Items.Add("Keuangan & Akuntansi");
            bootstrapSelect1.Items.Add("Sumber Daya Manusia");
            bootstrapSelect1.SelectedIndex = 0;

            bootstrapMultiSelect1.Items.Add("C# / .NET 10");
            bootstrapMultiSelect1.Items.Add("WinForms UI");
            bootstrapMultiSelect1.Items.Add("SQL Server");
            bootstrapMultiSelect1.Items.Add("REST API");
            bootstrapMultiSelect1.SetItemChecked(0, true);
            bootstrapMultiSelect1.SetItemChecked(1, true);

            // TreeView
            var root = new BootstrapTreeNode("Kantor Pusat") { IsExpanded = true, BadgeText = "2" };
            var divIT = new BootstrapTreeNode("Divisi IT") { IsExpanded = true, IsChecked = true };
            divIT.Nodes.Add(new BootstrapTreeNode("Tim Backend") { IsChecked = true });
            divIT.Nodes.Add(new BootstrapTreeNode("Tim Desktop UI"));
            root.Nodes.Add(divIT);
            bootstrapTreeView1.Nodes.Add(root);

            // ListView
            bootstrapListView1.Items.Add(new BootstrapListItem { Title = "Server Produksi", Subtitle = "192.168.1.10 - Online", BadgeText = "Aktif", BadgeVariant = BootstrapVariant.Success });
            bootstrapListView1.Items.Add(new BootstrapListItem { Title = "Database Backup", Subtitle = "Sinkronisasi terakhir 5m lalu", BadgeText = "OK", BadgeVariant = BootstrapVariant.Primary });
            bootstrapListView1.Items.Add(new BootstrapListItem { Title = "Antrean Email", Subtitle = "14 pesan menunggu", BadgeText = "14", BadgeVariant = BootstrapVariant.Warning });

            // Table Dummy Data
            var dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Nama Karyawan", typeof(string));
            dt.Columns.Add("Jabatan", typeof(string));
            dt.Columns.Add("Status", typeof(string));
            for (int i = 1; i <= 30; i++)
            {
                dt.Rows.Add(1000 + i, $"Karyawan Dummy #{i:D2}", i % 2 == 0 ? "Software Engineer" : "UI/UX Designer", i % 4 == 0 ? "Cuti" : "Aktif");
            }
            bootstrapTable1.SetData(dt);

            // Breadcrumb & Stepper
            bootstrapBreadcrumb1.Items.Add("Beranda");
            bootstrapBreadcrumb1.Items.Add("Master Data");
            bootstrapBreadcrumb1.Items.Add("Karyawan");

            bootstrapStepper1.Steps.Add("Data Diri");
            bootstrapStepper1.Steps.Add("Verifikasi");
            bootstrapStepper1.Steps.Add("Selesai");
            bootstrapStepper1.CurrentStep = 1;

            // Accordion
            bootstrapAccordion1.Items.Add(new BootstrapAccordionItem
            {
                Title = "Informasi Umum",
                ContentText = "BootstrapAccordion membantu mengelompokkan bagian form atau pengaturan agar hemat ruang layar.",
                IsExpanded = true
            });
            bootstrapAccordion1.Items.Add(new BootstrapAccordionItem
            {
                Title = "Pengaturan Keamanan",
                ContentText = "Aktifkan autentikasi dua faktor dan enkripsi sesi untuk menjaga keamanan data aplikasi."
            });
            bootstrapAccordion1.Items.Add(new BootstrapAccordionItem
            {
                Title = "Tentang Library",
                ContentText = "Dibangun khusus untuk C# WinForms (.NET 10) dengan gaya visual Bootstrap 5."
            });
        }

        private void btnPrimary_Click(object? sender, EventArgs e)
        {
            BootstrapDialog.Show("Tombol Primary diklik!", "Informasi", BootstrapDialogType.Information, BootstrapDialogButtons.OK, this);
        }

        private void btnSuccess_Click(object? sender, EventArgs e)
        {
            BootstrapDialog.Show("Operasi berhasil dijalankan.", "Sukses", BootstrapDialogType.Success, BootstrapDialogButtons.OK, this);
        }

        private void btnDanger_Click(object? sender, EventArgs e)
        {
            BootstrapDialog.Show("Peringatan aksi berbahaya!", "Peringatan", BootstrapDialogType.Warning, BootstrapDialogButtons.OKCancel, this);
        }

        private void bootstrapLinkLabel1_Click(object? sender, EventArgs e)
        {
            BootstrapDialog.Show("Apakah tampilan seluruh komponen ini sudah sesuai?", "Konfirmasi", BootstrapDialogType.Question, BootstrapDialogButtons.YesNo, this);
        }

        private void btnMinus_Click(object? sender, EventArgs e)
        {
            bootstrapProgressBar1.Value = Math.Max(0, bootstrapProgressBar1.Value - 10);
        }

        private void btnPlus_Click(object? sender, EventArgs e)
        {
            bootstrapProgressBar1.Value = Math.Min(100, bootstrapProgressBar1.Value + 10);
        }

        private void btnSimpan_Click(object? sender, EventArgs e)
        {
            BootstrapDialog.Show(
                $"Data tersimpan!\nNama: {bootstrapTextBox1.Text}\nDepartemen: {bootstrapSelect1.SelectedItem}",
                "Simpan Berhasil",
                BootstrapDialogType.Success,
                BootstrapDialogButtons.OK,
                this);
        }

        private void bootstrapBreadcrumb1_ItemClicked(object? sender, BreadcrumbItemClickedEventArgs e)
        {
            BootstrapToast.Show("Navigasi", $"Breadcrumb ke-{e.Index + 1} diklik.", BootstrapVariant.Primary, BootstrapToastPosition.BottomRight, 2500, this);
        }

        private void btnPrevStep_Click(object? sender, EventArgs e)
        {
            if (bootstrapStepper1.CurrentStep > 0)
                bootstrapStepper1.CurrentStep--;
        }

        private void btnNextStep_Click(object? sender, EventArgs e)
        {
            if (bootstrapStepper1.CurrentStep < bootstrapStepper1.Steps.Count - 1)
                bootstrapStepper1.CurrentStep++;
        }

        private void bootstrapSlider1_ValueChanged(object? sender, EventArgs e)
        {
            lblSliderVal.Text = $"Nilai Slider: {bootstrapSlider1.Value}%";
        }

        private void btnToastInfo_Click(object? sender, EventArgs e)
        {
            BootstrapToast.Show("Notifikasi Info", "Ini adalah contoh BootstrapToast melayang.", BootstrapVariant.Info, BootstrapToastPosition.BottomRight, 3000, this);
        }

        private void btnToastSuccess_Click(object? sender, EventArgs e)
        {
            BootstrapToast.Show("Berhasil", "Perubahan konfigurasi telah disimpan.", BootstrapVariant.Success, BootstrapToastPosition.BottomRight, 3000, this);
        }
    }
}
