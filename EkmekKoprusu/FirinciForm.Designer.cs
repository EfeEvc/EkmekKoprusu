namespace EkmekKoprusu
{
    partial class FirinciForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSolMenu = new Panel();
            btnCikis = new Button();
            btnMenuAyar = new Button();
            btnMenuIstatistik = new Button();
            btnMenuRezerve = new Button();
            btnMenuIlan = new Button();
            pnlUser = new Panel();
            lblUserRole = new Label();
            lblUserName = new Label();
            pnlAvatar = new Panel();
            lblAvatar = new Label();
            lblSDG = new Label();
            lblBrand = new Label();
            pnlIlan = new Panel();
            pnlIlanSerit = new Panel();
            btnYayinla = new Button();
            txtFiyat = new TextBox();
            lblFiyat = new Label();
            nudAdet = new NumericUpDown();
            lblAdet = new Label();
            rbBayat = new RadioButton();
            rbAskida = new RadioButton();
            lblIlanTuru = new Label();
            cmbEkmekTuru = new ComboBox();
            lblTur = new Label();
            lblIlanBaslik = new Label();
            pnlKod = new Panel();
            pnlKodSerit = new Panel();
            btnTeslim = new Button();
            txtKod = new TextBox();
            lblKodAcik = new Label();
            lblKodBaslik = new Label();
            pnlAktif = new Panel();
            pnlAktifSerit = new Panel();
            lvIlanlar = new ListView();
            colTur = new ColumnHeader();
            colIlanTuru = new ColumnHeader();
            colAdet = new ColumnHeader();
            colKalan = new ColumnHeader();
            colDurum = new ColumnHeader();
            lblAktifBaslik = new Label();
            pnlSolMenu.SuspendLayout();
            pnlUser.SuspendLayout();
            pnlAvatar.SuspendLayout();
            pnlIlan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            pnlKod.SuspendLayout();
            pnlAktif.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSolMenu
            // 
            pnlSolMenu.BackColor = Color.FromArgb(15, 23, 42);
            pnlSolMenu.Controls.Add(btnCikis);
            pnlSolMenu.Controls.Add(btnMenuAyar);
            pnlSolMenu.Controls.Add(btnMenuIstatistik);
            pnlSolMenu.Controls.Add(btnMenuRezerve);
            pnlSolMenu.Controls.Add(btnMenuIlan);
            pnlSolMenu.Controls.Add(pnlUser);
            pnlSolMenu.Controls.Add(lblSDG);
            pnlSolMenu.Controls.Add(lblBrand);
            pnlSolMenu.Dock = DockStyle.Left;
            pnlSolMenu.Location = new Point(0, 0);
            pnlSolMenu.Name = "pnlSolMenu";
            pnlSolMenu.Size = new Size(220, 611);
            pnlSolMenu.TabIndex = 0;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(185, 28, 28);
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(15, 554);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(190, 38);
            btnCikis.TabIndex = 7;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            // 
            // btnMenuAyar
            // 
            btnMenuAyar.BackColor = Color.FromArgb(30, 41, 59);
            btnMenuAyar.Cursor = Cursors.Hand;
            btnMenuAyar.FlatAppearance.BorderSize = 0;
            btnMenuAyar.FlatStyle = FlatStyle.Flat;
            btnMenuAyar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMenuAyar.ForeColor = Color.White;
            btnMenuAyar.Location = new Point(15, 268);
            btnMenuAyar.Name = "btnMenuAyar";
            btnMenuAyar.Padding = new Padding(10, 0, 0, 0);
            btnMenuAyar.Size = new Size(190, 38);
            btnMenuAyar.TabIndex = 6;
            btnMenuAyar.Text = "Ayarlar";
            btnMenuAyar.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuAyar.UseVisualStyleBackColor = false;
            // 
            // btnMenuIstatistik
            // 
            btnMenuIstatistik.BackColor = Color.FromArgb(30, 41, 59);
            btnMenuIstatistik.Cursor = Cursors.Hand;
            btnMenuIstatistik.FlatAppearance.BorderSize = 0;
            btnMenuIstatistik.FlatStyle = FlatStyle.Flat;
            btnMenuIstatistik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMenuIstatistik.ForeColor = Color.White;
            btnMenuIstatistik.Location = new Point(15, 222);
            btnMenuIstatistik.Name = "btnMenuIstatistik";
            btnMenuIstatistik.Padding = new Padding(10, 0, 0, 0);
            btnMenuIstatistik.Size = new Size(190, 38);
            btnMenuIstatistik.TabIndex = 5;
            btnMenuIstatistik.Text = "İstatistikler";
            btnMenuIstatistik.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuIstatistik.UseVisualStyleBackColor = false;
            // 
            // btnMenuRezerve
            // 
            btnMenuRezerve.BackColor = Color.FromArgb(30, 41, 59);
            btnMenuRezerve.Cursor = Cursors.Hand;
            btnMenuRezerve.FlatAppearance.BorderSize = 0;
            btnMenuRezerve.FlatStyle = FlatStyle.Flat;
            btnMenuRezerve.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMenuRezerve.ForeColor = Color.White;
            btnMenuRezerve.Location = new Point(15, 176);
            btnMenuRezerve.Name = "btnMenuRezerve";
            btnMenuRezerve.Padding = new Padding(10, 0, 0, 0);
            btnMenuRezerve.Size = new Size(190, 38);
            btnMenuRezerve.TabIndex = 4;
            btnMenuRezerve.Text = "Rezervasyonlar";
            btnMenuRezerve.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuRezerve.UseVisualStyleBackColor = false;
            // 
            // btnMenuIlan
            // 
            btnMenuIlan.BackColor = Color.FromArgb(217, 119, 6);
            btnMenuIlan.Cursor = Cursors.Hand;
            btnMenuIlan.FlatAppearance.BorderSize = 0;
            btnMenuIlan.FlatStyle = FlatStyle.Flat;
            btnMenuIlan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMenuIlan.ForeColor = Color.White;
            btnMenuIlan.Location = new Point(15, 130);
            btnMenuIlan.Name = "btnMenuIlan";
            btnMenuIlan.Padding = new Padding(10, 0, 0, 0);
            btnMenuIlan.Size = new Size(190, 38);
            btnMenuIlan.TabIndex = 3;
            btnMenuIlan.Text = "İlan Yönetimi";
            btnMenuIlan.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuIlan.UseVisualStyleBackColor = false;
            // 
            // pnlUser
            // 
            pnlUser.BackColor = Color.FromArgb(30, 41, 59);
            pnlUser.Controls.Add(lblUserRole);
            pnlUser.Controls.Add(lblUserName);
            pnlUser.Controls.Add(pnlAvatar);
            pnlUser.Location = new Point(15, 70);
            pnlUser.Name = "pnlUser";
            pnlUser.Size = new Size(190, 44);
            pnlUser.TabIndex = 2;
            // 
            // lblUserRole
            // 
            lblUserRole.AutoSize = true;
            lblUserRole.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblUserRole.ForeColor = Color.FromArgb(52, 211, 153);
            lblUserRole.Location = new Point(42, 24);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(60, 13);
            lblUserRole.TabIndex = 2;
            lblUserRole.Text = "Fırıncı Rolü";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUserName.ForeColor = Color.White;
            lblUserName.Location = new Point(42, 6);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(113, 15);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "Evciler Halk Ekmek";
            lblUserName.Click += lblUserName_Click;
            // 
            // pnlAvatar
            // 
            pnlAvatar.BackColor = Color.FromArgb(217, 119, 6);
            pnlAvatar.Controls.Add(lblAvatar);
            pnlAvatar.Location = new Point(8, 9);
            pnlAvatar.Name = "pnlAvatar";
            pnlAvatar.Size = new Size(26, 26);
            pnlAvatar.TabIndex = 0;
            // 
            // lblAvatar
            // 
            lblAvatar.AutoSize = true;
            lblAvatar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAvatar.ForeColor = Color.White;
            lblAvatar.Location = new Point(6, 3);
            lblAvatar.Name = "lblAvatar";
            lblAvatar.Size = new Size(16, 19);
            lblAvatar.TabIndex = 0;
            lblAvatar.Text = "E";
            // 
            // lblSDG
            // 
            lblSDG.AutoSize = true;
            lblSDG.Font = new Font("Segoe UI", 8F);
            lblSDG.ForeColor = Color.FromArgb(148, 163, 184);
            lblSDG.Location = new Point(20, 47);
            lblSDG.Name = "lblSDG";
            lblSDG.Size = new Size(81, 13);
            lblSDG.TabIndex = 1;
            lblSDG.Text = "SDG 12 & SDG 2";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(245, 158, 11);
            lblBrand.Location = new Point(20, 20);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(147, 25);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "EkmekKöprüsü";
            // 
            // pnlIlan
            // 
            pnlIlan.BackColor = Color.White;
            pnlIlan.BorderStyle = BorderStyle.FixedSingle;
            pnlIlan.Controls.Add(pnlIlanSerit);
            pnlIlan.Controls.Add(btnYayinla);
            pnlIlan.Controls.Add(txtFiyat);
            pnlIlan.Controls.Add(lblFiyat);
            pnlIlan.Controls.Add(nudAdet);
            pnlIlan.Controls.Add(lblAdet);
            pnlIlan.Controls.Add(rbBayat);
            pnlIlan.Controls.Add(rbAskida);
            pnlIlan.Controls.Add(lblIlanTuru);
            pnlIlan.Controls.Add(cmbEkmekTuru);
            pnlIlan.Controls.Add(lblTur);
            pnlIlan.Controls.Add(lblIlanBaslik);
            pnlIlan.Location = new Point(242, 22);
            pnlIlan.Name = "pnlIlan";
            pnlIlan.Size = new Size(470, 360);
            pnlIlan.TabIndex = 1;
            // 
            // pnlIlanSerit
            // 
            pnlIlanSerit.BackColor = Color.FromArgb(217, 119, 6);
            pnlIlanSerit.Dock = DockStyle.Top;
            pnlIlanSerit.Location = new Point(0, 0);
            pnlIlanSerit.Name = "pnlIlanSerit";
            pnlIlanSerit.Size = new Size(468, 6);
            pnlIlanSerit.TabIndex = 11;
            // 
            // btnYayinla
            // 
            btnYayinla.BackColor = Color.FromArgb(217, 119, 6);
            btnYayinla.Cursor = Cursors.Hand;
            btnYayinla.FlatAppearance.BorderSize = 0;
            btnYayinla.FlatStyle = FlatStyle.Flat;
            btnYayinla.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnYayinla.ForeColor = Color.White;
            btnYayinla.Location = new Point(24, 276);
            btnYayinla.Name = "btnYayinla";
            btnYayinla.Size = new Size(422, 44);
            btnYayinla.TabIndex = 10;
            btnYayinla.Text = "İlanı Sisteme Yayınla";
            btnYayinla.UseVisualStyleBackColor = false;
            btnYayinla.Click += BtnYayinla_Click;
            // 
            // txtFiyat
            // 
            txtFiyat.BackColor = Color.FromArgb(255, 251, 235);
            txtFiyat.Enabled = false;
            txtFiyat.Font = new Font("Segoe UI", 11F);
            txtFiyat.Location = new Point(240, 215);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(206, 27);
            txtFiyat.TabIndex = 9;
            txtFiyat.Text = "0.00 (Askıda Ekmek)";
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFiyat.ForeColor = Color.FromArgb(100, 116, 139);
            lblFiyat.Location = new Point(240, 195);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(57, 15);
            lblFiyat.TabIndex = 8;
            lblFiyat.Text = "Fiyat (TL)";
            // 
            // nudAdet
            // 
            nudAdet.BackColor = Color.FromArgb(255, 251, 235);
            nudAdet.Font = new Font("Segoe UI", 11F);
            nudAdet.Location = new Point(24, 215);
            nudAdet.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(200, 27);
            nudAdet.TabIndex = 7;
            nudAdet.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // lblAdet
            // 
            lblAdet.AutoSize = true;
            lblAdet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAdet.ForeColor = Color.FromArgb(100, 116, 139);
            lblAdet.Location = new Point(24, 195);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(34, 15);
            lblAdet.TabIndex = 6;
            lblAdet.Text = "Adet";
            // 
            // rbBayat
            // 
            rbBayat.AutoSize = true;
            rbBayat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rbBayat.ForeColor = Color.FromArgb(180, 83, 9);
            rbBayat.Location = new Point(255, 148);
            rbBayat.Name = "rbBayat";
            rbBayat.Size = new Size(183, 23);
            rbBayat.TabIndex = 5;
            rbBayat.Text = "Bayat Ekmek (İndirimli)";
            rbBayat.UseVisualStyleBackColor = true;
            rbBayat.CheckedChanged += IlanTuru_Changed;
            // 
            // rbAskida
            // 
            rbAskida.AutoSize = true;
            rbAskida.Checked = true;
            rbAskida.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rbAskida.ForeColor = Color.FromArgb(21, 128, 61);
            rbAskida.Location = new Point(24, 148);
            rbAskida.Name = "rbAskida";
            rbAskida.Size = new Size(227, 23);
            rbAskida.TabIndex = 4;
            rbAskida.TabStop = true;
            rbAskida.Text = "Askıda Ekmek (Ücretsiz Bağış)";
            rbAskida.UseVisualStyleBackColor = true;
            rbAskida.CheckedChanged += IlanTuru_Changed;
            // 
            // lblIlanTuru
            // 
            lblIlanTuru.AutoSize = true;
            lblIlanTuru.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblIlanTuru.ForeColor = Color.FromArgb(100, 116, 139);
            lblIlanTuru.Location = new Point(24, 126);
            lblIlanTuru.Name = "lblIlanTuru";
            lblIlanTuru.Size = new Size(55, 15);
            lblIlanTuru.TabIndex = 3;
            lblIlanTuru.Text = "İlan Türü";
            // 
            // cmbEkmekTuru
            // 
            cmbEkmekTuru.BackColor = Color.FromArgb(255, 251, 235);
            cmbEkmekTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEkmekTuru.Font = new Font("Segoe UI", 11F);
            cmbEkmekTuru.FormattingEnabled = true;
            cmbEkmekTuru.Items.AddRange(new object[] { "Somun Ekmek (Beyaz)", "Tam Buğday Ekmeği", "Kepekli Ekmek", "Çavdar Ekmeği", "Simit / Poğaça" });
            cmbEkmekTuru.Location = new Point(24, 82);
            cmbEkmekTuru.Name = "cmbEkmekTuru";
            cmbEkmekTuru.Size = new Size(422, 28);
            cmbEkmekTuru.TabIndex = 2;
            // 
            // lblTur
            // 
            lblTur.AutoSize = true;
            lblTur.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTur.ForeColor = Color.FromArgb(100, 116, 139);
            lblTur.Location = new Point(24, 62);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(73, 15);
            lblTur.TabIndex = 1;
            lblTur.Text = "Ekmek Türü";
            // 
            // lblIlanBaslik
            // 
            lblIlanBaslik.AutoSize = true;
            lblIlanBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblIlanBaslik.ForeColor = Color.FromArgb(180, 83, 9);
            lblIlanBaslik.Location = new Point(24, 22);
            lblIlanBaslik.Name = "lblIlanBaslik";
            lblIlanBaslik.Size = new Size(178, 25);
            lblIlanBaslik.TabIndex = 0;
            lblIlanBaslik.Text = "Ekmek İlanı Oluştur";
            // 
            // pnlKod
            // 
            pnlKod.BackColor = Color.White;
            pnlKod.BorderStyle = BorderStyle.FixedSingle;
            pnlKod.Controls.Add(pnlKodSerit);
            pnlKod.Controls.Add(btnTeslim);
            pnlKod.Controls.Add(txtKod);
            pnlKod.Controls.Add(lblKodAcik);
            pnlKod.Controls.Add(lblKodBaslik);
            pnlKod.Location = new Point(726, 22);
            pnlKod.Name = "pnlKod";
            pnlKod.Size = new Size(242, 210);
            pnlKod.TabIndex = 2;
            // 
            // pnlKodSerit
            // 
            pnlKodSerit.BackColor = Color.FromArgb(22, 163, 74);
            pnlKodSerit.Dock = DockStyle.Top;
            pnlKodSerit.Location = new Point(0, 0);
            pnlKodSerit.Name = "pnlKodSerit";
            pnlKodSerit.Size = new Size(240, 6);
            pnlKodSerit.TabIndex = 4;
            // 
            // btnTeslim
            // 
            btnTeslim.BackColor = Color.FromArgb(22, 163, 74);
            btnTeslim.Cursor = Cursors.Hand;
            btnTeslim.FlatAppearance.BorderSize = 0;
            btnTeslim.FlatStyle = FlatStyle.Flat;
            btnTeslim.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTeslim.ForeColor = Color.White;
            btnTeslim.Location = new Point(18, 134);
            btnTeslim.Name = "btnTeslim";
            btnTeslim.Size = new Size(204, 42);
            btnTeslim.TabIndex = 3;
            btnTeslim.Text = "Teslim Et (Onayla)";
            btnTeslim.UseVisualStyleBackColor = false;
            btnTeslim.Click += BtnTeslim_Click;
            // 
            // txtKod
            // 
            txtKod.BackColor = Color.FromArgb(240, 253, 244);
            txtKod.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            txtKod.ForeColor = Color.FromArgb(148, 163, 184);
            txtKod.Location = new Point(18, 76);
            txtKod.Name = "txtKod";
            txtKod.Size = new Size(204, 32);
            txtKod.TabIndex = 2;
            txtKod.Text = "EKM-8492";
            txtKod.TextAlign = HorizontalAlignment.Center;
            // 
            // lblKodAcik
            // 
            lblKodAcik.AutoSize = true;
            lblKodAcik.Font = new Font("Segoe UI", 9F);
            lblKodAcik.ForeColor = Color.FromArgb(100, 116, 139);
            lblKodAcik.Location = new Point(18, 52);
            lblKodAcik.Name = "lblKodAcik";
            lblKodAcik.Size = new Size(115, 15);
            lblKodAcik.TabIndex = 1;
            lblKodAcik.Text = "Teslim kodunu girin:";
            // 
            // lblKodBaslik
            // 
            lblKodBaslik.AutoSize = true;
            lblKodBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblKodBaslik.ForeColor = Color.FromArgb(21, 128, 61);
            lblKodBaslik.Location = new Point(18, 22);
            lblKodBaslik.Name = "lblKodBaslik";
            lblKodBaslik.Size = new Size(128, 21);
            lblKodBaslik.TabIndex = 0;
            lblKodBaslik.Text = "Kod Doğrulama";
            // 
            // pnlAktif
            // 
            pnlAktif.BackColor = Color.White;
            pnlAktif.BorderStyle = BorderStyle.FixedSingle;
            pnlAktif.Controls.Add(pnlAktifSerit);
            pnlAktif.Controls.Add(lvIlanlar);
            pnlAktif.Controls.Add(lblAktifBaslik);
            pnlAktif.Location = new Point(242, 398);
            pnlAktif.Name = "pnlAktif";
            pnlAktif.Size = new Size(726, 194);
            pnlAktif.TabIndex = 3;
            // 
            // pnlAktifSerit
            // 
            pnlAktifSerit.BackColor = Color.FromArgb(2, 132, 199);
            pnlAktifSerit.Dock = DockStyle.Top;
            pnlAktifSerit.Location = new Point(0, 0);
            pnlAktifSerit.Name = "pnlAktifSerit";
            pnlAktifSerit.Size = new Size(724, 6);
            pnlAktifSerit.TabIndex = 2;
            // 
            // lvIlanlar
            // 
            lvIlanlar.BackColor = Color.FromArgb(248, 250, 252);
            lvIlanlar.Columns.AddRange(new ColumnHeader[] { colTur, colIlanTuru, colAdet, colKalan, colDurum });
            lvIlanlar.Font = new Font("Segoe UI", 10F);
            lvIlanlar.FullRowSelect = true;
            lvIlanlar.GridLines = true;
            lvIlanlar.Location = new Point(20, 44);
            lvIlanlar.Name = "lvIlanlar";
            lvIlanlar.Size = new Size(686, 134);
            lvIlanlar.TabIndex = 1;
            lvIlanlar.UseCompatibleStateImageBehavior = false;
            lvIlanlar.View = View.Details;
            // 
            // colTur
            // 
            colTur.Text = "Ekmek Türü";
            colTur.Width = 210;
            // 
            // colIlanTuru
            // 
            colIlanTuru.Text = "İlan Türü";
            colIlanTuru.Width = 140;
            // 
            // colAdet
            // 
            colAdet.Text = "Adet";
            colAdet.Width = 90;
            // 
            // colKalan
            // 
            colKalan.Text = "Kalan";
            colKalan.Width = 90;
            // 
            // colDurum
            // 
            colDurum.Text = "Durum";
            colDurum.Width = 130;
            // 
            // lblAktifBaslik
            // 
            lblAktifBaslik.AutoSize = true;
            lblAktifBaslik.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblAktifBaslik.ForeColor = Color.FromArgb(3, 105, 161);
            lblAktifBaslik.Location = new Point(20, 14);
            lblAktifBaslik.Name = "lblAktifBaslik";
            lblAktifBaslik.Size = new Size(121, 21);
            lblAktifBaslik.TabIndex = 0;
            lblAktifBaslik.Text = "Aktif İlanlarınız";
            // 
            // FirinciForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(984, 611);
            Controls.Add(pnlAktif);
            Controls.Add(pnlKod);
            Controls.Add(pnlIlan);
            Controls.Add(pnlSolMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FirinciForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EkmekKöprüsü - Fırıncı Paneli";
            Load += FirinciForm_Load;
            pnlSolMenu.ResumeLayout(false);
            pnlSolMenu.PerformLayout();
            pnlUser.ResumeLayout(false);
            pnlUser.PerformLayout();
            pnlAvatar.ResumeLayout(false);
            pnlAvatar.PerformLayout();
            pnlIlan.ResumeLayout(false);
            pnlIlan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            pnlKod.ResumeLayout(false);
            pnlKod.PerformLayout();
            pnlAktif.ResumeLayout(false);
            pnlAktif.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSolMenu;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblSDG;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.Panel pnlAvatar;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Button btnMenuIlan;
        private System.Windows.Forms.Button btnMenuRezerve;
        private System.Windows.Forms.Button btnMenuIstatistik;
        private System.Windows.Forms.Button btnMenuAyar;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Panel pnlIlan;
        private System.Windows.Forms.Panel pnlIlanSerit;
        private System.Windows.Forms.Label lblIlanBaslik;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbEkmekTuru;
        private System.Windows.Forms.Label lblIlanTuru;
        private System.Windows.Forms.RadioButton rbAskida;
        private System.Windows.Forms.RadioButton rbBayat;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.NumericUpDown nudAdet;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.Button btnYayinla;
        private System.Windows.Forms.Panel pnlKod;
        private System.Windows.Forms.Panel pnlKodSerit;
        private System.Windows.Forms.Label lblKodBaslik;
        private System.Windows.Forms.Label lblKodAcik;
        private System.Windows.Forms.TextBox txtKod;
        private System.Windows.Forms.Button btnTeslim;
        private System.Windows.Forms.Panel pnlAktif;
        private System.Windows.Forms.Panel pnlAktifSerit;
        private System.Windows.Forms.Label lblAktifBaslik;
        private System.Windows.Forms.ListView lvIlanlar;
        private System.Windows.Forms.ColumnHeader colTur;
        private System.Windows.Forms.ColumnHeader colIlanTuru;
        private System.Windows.Forms.ColumnHeader colAdet;
        private System.Windows.Forms.ColumnHeader colKalan;
        private System.Windows.Forms.ColumnHeader colDurum;
    }
}
