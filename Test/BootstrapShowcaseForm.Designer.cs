using System.Drawing;
using System.Windows.Forms;
using Bootstrap;
using Bootstrap.Controls;

namespace Bootstrap.Controls
{
    partial class BootstrapShowcaseForm
    {
        private System.ComponentModel.IContainer? components = null;

        private BootstrapMenu bootstrapMenu1 = null!;
        private BootstrapTabControl bootstrapTabControl1 = null!;
        private TabPage tabVisual = null!;
        private TabPage tabInput = null!;
        private TabPage tabData = null!;
        private TabPage tabExtra = null!;

        private BootstrapLabel lblVisualTitle = null!;
        private BootstrapAlert bootstrapAlert1 = null!;
        private BootstrapCard cardButtons = null!;
        private BootstrapButton btnPrimary = null!;
        private BootstrapButton btnSuccess = null!;
        private BootstrapButton btnDanger = null!;
        private BootstrapButton btnPill = null!;
        private BootstrapBadge badgePrimary = null!;
        private BootstrapBadge badgeSuccess = null!;
        private BootstrapBadge badgeWarning = null!;
        private BootstrapBadge badgeDanger = null!;
        private BootstrapLinkLabel bootstrapLinkLabel1 = null!;

        private BootstrapCard cardProgress = null!;
        private BootstrapProgressBar bootstrapProgressBar1 = null!;
        private BootstrapButton btnMinus = null!;
        private BootstrapButton btnPlus = null!;
        private BootstrapLabel lblHint = null!;

        private BootstrapCard cardForm = null!;
        private BootstrapLabel lblName = null!;
        private BootstrapTextBox bootstrapTextBox1 = null!;
        private BootstrapLabel lblPass = null!;
        private BootstrapIconTextBox bootstrapIconTextBox1 = null!;
        private BootstrapLabel lblSearch = null!;
        private BootstrapIconTextBox bootstrapIconTextBox2 = null!;
        private BootstrapLabel lblDate = null!;
        private BootstrapDatePicker bootstrapDatePicker1 = null!;
        private BootstrapLabel lblQty = null!;
        private BootstrapNumericUpDown bootstrapNumericUpDown1 = null!;

        private BootstrapLabel lblDept = null!;
        private BootstrapSelect bootstrapSelect1 = null!;
        private BootstrapLabel lblSkills = null!;
        private BootstrapMultiSelect bootstrapMultiSelect1 = null!;
        private BootstrapCheckBox bootstrapCheckBox1 = null!;
        private BootstrapCheckBox bootstrapSwitch1 = null!;
        private BootstrapLabel lblStatus = null!;
        private BootstrapRadio bootstrapRadio1 = null!;
        private BootstrapRadio bootstrapRadio2 = null!;
        private BootstrapButton btnSimpan = null!;

        private BootstrapTreeView bootstrapTreeView1 = null!;
        private BootstrapListView bootstrapListView1 = null!;
        private BootstrapTable bootstrapTable1 = null!;

        private BootstrapCard cardNav = null!;
        private BootstrapBreadcrumb bootstrapBreadcrumb1 = null!;
        private BootstrapStepper bootstrapStepper1 = null!;
        private BootstrapButton btnPrevStep = null!;
        private BootstrapButton btnNextStep = null!;

        private BootstrapCard cardMedia = null!;
        private BootstrapAvatar bootstrapAvatar1 = null!;
        private BootstrapAvatar bootstrapAvatar2 = null!;
        private BootstrapAvatar bootstrapAvatar3 = null!;
        private BootstrapLabel lblSliderVal = null!;
        private BootstrapSlider bootstrapSlider1 = null!;
        private BootstrapButton btnToastInfo = null!;
        private BootstrapButton btnToastSuccess = null!;

        private BootstrapAccordion bootstrapAccordion1 = null!;

