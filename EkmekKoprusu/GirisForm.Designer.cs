namespace EkmekKoprusu
{
    partial class GirisForm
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
            pnlUstSerit = new Panel();
            kartGiris = new Panel();
            pnlKartUst = new Panel();
            lblSlogan = new Label();
            lblLogo = new Label();
            btnFirinci = new Button();
            btnTuketici = new Button();
            lblKullanici = new Label();
            txtKullanici = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnGiris = new Button();
            btnDemo = new Button();
            lblSDG = new Label();
            kartGiris.SuspendLayout();
            pnlKartUst.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUstSerit
            // 
            pnlUstSerit.BackColor = Color.FromArgb(217, 119, 6);
            pnlUstSerit.Dock = DockStyle.Top;
            pnlUstSerit.Location = new Point(0, 0);
            pnlUstSerit.Name = "pnlUstSerit";
            pnlUstSerit.Size = new Size(984, 8);
            pnlUstSerit.TabIndex = 1;
            // 
            // kartGiris
            // 
            kartGiris.BackColor = Color.White;
            kartGiris.BorderStyle = BorderStyle.FixedSingle;
            kartGiris.Controls.Add(lblSDG);
            kartGiris.Controls.Add(btnDemo);
            kartGiris.Controls.Add(btnGiris);
            kartGiris.Controls.Add(txtSifre);
            kartGiris.Controls.Add(lblSifre);
            kartGiris.Controls.Add(txtKullanici);
            kartGiris.Controls.Add(lblKullanici);
            kartGiris.Controls.Add(btnTuketici);
            kartGiris.Controls.Add(btnFirinci);
            kartGiris.Controls.Add(pnlKartUst);
            kartGiris.Location = new Point(292, 68);
            kartGiris.Name = "kartGiris";
            kartGiris.Size = new Size(400, 475);
            kartGiris.TabIndex = 0;
            // 
            // pnlKartUst
            // 
            pnlKartUst.BackColor = Color.FromArgb(217, 119, 6);
            pnlKartUst.Controls.Add(lblSlogan);
            pnlKartUst.Controls.Add(lblLogo);
            pnlKartUst.Dock = DockStyle.Top;
            pnlKartUst.Location = new Point(0, 0);
            pnlKartUst.Name = "pnlKartUst";
            pnlKartUst.Size = new Size(398, 92);
            pnlKartUst.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(92, 16);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(208, 37);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "EkmekKöprüsü";
            // 
            // lblSlogan
            // 
            lblSlogan.AutoSize = true;
            lblSlogan.Font = new Font("Segoe UI", 9.5F);
            lblSlogan.ForeColor = Color.FromArgb(254, 243, 199);
            lblSlogan.Location = new Point(96, 56);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(192, 17);
            lblSlogan.TabIndex = 1;
            lblSlogan.Text = "Dijital Askıda Ekmek Platformu";
            // 
            // btnFirinci
            // 
            btnFirinci.BackColor = Color.FromArgb(254, 243, 199);
            btnFirinci.Cursor = Cursors.Hand;
            btnFirinci.FlatAppearance.BorderColor = Color.FromArgb(217, 119, 6);
            btnFirinci.FlatAppearance.BorderSize = 2;
            btnFirinci.FlatStyle = FlatStyle.Flat;
            btnFirinci.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFirinci.ForeColor = Color.FromArgb(146, 64, 14);
            btnFirinci.Location = new Point(22, 112);
            btnFirinci.Name = "btnFirinci";
            btnFirinci.Size = new Size(170, 46);
            btnFirinci.TabIndex = 1;
            btnFirinci.Tag = "firinci";
            btnFirinci.Text = "Fırıncı / İşletme";
            btnFirinci.UseVisualStyleBackColor = false;
            btnFirinci.Click += RolSecim_Click;
            // 
            // btnTuketici
            // 
            btnTuketici.BackColor = Color.FromArgb(248, 250, 252);
            btnTuketici.Cursor = Cursors.Hand;
            btnTuketici.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnTuketici.FlatStyle = FlatStyle.Flat;
            btnTuketici.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTuketici.ForeColor = Color.FromArgb(100, 116, 139);
            btnTuketici.Location = new Point(206, 112);
            btnTuketici.Name = "btnTuketici";
            btnTuketici.Size = new Size(170, 46);
            btnTuketici.TabIndex = 2;
            btnTuketici.Tag = "tuketici";
            btnTuketici.Text = "Tüketici / İhtiyaç";
            btnTuketici.UseVisualStyleBackColor = false;
            btnTuketici.Click += RolSecim_Click;
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKullanici.ForeColor = Color.FromArgb(71, 85, 105);
            lblKullanici.Location = new Point(22, 176);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(127, 15);
            lblKullanici.TabIndex = 3;
            lblKullanici.Text = "Kullanıcı Adı / İşletme";
            // 
            // txtKullanici
            // 
            txtKullanici.BackColor = Color.FromArgb(255, 251, 235);
            txtKullanici.Font = new Font("Segoe UI", 11F);
            txtKullanici.ForeColor = Color.FromArgb(148, 163, 184);
            txtKullanici.Location = new Point(22, 198);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(354, 27);
            txtKullanici.TabIndex = 4;
            txtKullanici.Text = "örnek: Evciler Halk Ekmek";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(71, 85, 105);
            lblSifre.Location = new Point(22, 242);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(34, 15);
            lblSifre.TabIndex = 5;
            lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.FromArgb(255, 251, 235);
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.ForeColor = Color.FromArgb(148, 163, 184);
            txtSifre.Location = new Point(22, 264);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(354, 27);
            txtSifre.TabIndex = 6;
            txtSifre.Text = "••••••••";
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.FromArgb(22, 163, 74);
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(22, 314);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(354, 44);
            btnGiris.TabIndex = 7;
            btnGiris.Text = "Sisteme Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += BtnGiris_Click;
            // 
            // btnDemo
            // 
            btnDemo.BackColor = Color.FromArgb(254, 243, 199);
            btnDemo.Cursor = Cursors.Hand;
            btnDemo.FlatAppearance.BorderColor = Color.FromArgb(245, 158, 11);
            btnDemo.FlatStyle = FlatStyle.Flat;
            btnDemo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDemo.ForeColor = Color.FromArgb(146, 64, 14);
            btnDemo.Location = new Point(22, 368);
            btnDemo.Name = "btnDemo";
            btnDemo.Size = new Size(354, 34);
            btnDemo.TabIndex = 8;
            btnDemo.Text = "Örnek Bilgilerle Hızlı Doldur";
            btnDemo.UseVisualStyleBackColor = false;
            btnDemo.Click += BtnDemo_Click;
            // 
            // lblSDG
            // 
            lblSDG.BackColor = Color.FromArgb(220, 252, 231);
            lblSDG.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSDG.ForeColor = Color.FromArgb(21, 128, 61);
            lblSDG.Location = new Point(22, 420);
            lblSDG.Name = "lblSDG";
            lblSDG.Size = new Size(354, 30);
            lblSDG.TabIndex = 9;
            lblSDG.Text = "SDG 12: Sorumlu Tüketim  |  SDG 2: Açlığa Son";
            lblSDG.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GirisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(984, 611);
            Controls.Add(kartGiris);
            Controls.Add(pnlUstSerit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GirisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EkmekKöprüsü - Giriş";
            kartGiris.ResumeLayout(false);
            kartGiris.PerformLayout();
            pnlKartUst.ResumeLayout(false);
            pnlKartUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUstSerit;
        private System.Windows.Forms.Panel kartGiris;
        private System.Windows.Forms.Panel pnlKartUst;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Button btnFirinci;
        private System.Windows.Forms.Button btnTuketici;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.TextBox txtKullanici;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Button btnDemo;
        private System.Windows.Forms.Label lblSDG;
    }
}
