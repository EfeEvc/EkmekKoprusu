using System;
using System.Drawing;
using System.Windows.Forms;
using EkmekKoprusu.Models;

namespace EkmekKoprusu
{
    public partial class GirisForm : Form
    {
        private string secilenRol = "firinci";

        public GirisForm()
        {
            InitializeComponent();
            SetupPlaceholders();
        }

        private string VarsayilanOrnekMetin()
        {
            return secilenRol == "firinci" ? "örnek: Evciler Halk Ekmek" : "örnek: Efe Evci";
        }

        private void SetupPlaceholders()
        {
            txtKullanici.GotFocus += (s, e) =>
            {
                if (txtKullanici.Text.StartsWith("örnek:"))
                {
                    txtKullanici.Text = "";
                    txtKullanici.ForeColor = Color.FromArgb(30, 41, 59);
                }
            };

            txtKullanici.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtKullanici.Text))
                {
                    txtKullanici.Text = VarsayilanOrnekMetin();
                    txtKullanici.ForeColor = Color.FromArgb(148, 163, 184);
                }
            };

            txtSifre.GotFocus += (s, e) =>
            {
                if (txtSifre.Text == "••••••••")
                {
                    txtSifre.Text = "";
                    txtSifre.ForeColor = Color.FromArgb(30, 41, 59);
                    txtSifre.PasswordChar = '•';
                }
            };

            txtSifre.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSifre.Text))
                {
                    txtSifre.PasswordChar = '\0';
                    txtSifre.Text = "••••••••";
                    txtSifre.ForeColor = Color.FromArgb(148, 163, 184);
                }
            };
        }

        private void RolSecim_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            secilenRol = btn.Tag?.ToString() ?? "firinci";

            btnFirinci.BackColor = Color.FromArgb(248, 250, 252);
            btnFirinci.ForeColor = Color.FromArgb(100, 116, 139);
            btnFirinci.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnFirinci.FlatAppearance.BorderSize = 1;

            btnTuketici.BackColor = Color.FromArgb(248, 250, 252);
            btnTuketici.ForeColor = Color.FromArgb(100, 116, 139);
            btnTuketici.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnTuketici.FlatAppearance.BorderSize = 1;

            if (secilenRol == "firinci")
            {
                btnFirinci.BackColor = Color.FromArgb(254, 243, 199);
                btnFirinci.ForeColor = Color.FromArgb(146, 64, 14);
                btnFirinci.FlatAppearance.BorderColor = Color.FromArgb(217, 119, 6);
                btnFirinci.FlatAppearance.BorderSize = 2;
                lblKullanici.Text = "Kullanıcı Adı / İşletme";
            }
            else
            {
                btnTuketici.BackColor = Color.FromArgb(220, 252, 231);
                btnTuketici.ForeColor = Color.FromArgb(21, 128, 61);
                btnTuketici.FlatAppearance.BorderColor = Color.FromArgb(22, 163, 74);
                btnTuketici.FlatAppearance.BorderSize = 2;
                lblKullanici.Text = "Ad Soyad / Telefon";
            }

            if (txtKullanici.Text.StartsWith("örnek:"))
            {
                txtKullanici.Text = VarsayilanOrnekMetin();
                txtKullanici.ForeColor = Color.FromArgb(148, 163, 184);
            }
        }

        private void BtnDemo_Click(object? sender, EventArgs e)
        {
            txtKullanici.Text = secilenRol == "firinci" ? "Evciler Halk Ekmek" : "Efe Evci";
            txtKullanici.ForeColor = Color.FromArgb(30, 41, 59);
            txtSifre.PasswordChar = '•';
            txtSifre.Text = "1234";
            txtSifre.ForeColor = Color.FromArgb(30, 41, 59);
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            string kullaniciAdi = txtKullanici.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || kullaniciAdi.StartsWith("örnek:") ||
                string.IsNullOrWhiteSpace(sifre) || sifre == "••••••••")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (secilenRol == "firinci")
            {
                Firinci firinci = new Firinci(1, kullaniciAdi, "", kullaniciAdi, sifre, "0555 000 00 00", kullaniciAdi, "Merkez");
                FirinciForm frm = new FirinciForm(firinci, this);
                frm.Show();
            }
            else
            {
                string ad = kullaniciAdi;
                string soyad = "";
                int bosluk = kullaniciAdi.IndexOf(' ');
                if (bosluk > 0)
                {
                    ad = kullaniciAdi.Substring(0, bosluk);
                    soyad = kullaniciAdi.Substring(bosluk + 1);
                }

                Tuketici tuketici = new Tuketici(2, ad, soyad, kullaniciAdi, sifre, "0555 000 00 00", "Merkez");
                TuketiciForm frm = new TuketiciForm(tuketici, this);
                frm.Show();
            }
            this.Hide();
        }
    }
}