        private BootstrapToolTip bootstrapToolTip1 = null!;
        private BootstrapContextMenu bootstrapContextMenu1 = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            bootstrapMenu1 = new BootstrapMenu();
            bootstrapTabControl1 = new BootstrapTabControl();
            tabVisual = new TabPage();
            lblVisualTitle = new BootstrapLabel();
            bootstrapAlert1 = new BootstrapAlert();
            cardButtons = new BootstrapCard();
            btnPrimary = new BootstrapButton();
            btnSuccess = new BootstrapButton();
            btnDanger = new BootstrapButton();
            btnPill = new BootstrapButton();
            badgePrimary = new BootstrapBadge();
            badgeSuccess = new BootstrapBadge();
            badgeWarning = new BootstrapBadge();
            badgeDanger = new BootstrapBadge();
            bootstrapLinkLabel1 = new BootstrapLinkLabel();
            cardProgress = new BootstrapCard();
            bootstrapProgressBar1 = new BootstrapProgressBar();
            btnMinus = new BootstrapButton();
            btnPlus = new BootstrapButton();
            lblHint = new BootstrapLabel();
            tabInput = new TabPage();
            cardForm = new BootstrapCard();
            lblName = new BootstrapLabel();
            bootstrapTextBox1 = new BootstrapTextBox();
            lblPass = new BootstrapLabel();
            bootstrapIconTextBox1 = new BootstrapIconTextBox();
            lblSearch = new BootstrapLabel();
            bootstrapIconTextBox2 = new BootstrapIconTextBox();
            lblDate = new BootstrapLabel();
            bootstrapDatePicker1 = new BootstrapDatePicker();
            lblQty = new BootstrapLabel();
            bootstrapNumericUpDown1 = new BootstrapNumericUpDown();
            lblDept = new BootstrapLabel();
            bootstrapSelect1 = new BootstrapSelect();
            lblSkills = new BootstrapLabel();
            bootstrapMultiSelect1 = new BootstrapMultiSelect();
            bootstrapCheckBox1 = new BootstrapCheckBox();
            bootstrapSwitch1 = new BootstrapCheckBox();
            lblStatus = new BootstrapLabel();
            bootstrapRadio1 = new BootstrapRadio();
            bootstrapRadio2 = new BootstrapRadio();
            btnSimpan = new BootstrapButton();
            tabData = new TabPage();
            bootstrapTreeView1 = new BootstrapTreeView();
            bootstrapListView1 = new BootstrapListView();
            bootstrapTable1 = new BootstrapTable();
            tabExtra = new TabPage();
            cardNav = new BootstrapCard();
            bootstrapBreadcrumb1 = new BootstrapBreadcrumb();
            bootstrapStepper1 = new BootstrapStepper();
            btnPrevStep = new BootstrapButton();
            btnNextStep = new BootstrapButton();
            cardMedia = new BootstrapCard();
            bootstrapAvatar1 = new BootstrapAvatar();
            bootstrapAvatar2 = new BootstrapAvatar();
            bootstrapAvatar3 = new BootstrapAvatar();
            lblSliderVal = new BootstrapLabel();
            bootstrapSlider1 = new BootstrapSlider();
            btnToastInfo = new BootstrapButton();
            btnToastSuccess = new BootstrapButton();
            bootstrapAccordion1 = new BootstrapAccordion();
            bootstrapToolTip1 = new BootstrapToolTip();
            bootstrapContextMenu1 = new BootstrapContextMenu();
            bootstrapPagination1 = new BootstrapPagination();
            bootstrapTabControl1.SuspendLayout();
            tabVisual.SuspendLayout();
            cardButtons.SuspendLayout();
            cardProgress.SuspendLayout();
            tabInput.SuspendLayout();
            cardForm.SuspendLayout();
            tabData.SuspendLayout();
            tabExtra.SuspendLayout();
            cardNav.SuspendLayout();
            cardMedia.SuspendLayout();
            SuspendLayout();
            // 
            // bootstrapMenu1
            // 
            bootstrapMenu1.BrandText = "BootstrapUI";
            bootstrapMenu1.Dock = DockStyle.Top;
            bootstrapMenu1.Font = new Font("Segoe UI", 9.75F);
            bootstrapMenu1.Location = new Point(1, 44);
            bootstrapMenu1.Name = "bootstrapMenu1";
            bootstrapMenu1.Padding = new Padding(16, 6, 16, 6);
            bootstrapMenu1.Size = new Size(1058, 46);
            bootstrapMenu1.TabIndex = 0;
            bootstrapMenu1.Theme = BootstrapMenuTheme.Light;
            // 
            // bootstrapTabControl1
            // 
            bootstrapTabControl1.Controls.Add(tabVisual);
            bootstrapTabControl1.Controls.Add(tabInput);
            bootstrapTabControl1.Controls.Add(tabData);
            bootstrapTabControl1.Controls.Add(tabExtra);
            bootstrapTabControl1.Dock = DockStyle.Fill;
            bootstrapTabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            bootstrapTabControl1.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            bootstrapTabControl1.ItemSize = new Size(189, 38);
            bootstrapTabControl1.Location = new Point(1, 90);
            bootstrapTabControl1.Name = "bootstrapTabControl1";
            bootstrapTabControl1.Padding = new Point(16, 6);
            bootstrapTabControl1.SelectedIndex = 0;
            bootstrapTabControl1.Size = new Size(1058, 649);
            bootstrapTabControl1.SizeMode = TabSizeMode.Fixed;
            bootstrapTabControl1.TabIndex = 1;
            // 
            // tabVisual
            // 
            tabVisual.BackColor = Color.FromArgb(248, 249, 250);
            tabVisual.Controls.Add(bootstrapPagination1);
            tabVisual.Controls.Add(lblVisualTitle);
            tabVisual.Controls.Add(bootstrapAlert1);
            tabVisual.Controls.Add(cardButtons);
            tabVisual.Controls.Add(cardProgress);
            tabVisual.Location = new Point(4, 42);
            tabVisual.Name = "tabVisual";
            tabVisual.Padding = new Padding(16);
            tabVisual.Size = new Size(1050, 603);
            tabVisual.TabIndex = 0;
            tabVisual.Text = "1. Komponen Visual";
            // 
            // lblVisualTitle
            // 
            lblVisualTitle.ColorVariant = BootstrapVariant.Dark;
            lblVisualTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblVisualTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblVisualTitle.Location = new Point(18, 16);
            lblVisualTitle.Name = "lblVisualTitle";
            lblVisualTitle.Size = new Size(367, 29);
            lblVisualTitle.TabIndex = 0;
            lblVisualTitle.Text = "Komponen Visual & Notifikasi Bootstrap 5";
            // 
            // bootstrapAlert1
            // 
            bootstrapAlert1.Dismissible = true;
            bootstrapAlert1.Font = new Font("Segoe UI", 9.5F);
            bootstrapAlert1.Heading = "Selamat Datang!";
            bootstrapAlert1.Location = new Point(18, 52);
            bootstrapAlert1.Name = "bootstrapAlert1";
            bootstrapAlert1.Padding = new Padding(14, 10, 14, 10);
            bootstrapAlert1.Size = new Size(1010, 62);
            bootstrapAlert1.TabIndex = 1;
            bootstrapAlert1.Text = "Klik kanan pada area kartu di bawah untuk mencoba BootstrapContextMenu.";
            // 
            // cardButtons
            // 
            cardButtons.BackColor = Color.White;
            cardButtons.BorderColor = Color.FromArgb(222, 226, 230);
            cardButtons.BorderVariant = BootstrapVariant.Primary;
            cardButtons.CardBackColor = Color.White;
            cardButtons.Controls.Add(btnPrimary);
            cardButtons.Controls.Add(btnSuccess);
            cardButtons.Controls.Add(btnDanger);
            cardButtons.Controls.Add(btnPill);
            cardButtons.Controls.Add(badgePrimary);
            cardButtons.Controls.Add(badgeSuccess);
            cardButtons.Controls.Add(badgeWarning);
            cardButtons.Controls.Add(badgeDanger);
            cardButtons.Controls.Add(bootstrapLinkLabel1);
            cardButtons.Font = new Font("Segoe UI", 9.5F);
            cardButtons.FooterBackColor = Color.FromArgb(248, 249, 250);
            cardButtons.FooterForeColor = Color.FromArgb(108, 117, 125);
            cardButtons.ForeColor = Color.FromArgb(33, 37, 41);
            cardButtons.HeaderBackColor = Color.FromArgb(248, 249, 250);
            cardButtons.HeaderForeColor = Color.FromArgb(33, 37, 41);
            cardButtons.HeaderText = "Buttons, Badges & Links";
            cardButtons.Location = new Point(18, 130);
            cardButtons.Name = "cardButtons";
            cardButtons.Padding = new Padding(16);
            cardButtons.Size = new Size(495, 290);
            cardButtons.SubTitleText = "Klik kanan kartu ini untuk ContextMenu";
            cardButtons.TabIndex = 2;
            // 
            // btnPrimary
            // 
            btnPrimary.Font = new Font("Segoe UI", 10F);
            btnPrimary.Location = new Point(18, 84);
            btnPrimary.Name = "btnPrimary";
            btnPrimary.Size = new Size(100, 36);
            btnPrimary.TabIndex = 0;
            btnPrimary.Text = "Primary";
            btnPrimary.Click += btnPrimary_Click;
            // 
            // btnSuccess
            // 
            btnSuccess.Font = new Font("Segoe UI", 10F);
            btnSuccess.Location = new Point(126, 84);
            btnSuccess.Name = "btnSuccess";
            btnSuccess.Size = new Size(100, 36);
            btnSuccess.TabIndex = 1;
            btnSuccess.Text = "Success";
            btnSuccess.Variant = BootstrapVariant.Success;
            btnSuccess.Click += btnSuccess_Click;
            // 
            // btnDanger
            // 
            btnDanger.Font = new Font("Segoe UI", 10F);
            btnDanger.IsOutline = true;
            btnDanger.Location = new Point(234, 84);
            btnDanger.Name = "btnDanger";
            btnDanger.Size = new Size(130, 36);
            btnDanger.TabIndex = 2;
            btnDanger.Text = "Outline Danger";
            btnDanger.Variant = BootstrapVariant.Danger;
            btnDanger.Click += btnDanger_Click;
            // 
            // btnPill
            // 
            btnPill.Font = new Font("Segoe UI", 10F);
            btnPill.IsPill = true;
            btnPill.Location = new Point(372, 84);
            btnPill.Name = "btnPill";
            btnPill.Size = new Size(95, 36);
            btnPill.TabIndex = 3;
            btnPill.Text = "Pill Dark";
            btnPill.Variant = BootstrapVariant.Dark;
            // 
            // badgePrimary
            // 
            badgePrimary.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            badgePrimary.Location = new Point(18, 140);
            badgePrimary.Name = "badgePrimary";
            badgePrimary.Padding = new Padding(8, 3, 8, 3);
            badgePrimary.Size = new Size(62, 19);
            badgePrimary.TabIndex = 4;
            badgePrimary.Text = "Primary";
            // 
            // badgeSuccess
            // 
            badgeSuccess.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            badgeSuccess.IsPill = true;
            badgeSuccess.Location = new Point(98, 140);
            badgeSuccess.Name = "badgeSuccess";
            badgeSuccess.Padding = new Padding(8, 3, 8, 3);
            badgeSuccess.Size = new Size(79, 19);
            badgeSuccess.TabIndex = 5;
            badgeSuccess.Text = "Pill Success";
            badgeSuccess.Variant = BootstrapVariant.Success;
            // 
            // badgeWarning
            // 
            badgeWarning.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            badgeWarning.IsSoft = true;
            badgeWarning.Location = new Point(198, 140);
            badgeWarning.Name = "badgeWarning";
            badgeWarning.Padding = new Padding(8, 3, 8, 3);
            badgeWarning.Size = new Size(90, 19);
            badgeWarning.TabIndex = 6;
            badgeWarning.Text = "Soft Warning";
            badgeWarning.Variant = BootstrapVariant.Warning;
            // 
            // badgeDanger
            // 
            badgeDanger.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            badgeDanger.IsOutline = true;
            badgeDanger.Location = new Point(306, 140);
            badgeDanger.Name = "badgeDanger";
            badgeDanger.Padding = new Padding(8, 3, 8, 3);
            badgeDanger.Size = new Size(99, 19);
            badgeDanger.TabIndex = 7;
            badgeDanger.Text = "Outline Danger";
            badgeDanger.Variant = BootstrapVariant.Danger;
            // 
            // bootstrapLinkLabel1
            // 
            bootstrapLinkLabel1.Font = new Font("Segoe UI", 10F);
            bootstrapLinkLabel1.Location = new Point(18, 188);
            bootstrapLinkLabel1.Name = "bootstrapLinkLabel1";
            bootstrapLinkLabel1.Size = new Size(287, 23);
            bootstrapLinkLabel1.TabIndex = 8;
            bootstrapLinkLabel1.Text = "Buka Dialog Pertanyaan (BootstrapLinkLabel)";
            bootstrapLinkLabel1.Click += bootstrapLinkLabel1_Click;
            // 
            // cardProgress
            // 
            cardProgress.BackColor = Color.White;
            cardProgress.BorderColor = Color.FromArgb(222, 226, 230);
            cardProgress.BorderVariant = BootstrapVariant.Dark;
            cardProgress.CardBackColor = Color.White;
            cardProgress.Controls.Add(bootstrapProgressBar1);
            cardProgress.Controls.Add(btnMinus);
            cardProgress.Controls.Add(btnPlus);
            cardProgress.Controls.Add(lblHint);
            cardProgress.Font = new Font("Segoe UI", 9.5F);
            cardProgress.FooterBackColor = Color.FromArgb(248, 249, 250);
            cardProgress.FooterForeColor = Color.FromArgb(108, 117, 125);
            cardProgress.ForeColor = Color.FromArgb(33, 37, 41);
            cardProgress.HeaderBackColor = Color.FromArgb(248, 249, 250);
            cardProgress.HeaderForeColor = Color.FromArgb(33, 37, 41);
            cardProgress.HeaderText = "Progress Bar & Animasi";
            cardProgress.Location = new Point(533, 130);
            cardProgress.Name = "cardProgress";
            cardProgress.Padding = new Padding(16);
            cardProgress.Size = new Size(495, 290);
            cardProgress.SubTitleText = "Kontrol progres dinamis";
            cardProgress.TabIndex = 3;
            // 
            // bootstrapProgressBar1
            // 
            bootstrapProgressBar1.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            bootstrapProgressBar1.IsAnimated = true;
            bootstrapProgressBar1.IsStriped = true;
            bootstrapProgressBar1.Location = new Point(18, 92);
            bootstrapProgressBar1.Name = "bootstrapProgressBar1";
            bootstrapProgressBar1.Size = new Size(455, 26);
            bootstrapProgressBar1.TabIndex = 0;
            bootstrapProgressBar1.Value = 65;
            bootstrapProgressBar1.Variant = BootstrapVariant.Success;
            // 
            // btnMinus
            // 
            btnMinus.Font = new Font("Segoe UI", 10F);
            btnMinus.IsOutline = true;
            btnMinus.Location = new Point(18, 138);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(95, 36);
            btnMinus.TabIndex = 1;
            btnMinus.Text = "- 10%";
            btnMinus.Variant = BootstrapVariant.Secondary;
            btnMinus.Click += btnMinus_Click;
            // 
            // btnPlus
            // 
            btnPlus.Font = new Font("Segoe UI", 10F);
            btnPlus.Location = new Point(121, 138);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(95, 36);
            btnPlus.TabIndex = 2;
            btnPlus.Text = "+ 10%";
            btnPlus.Click += btnPlus_Click;
            // 
            // lblHint
            // 
            lblHint.ColorVariant = BootstrapVariant.Secondary;
            lblHint.Font = new Font("Segoe UI", 8.75F);
            lblHint.ForeColor = Color.FromArgb(33, 37, 41);
            lblHint.Location = new Point(18, 195);
            lblHint.Name = "lblHint";
            lblHint.ShowAccentBar = true;
            lblHint.Size = new Size(376, 19);
            lblHint.TabIndex = 3;
            lblHint.Text = "Arahkan kursor ke tombol Primary untuk melihat BootstrapToolTip.";
            // 
            // tabInput
            // 
            tabInput.BackColor = Color.FromArgb(248, 249, 250);
            tabInput.Controls.Add(cardForm);
            tabInput.Location = new Point(4, 42);
            tabInput.Name = "tabInput";
            tabInput.Padding = new Padding(16);
            tabInput.Size = new Size(1052, 606);
            tabInput.TabIndex = 1;
            tabInput.Text = "2. Form & Input";
            // 
            // cardForm
            // 
            cardForm.BackColor = Color.White;
            cardForm.BorderColor = Color.FromArgb(222, 226, 230);
            cardForm.CardBackColor = Color.White;
            cardForm.Controls.Add(lblName);
            cardForm.Controls.Add(bootstrapTextBox1);
            cardForm.Controls.Add(lblPass);
            cardForm.Controls.Add(bootstrapIconTextBox1);
            cardForm.Controls.Add(lblSearch);
            cardForm.Controls.Add(bootstrapIconTextBox2);
            cardForm.Controls.Add(lblDate);
            cardForm.Controls.Add(bootstrapDatePicker1);
            cardForm.Controls.Add(lblQty);
            cardForm.Controls.Add(bootstrapNumericUpDown1);
            cardForm.Controls.Add(lblDept);
            cardForm.Controls.Add(bootstrapSelect1);
            cardForm.Controls.Add(lblSkills);
            cardForm.Controls.Add(bootstrapMultiSelect1);
            cardForm.Controls.Add(bootstrapCheckBox1);
            cardForm.Controls.Add(bootstrapSwitch1);
            cardForm.Controls.Add(lblStatus);
            cardForm.Controls.Add(bootstrapRadio1);
            cardForm.Controls.Add(bootstrapRadio2);
            cardForm.Controls.Add(btnSimpan);
            cardForm.Font = new Font("Segoe UI", 9.5F);
            cardForm.FooterBackColor = Color.FromArgb(248, 249, 250);
            cardForm.FooterForeColor = Color.FromArgb(108, 117, 125);
            cardForm.ForeColor = Color.FromArgb(33, 37, 41);
            cardForm.HeaderBackColor = Color.FromArgb(248, 249, 250);
            cardForm.HeaderForeColor = Color.FromArgb(33, 37, 41);
            cardForm.HeaderText = "Formulir Input Bootstrap 5";
            cardForm.Location = new Point(18, 16);
            cardForm.Name = "cardForm";
            cardForm.Padding = new Padding(16);
            cardForm.Size = new Size(1010, 540);
            cardForm.SubTitleText = "Contoh TextBox, IconTextBox, DatePicker, Select, MultiSelect, CheckBox, Radio & Numeric";
            cardForm.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 9F);
            lblName.ForeColor = Color.FromArgb(33, 37, 41);
            lblName.Location = new Point(24, 80);
            lblName.Name = "lblName";
            lblName.Size = new Size(156, 19);
            lblName.TabIndex = 0;
            lblName.Text = "Nama Lengkap (Valid State)";
            // 
            // bootstrapTextBox1
            // 
            bootstrapTextBox1.Font = new Font("Segoe UI", 10F);
            bootstrapTextBox1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapTextBox1.Location = new Point(24, 102);
            bootstrapTextBox1.Name = "bootstrapTextBox1";
            bootstrapTextBox1.Padding = new Padding(10, 6, 10, 6);
            bootstrapTextBox1.PlaceholderText = "Masukkan nama...";
            bootstrapTextBox1.Size = new Size(450, 38);
            bootstrapTextBox1.TabIndex = 1;
            bootstrapTextBox1.Text = "Budi Santoso";
            bootstrapTextBox1.ValidationState = BootstrapValidationState.Valid;
            // 
            // lblPass
            // 
            lblPass.Font = new Font("Segoe UI", 9F);
            lblPass.ForeColor = Color.FromArgb(33, 37, 41);
            lblPass.Location = new Point(24, 154);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(160, 19);
            lblPass.TabIndex = 2;
            lblPass.Text = "Kata Sandi (Toggle Eye Icon)";
            // 
            // bootstrapIconTextBox1
            // 
            bootstrapIconTextBox1.BackColor = Color.White;
            bootstrapIconTextBox1.Font = new Font("Segoe UI", 9.75F);
            bootstrapIconTextBox1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapIconTextBox1.IconType = BootstrapInputIconType.PasswordEye;
            bootstrapIconTextBox1.IsPassword = true;
            bootstrapIconTextBox1.Location = new Point(24, 176);
            bootstrapIconTextBox1.Name = "bootstrapIconTextBox1";
            bootstrapIconTextBox1.Size = new Size(450, 38);
            bootstrapIconTextBox1.TabIndex = 3;
            bootstrapIconTextBox1.Text = "Rahasia123";
            // 
            // lblSearch
            // 
            lblSearch.Font = new Font("Segoe UI", 9F);
            lblSearch.ForeColor = Color.FromArgb(33, 37, 41);
            lblSearch.Location = new Point(24, 228);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(169, 19);
            lblSearch.TabIndex = 4;
            lblSearch.Text = "Pencarian Cepat (Icon Search)";
            // 
            // bootstrapIconTextBox2
            // 
            bootstrapIconTextBox2.BackColor = Color.White;
            bootstrapIconTextBox2.Font = new Font("Segoe UI", 9.75F);
            bootstrapIconTextBox2.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapIconTextBox2.Location = new Point(24, 250);
            bootstrapIconTextBox2.Name = "bootstrapIconTextBox2";
            bootstrapIconTextBox2.PlaceholderText = "Cari kata kunci...";
            bootstrapIconTextBox2.Size = new Size(450, 38);
            bootstrapIconTextBox2.TabIndex = 5;
            bootstrapIconTextBox2.ValidationState = BootstrapValidationState.Invalid;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("Segoe UI", 9F);
            lblDate.ForeColor = Color.FromArgb(33, 37, 41);
            lblDate.Location = new Point(24, 302);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(200, 19);
            lblDate.TabIndex = 6;
            lblDate.Text = "Tanggal Lahir (BootstrapDatePicker)";
            // 
            // bootstrapDatePicker1
            // 
            bootstrapDatePicker1.AllowNull = true;
            bootstrapDatePicker1.Font = new Font("Segoe UI", 10F);
            bootstrapDatePicker1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapDatePicker1.Location = new Point(24, 324);
            bootstrapDatePicker1.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            bootstrapDatePicker1.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            bootstrapDatePicker1.Name = "bootstrapDatePicker1";
            bootstrapDatePicker1.Padding = new Padding(10, 5, 10, 5);
            bootstrapDatePicker1.Size = new Size(450, 38);
            bootstrapDatePicker1.TabIndex = 7;
            bootstrapDatePicker1.Value = new DateTime(2026, 12, 4, 0, 0, 0, 0);
            // 
            // lblQty
            // 
            lblQty.Font = new Font("Segoe UI", 9F);
            lblQty.ForeColor = Color.FromArgb(33, 37, 41);
            lblQty.Location = new Point(24, 376);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(250, 19);
            lblQty.TabIndex = 8;
            lblQty.Text = "Jumlah Pesanan (BootstrapNumericUpDown)";
            // 
            // bootstrapNumericUpDown1
            // 
            bootstrapNumericUpDown1.BackColor = Color.White;
            bootstrapNumericUpDown1.Font = new Font("Segoe UI", 9.75F);
            bootstrapNumericUpDown1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapNumericUpDown1.Location = new Point(24, 398);
            bootstrapNumericUpDown1.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            bootstrapNumericUpDown1.Name = "bootstrapNumericUpDown1";
            bootstrapNumericUpDown1.Size = new Size(220, 38);
            bootstrapNumericUpDown1.TabIndex = 9;
            bootstrapNumericUpDown1.ThousandsSeparator = true;
            bootstrapNumericUpDown1.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // lblDept
            // 
            lblDept.Font = new Font("Segoe UI", 9F);
            lblDept.ForeColor = Color.FromArgb(33, 37, 41);
            lblDept.Location = new Point(515, 80);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(169, 19);
            lblDept.TabIndex = 10;
            lblDept.Text = "Departemen (BootstrapSelect)";
            // 
            // bootstrapSelect1
            // 
            bootstrapSelect1.AllowClear = true;
            bootstrapSelect1.BackColor = Color.White;
            bootstrapSelect1.Font = new Font("Segoe UI", 9.75F);
            bootstrapSelect1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapSelect1.Location = new Point(515, 102);
            bootstrapSelect1.Name = "bootstrapSelect1";
            bootstrapSelect1.PlaceholderText = "Pilih departemen...";
            bootstrapSelect1.Size = new Size(460, 38);
            bootstrapSelect1.TabIndex = 11;
            // 
            // lblSkills
            // 
            lblSkills.Font = new Font("Segoe UI", 9F);
            lblSkills.ForeColor = Color.FromArgb(33, 37, 41);
            lblSkills.Location = new Point(515, 154);
            lblSkills.Name = "lblSkills";
            lblSkills.Size = new Size(177, 19);
            lblSkills.TabIndex = 12;
            lblSkills.Text = "Keahlian (BootstrapMultiSelect)";
            // 
            // bootstrapMultiSelect1
            // 
            bootstrapMultiSelect1.BackColor = Color.White;
            bootstrapMultiSelect1.Font = new Font("Segoe UI", 9.75F);
            bootstrapMultiSelect1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapMultiSelect1.Location = new Point(515, 176);
            bootstrapMultiSelect1.Name = "bootstrapMultiSelect1";
            bootstrapMultiSelect1.PlaceholderText = "Pilih beberapa keahlian...";
            bootstrapMultiSelect1.Size = new Size(460, 38);
            bootstrapMultiSelect1.TabIndex = 13;
            // 
            // bootstrapCheckBox1
            // 
            bootstrapCheckBox1.BackColor = Color.White;
            bootstrapCheckBox1.Checked = true;
            bootstrapCheckBox1.Font = new Font("Segoe UI", 9.75F);
            bootstrapCheckBox1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapCheckBox1.Location = new Point(515, 238);
            bootstrapCheckBox1.Name = "bootstrapCheckBox1";
            bootstrapCheckBox1.Size = new Size(313, 26);
            bootstrapCheckBox1.TabIndex = 14;
            bootstrapCheckBox1.Text = "Saya menyetujui syarat & ketentuan (CheckBox)";
            // 
            // bootstrapSwitch1
            // 
            bootstrapSwitch1.BackColor = Color.White;
            bootstrapSwitch1.Checked = true;
            bootstrapSwitch1.Font = new Font("Segoe UI", 9.75F);
            bootstrapSwitch1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapSwitch1.IsSwitch = true;
            bootstrapSwitch1.Location = new Point(515, 274);
            bootstrapSwitch1.Name = "bootstrapSwitch1";
            bootstrapSwitch1.Size = new Size(304, 26);
            bootstrapSwitch1.TabIndex = 15;
            bootstrapSwitch1.Text = "Aktifkan notifikasi real-time (Toggle Switch)";
            bootstrapSwitch1.Variant = BootstrapVariant.Success;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(33, 37, 41);
            lblStatus.Location = new Point(515, 318);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(189, 19);
            lblStatus.TabIndex = 16;
            lblStatus.Text = "Status Karyawan (BootstrapRadio)";
            // 
            // bootstrapRadio1
            // 
            bootstrapRadio1.Checked = true;
            bootstrapRadio1.Font = new Font("Segoe UI", 9.75F);
            bootstrapRadio1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapRadio1.Location = new Point(515, 342);
            bootstrapRadio1.Name = "bootstrapRadio1";
            bootstrapRadio1.Size = new Size(134, 26);
            bootstrapRadio1.TabIndex = 17;
            bootstrapRadio1.Text = "Karyawan Tetap";
            // 
            // bootstrapRadio2
            // 
            bootstrapRadio2.Font = new Font("Segoe UI", 9.75F);
            bootstrapRadio2.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapRadio2.Location = new Point(695, 342);
            bootstrapRadio2.Name = "bootstrapRadio2";
            bootstrapRadio2.Size = new Size(147, 26);
            bootstrapRadio2.TabIndex = 18;
            bootstrapRadio2.Text = "Karyawan Kontrak";
            // 
            // btnSimpan
            // 
            btnSimpan.Font = new Font("Segoe UI", 10F);
            btnSimpan.Location = new Point(515, 398);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(165, 38);
            btnSimpan.TabIndex = 19;
            btnSimpan.Text = "Simpan Formulir";
            btnSimpan.Click += btnSimpan_Click;
            // 
            // tabData
            // 
            tabData.BackColor = Color.FromArgb(248, 249, 250);
            tabData.Controls.Add(bootstrapTreeView1);
            tabData.Controls.Add(bootstrapListView1);
            tabData.Controls.Add(bootstrapTable1);
            tabData.Location = new Point(4, 42);
            tabData.Name = "tabData";
            tabData.Padding = new Padding(16);
            tabData.Size = new Size(1052, 606);
            tabData.TabIndex = 2;
            tabData.Text = "3. Data & Hierarki";
            // 
            // bootstrapTreeView1
            // 
            bootstrapTreeView1.BackColor = Color.White;
            bootstrapTreeView1.Font = new Font("Segoe UI", 9.75F);
            bootstrapTreeView1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapTreeView1.Location = new Point(18, 16);
            bootstrapTreeView1.Name = "bootstrapTreeView1";
            bootstrapTreeView1.Padding = new Padding(8);
            bootstrapTreeView1.ShowCheckBoxes = true;
            bootstrapTreeView1.ShowLines = true;
            bootstrapTreeView1.Size = new Size(305, 260);
            bootstrapTreeView1.TabIndex = 0;
            // 
            // bootstrapListView1
            // 
            bootstrapListView1.Font = new Font("Segoe UI", 9.75F);
            bootstrapListView1.Location = new Point(18, 290);
            bootstrapListView1.Name = "bootstrapListView1";
            bootstrapListView1.Size = new Size(305, 275);
            bootstrapListView1.TabIndex = 1;
            // 
            // bootstrapTable1
            // 
            bootstrapTable1.BackColor = Color.Transparent;
            bootstrapTable1.Font = new Font("Segoe UI", 9.5F);
            bootstrapTable1.HeaderVariant = BootstrapTableHeaderVariant.Primary;
            bootstrapTable1.Location = new Point(338, 16);
            bootstrapTable1.Name = "bootstrapTable1";
            bootstrapTable1.Padding = new Padding(1);
            bootstrapTable1.Size = new Size(690, 549);
            bootstrapTable1.TabIndex = 2;
            // 
            // tabExtra
            // 
            tabExtra.BackColor = Color.FromArgb(248, 249, 250);
            tabExtra.Controls.Add(cardNav);
            tabExtra.Controls.Add(cardMedia);
            tabExtra.Controls.Add(bootstrapAccordion1);
            tabExtra.Location = new Point(4, 42);
            tabExtra.Name = "tabExtra";
            tabExtra.Padding = new Padding(16);
            tabExtra.Size = new Size(1052, 606);
            tabExtra.TabIndex = 3;
            tabExtra.Text = "4. Pelengkap & Navigasi";
            // 
            // cardNav
            // 
            cardNav.BackColor = Color.White;
            cardNav.BorderColor = Color.FromArgb(222, 226, 230);
            cardNav.CardBackColor = Color.White;
            cardNav.Controls.Add(bootstrapBreadcrumb1);
            cardNav.Controls.Add(bootstrapStepper1);
            cardNav.Controls.Add(btnPrevStep);
            cardNav.Controls.Add(btnNextStep);
            cardNav.Font = new Font("Segoe UI", 9.5F);
            cardNav.FooterBackColor = Color.FromArgb(248, 249, 250);
            cardNav.FooterForeColor = Color.FromArgb(108, 117, 125);
            cardNav.ForeColor = Color.FromArgb(33, 37, 41);
            cardNav.HeaderBackColor = Color.FromArgb(248, 249, 250);
            cardNav.HeaderForeColor = Color.FromArgb(33, 37, 41);
            cardNav.HeaderText = "Breadcrumb & Wizard Stepper";
            cardNav.Location = new Point(18, 16);
            cardNav.Name = "cardNav";
            cardNav.Padding = new Padding(16);
            cardNav.Size = new Size(600, 265);
            cardNav.SubTitleText = "Navigasi jalur halaman & indikator langkah transaksi";
            cardNav.TabIndex = 0;
            // 
            // bootstrapBreadcrumb1
            // 
            bootstrapBreadcrumb1.BackColor = Color.FromArgb(233, 236, 239);
            bootstrapBreadcrumb1.Font = new Font("Segoe UI", 9.5F);
            bootstrapBreadcrumb1.Location = new Point(18, 76);
            bootstrapBreadcrumb1.Name = "bootstrapBreadcrumb1";
            bootstrapBreadcrumb1.Size = new Size(560, 32);
            bootstrapBreadcrumb1.TabIndex = 0;
            bootstrapBreadcrumb1.ItemClicked += bootstrapBreadcrumb1_ItemClicked;
            // 
            // bootstrapStepper1
            // 
            bootstrapStepper1.Font = new Font("Segoe UI", 9F);
            bootstrapStepper1.Location = new Point(18, 122);
            bootstrapStepper1.Name = "bootstrapStepper1";
            bootstrapStepper1.Size = new Size(560, 74);
            bootstrapStepper1.Steps.Add("Langkah 1");
            bootstrapStepper1.Steps.Add("Langkah 2");
            bootstrapStepper1.Steps.Add("Langkah 3");
            bootstrapStepper1.TabIndex = 1;
            // 
            // btnPrevStep
            // 
            btnPrevStep.Font = new Font("Segoe UI", 10F);
            btnPrevStep.IsOutline = true;
            btnPrevStep.Location = new Point(18, 210);
            btnPrevStep.Name = "btnPrevStep";
            btnPrevStep.Size = new Size(110, 34);
            btnPrevStep.TabIndex = 2;
            btnPrevStep.Text = "Sebelumnya";
            btnPrevStep.Variant = BootstrapVariant.Secondary;
            btnPrevStep.Click += btnPrevStep_Click;
            // 
            // btnNextStep
            // 
            btnNextStep.Font = new Font("Segoe UI", 10F);
            btnNextStep.Location = new Point(136, 210);
            btnNextStep.Name = "btnNextStep";
            btnNextStep.Size = new Size(110, 34);
            btnNextStep.TabIndex = 3;
            btnNextStep.Text = "Selanjutnya";
            btnNextStep.Click += btnNextStep_Click;
            // 
            // cardMedia
            // 
            cardMedia.BackColor = Color.White;
            cardMedia.BorderColor = Color.FromArgb(222, 226, 230);
            cardMedia.CardBackColor = Color.White;
            cardMedia.Controls.Add(bootstrapAvatar1);
            cardMedia.Controls.Add(bootstrapAvatar2);
            cardMedia.Controls.Add(bootstrapAvatar3);
            cardMedia.Controls.Add(lblSliderVal);
            cardMedia.Controls.Add(bootstrapSlider1);
            cardMedia.Controls.Add(btnToastInfo);
            cardMedia.Controls.Add(btnToastSuccess);
            cardMedia.Font = new Font("Segoe UI", 9.5F);
            cardMedia.FooterBackColor = Color.FromArgb(248, 249, 250);
            cardMedia.FooterForeColor = Color.FromArgb(108, 117, 125);
            cardMedia.ForeColor = Color.FromArgb(33, 37, 41);
            cardMedia.HeaderBackColor = Color.FromArgb(248, 249, 250);
            cardMedia.HeaderForeColor = Color.FromArgb(33, 37, 41);
            cardMedia.HeaderText = "Avatar, Slider & Toast Notification";
            cardMedia.Location = new Point(18, 295);
            cardMedia.Name = "cardMedia";
            cardMedia.Padding = new Padding(16);
            cardMedia.Size = new Size(600, 270);
            cardMedia.SubTitleText = "Profil pengguna, penggeser nilai & pop-up melayang";
            cardMedia.TabIndex = 1;
            // 
            // bootstrapAvatar1
            // 
            bootstrapAvatar1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            bootstrapAvatar1.Location = new Point(22, 82);
            bootstrapAvatar1.Name = "bootstrapAvatar1";
            bootstrapAvatar1.Size = new Size(48, 48);
            bootstrapAvatar1.Status = BootstrapAvatarStatus.Online;
            bootstrapAvatar1.TabIndex = 0;
            // 
            // bootstrapAvatar2
            // 
            bootstrapAvatar2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            bootstrapAvatar2.Initials = "AD";
            bootstrapAvatar2.Location = new Point(82, 82);
            bootstrapAvatar2.Name = "bootstrapAvatar2";
            bootstrapAvatar2.Size = new Size(48, 48);
            bootstrapAvatar2.Status = BootstrapAvatarStatus.Busy;
            bootstrapAvatar2.TabIndex = 1;
            bootstrapAvatar2.Variant = BootstrapVariant.Danger;
            // 
            // bootstrapAvatar3
            // 
            bootstrapAvatar3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            bootstrapAvatar3.Initials = "UI";
            bootstrapAvatar3.IsCircle = false;
            bootstrapAvatar3.Location = new Point(142, 82);
            bootstrapAvatar3.Name = "bootstrapAvatar3";
            bootstrapAvatar3.Size = new Size(48, 48);
            bootstrapAvatar3.Status = BootstrapAvatarStatus.Away;
            bootstrapAvatar3.TabIndex = 2;
            bootstrapAvatar3.Variant = BootstrapVariant.Success;
            // 
            // lblSliderVal
            // 
            lblSliderVal.Font = new Font("Segoe UI", 9.75F);
            lblSliderVal.ForeColor = Color.FromArgb(33, 37, 41);
            lblSliderVal.Location = new Point(220, 82);
            lblSliderVal.Name = "lblSliderVal";
            lblSliderVal.Size = new Size(107, 21);
            lblSliderVal.TabIndex = 3;
            lblSliderVal.Text = "Nilai Slider: 40%";
            // 
            // bootstrapSlider1
            // 
            bootstrapSlider1.Font = new Font("Segoe UI", 9F);
            bootstrapSlider1.Location = new Point(220, 108);
            bootstrapSlider1.Name = "bootstrapSlider1";
            bootstrapSlider1.Size = new Size(350, 28);
            bootstrapSlider1.TabIndex = 4;
            bootstrapSlider1.Value = 40;
            bootstrapSlider1.ValueChanged += bootstrapSlider1_ValueChanged;
            // 
            // btnToastInfo
            // 
            btnToastInfo.Font = new Font("Segoe UI", 10F);
            btnToastInfo.Location = new Point(22, 165);
            btnToastInfo.Name = "btnToastInfo";
            btnToastInfo.Size = new Size(165, 36);
            btnToastInfo.TabIndex = 5;
            btnToastInfo.Text = "Munculkan Toast Info";
            btnToastInfo.Variant = BootstrapVariant.Info;
            btnToastInfo.Click += btnToastInfo_Click;
            // 
            // btnToastSuccess
            // 
            btnToastSuccess.Font = new Font("Segoe UI", 10F);
            btnToastSuccess.Location = new Point(198, 165);
            btnToastSuccess.Name = "btnToastSuccess";
            btnToastSuccess.Size = new Size(180, 36);
            btnToastSuccess.TabIndex = 6;
            btnToastSuccess.Text = "Munculkan Toast Sukses";
            btnToastSuccess.Variant = BootstrapVariant.Success;
            btnToastSuccess.Click += btnToastSuccess_Click;
            // 
            // bootstrapAccordion1
            // 
            bootstrapAccordion1.AnimationSpeed = 0.2F;
            bootstrapAccordion1.BackColor = Color.Transparent;
            bootstrapAccordion1.Font = new Font("Segoe UI", 9.75F);
            bootstrapAccordion1.ForeColor = Color.FromArgb(33, 37, 41);
            bootstrapAccordion1.Location = new Point(634, 16);
            bootstrapAccordion1.Name = "bootstrapAccordion1";
            bootstrapAccordion1.Size = new Size(394, 549);
            bootstrapAccordion1.TabIndex = 2;
            // 
            // bootstrapPagination1
            // 
            bootstrapPagination1.BackColor = Color.White;
            bootstrapPagination1.Font = new Font("Segoe UI", 9.5F);
            bootstrapPagination1.ForeColor = Color.FromArgb(13, 110, 253);
            bootstrapPagination1.Location = new Point(340, 447);
            bootstrapPagination1.Name = "bootstrapPagination1";
            bootstrapPagination1.ActiveColor = Color.FromArgb(13, 110, 253);
            bootstrapPagination1.Size = new Size(329, 37);
            bootstrapPagination1.TabIndex = 4;
            bootstrapPagination1.Text = "bootstrapPagination1";
            // 
            // BootstrapShowcaseForm
            // 
            ClientSize = new Size(1060, 740);
            Controls.Add(bootstrapTabControl1);
            Controls.Add(bootstrapMenu1);
            HeaderVariant = BootstrapFormHeaderVariant.Primary;
            Name = "BootstrapShowcaseForm";
            Text = "Bootstrap WinForms (.NET 10) - Showcase Semua Kontrol";
            bootstrapTabControl1.ResumeLayout(false);
            tabVisual.ResumeLayout(false);
            tabVisual.PerformLayout();
            cardButtons.ResumeLayout(false);
            cardButtons.PerformLayout();
            cardProgress.ResumeLayout(false);
            cardProgress.PerformLayout();
            tabInput.ResumeLayout(false);
            cardForm.ResumeLayout(false);
            cardForm.PerformLayout();
            tabData.ResumeLayout(false);
            tabExtra.ResumeLayout(false);
            cardNav.ResumeLayout(false);
            cardMedia.ResumeLayout(false);
            cardMedia.PerformLayout();
            ResumeLayout(false);
        }

        private BootstrapPagination bootstrapPagination1;
    }
}
