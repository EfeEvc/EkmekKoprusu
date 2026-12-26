using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EkmekKoprusu.Models;

namespace EkmekKoprusu
{
    public partial class FirinciForm : Form
    {
        private Firinci _firinci;
        private GirisForm? _girisForm;
        private bool _cikisYapildi;

        private Panel? pnlRezervasyonlar;
        private ListView? lvRezervasyonlar;
        private Panel? pnlIstatistik;
        private Label? lblStatIlanDeger;
        private Label? lblStatKurtarilanDeger;
        private Label? lblStatBekleyenDeger;
        private Panel? pnlAyarlar;
        private TextBox? txtAyarFirinAdi;
        private TextBox? txtAyarAdres;

        public FirinciForm() : this(new Firinci(0, "", "", "", "", "", "Evciler Halk Ekmek", "Merkez"), null)
        {
        }

        public FirinciForm(Firinci firinci, GirisForm? girisForm = null)
        {
            InitializeComponent();
            _firinci = firinci;
            _girisForm = girisForm;

            lblUserName.Text = firinci.FirinAdi;
            if (!string.IsNullOrWhiteSpace(firinci.FirinAdi))
                lblAvatar.Text = firinci.FirinAdi.Substring(0, 1).ToUpper();

            this.Text = "EkmekKöprüsü - " + firinci.BilgiGetir();
            if (cmbEkmekTuru.Items.Count > 0)
                cmbEkmekTuru.SelectedIndex = 0;

            SetupPlaceholders();
            SetupEvents();
            IlanListesiniYenile();
        }

        private void SetupPlaceholders()
        {
            txtKod.GotFocus += (s, e) =>
            {
                if (txtKod.Text == "EKM-8492")
                {
                    txtKod.Text = "";
                    txtKod.ForeColor = Color.FromArgb(15, 23, 42);
                }
            };
            txtKod.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtKod.Text))
                {
                    txtKod.Text = "EKM-8492";
                    txtKod.ForeColor = Color.FromArgb(148, 163, 184);
                }
            };
        }

        private void SetupEvents()
        {
            btnMenuIlan.Click += (s, e) => SekmeDegistir("ilan");
            btnMenuRezerve.Click += (s, e) => SekmeDegistir("rezervasyon");
            btnMenuIstatistik.Click += (s, e) => SekmeDegistir("istatistik");
            btnMenuAyar.Click += (s, e) => SekmeDegistir("ayar");
            btnCikis.Click += BtnCikis_Click;

            this.FormClosed += (s, e) =>
            {
                if (!_cikisYapildi && _girisForm != null)
                    Application.Exit();
            };
        }

        private void IlanListesiniYenile()
        {
            lvIlanlar.Items.Clear();
            foreach (EkmekIlani ilan in VeriDeposu.Ilanlar)
            {
                string turMetin = ilan.IlanTuru == IlanTuru.Askida ? "Askıda" : "Bayat";
                ListViewItem item = new ListViewItem(ilan.EkmekTuru);
                item.SubItems.AddRange(new string[]
                {
                    turMetin,
                    ilan.BaslangicAdet.ToString(),
                    ilan.Adet.ToString(),
                    ilan.Durum
                });
                item.BackColor = ilan.IlanTuru == IlanTuru.Askida
                    ? Color.FromArgb(220, 252, 231)
                    : Color.FromArgb(254, 243, 199);
                lvIlanlar.Items.Add(item);
            }
        }

        private void SekmeDegistir(string sekme)
        {
            btnMenuIlan.BackColor = Color.FromArgb(30, 41, 59);
            btnMenuRezerve.BackColor = Color.FromArgb(30, 41, 59);
            btnMenuIstatistik.BackColor = Color.FromArgb(30, 41, 59);
            btnMenuAyar.BackColor = Color.FromArgb(30, 41, 59);

            pnlIlan.Visible = false;
            pnlKod.Visible = false;
            pnlAktif.Visible = false;
            if (pnlRezervasyonlar != null) pnlRezervasyonlar.Visible = false;
            if (pnlIstatistik != null) pnlIstatistik.Visible = false;
            if (pnlAyarlar != null) pnlAyarlar.Visible = false;

            if (sekme == "ilan")
            {
                btnMenuIlan.BackColor = Color.FromArgb(217, 119, 6);
                IlanListesiniYenile();
                pnlIlan.Visible = true;
                pnlKod.Visible = true;
                pnlAktif.Visible = true;
            }
            else if (sekme == "rezervasyon")
            {
                btnMenuRezerve.BackColor = Color.FromArgb(22, 163, 74);
                RezervasyonPaneliniHazirla();
                RezervasyonlariYenile();
                pnlRezervasyonlar!.Visible = true;
            }
            else if (sekme == "istatistik")
            {
                btnMenuIstatistik.BackColor = Color.FromArgb(2, 132, 199);
                IstatistikPaneliniHazirla();
                IstatistikleriYenile();
                pnlIstatistik!.Visible = true;
            }
            else if (sekme == "ayar")
            {
                btnMenuAyar.BackColor = Color.FromArgb(124, 58, 237);
                AyarPaneliniHazirla();
                pnlAyarlar!.Visible = true;
            }
        }

        private void RezervasyonPaneliniHazirla()
        {
            if (pnlRezervasyonlar != null) return;

            pnlRezervasyonlar = new Panel
            {
                Location = new Point(242, 22),
                Size = new Size(726, 570),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel serit = new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = Color.FromArgb(22, 163, 74)
            };

            Label baslik = new Label
            {
                Text = "Gelen Rezervasyonlar ve Doğrulama Kodları",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 128, 61),
                Location = new Point(24, 22),
                AutoSize = true
            };

            lvRezervasyonlar = new ListView
            {
                Location = new Point(24, 65),
                Size = new Size(678, 430),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            lvRezervasyonlar.Columns.Add("Kod", 110);
            lvRezervasyonlar.Columns.Add("Tüketici", 160);
            lvRezervasyonlar.Columns.Add("Fırın", 160);
            lvRezervasyonlar.Columns.Add("Ekmek", 130);
            lvRezervasyonlar.Columns.Add("Durum", 110);

            Button btnSeciliOnayla = new Button
            {
                Text = "Seçili Rezervasyonu Teslim Et",
                Location = new Point(24, 510),
                Size = new Size(260, 40),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSeciliOnayla.FlatAppearance.BorderSize = 0;
            btnSeciliOnayla.Click += (s, e) =>
            {
                if (lvRezervasyonlar.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Lütfen listeden bir rezervasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string kod = lvRezervasyonlar.SelectedItems[0].Text;
                Rezervasyon? onaylanan = VeriDeposu.TeslimOnayla(kod);
                if (onaylanan != null)
                {
                    RezervasyonlariYenile();
                    string bildirim = BildirimServisi.Gonder(_firinci, $"Kod: {kod} teslim edildi.");
                    MessageBox.Show(bildirim, "Teslimat Onayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Bu rezervasyon zaten teslim edilmiş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            pnlRezervasyonlar.Controls.Add(btnSeciliOnayla);
            pnlRezervasyonlar.Controls.Add(lvRezervasyonlar);
            pnlRezervasyonlar.Controls.Add(baslik);
            pnlRezervasyonlar.Controls.Add(serit);
            this.Controls.Add(pnlRezervasyonlar);
        }

        private void RezervasyonlariYenile()
        {
            if (lvRezervasyonlar == null) return;
            lvRezervasyonlar.Items.Clear();

            foreach (Rezervasyon r in VeriDeposu.Rezervasyonlar)
            {
                ListViewItem item = new ListViewItem(r.DogrulamaKodu);
                item.SubItems.AddRange(new string[] { r.TuketiciAdi, r.FirinAdi, r.EkmekTuru, r.Durum });
                item.BackColor = r.Durum == "Teslim Edildi"
                    ? Color.FromArgb(220, 252, 231)
                    : Color.FromArgb(254, 243, 199);
                lvRezervasyonlar.Items.Add(item);
            }
        }

        private void IstatistikPaneliniHazirla()
        {
            if (pnlIstatistik != null) return;

            pnlIstatistik = new Panel
            {
                Location = new Point(242, 22),
                Size = new Size(726, 570),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel serit = new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = Color.FromArgb(2, 132, 199)
            };

            Label baslik = new Label
            {
                Text = "Sürdürülebilirlik ve Fırın İstatistikleri",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(3, 105, 161),
                Location = new Point(24, 24),
                AutoSize = true
            };

            lblStatIlanDeger = StatKartiEkle(pnlIstatistik, 24, 75, "Toplam Aktif İlan", Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9));
            lblStatKurtarilanDeger = StatKartiEkle(pnlIstatistik, 258, 75, "Kurtarılan Ekmek", Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61));
            lblStatBekleyenDeger = StatKartiEkle(pnlIstatistik, 492, 75, "Bekleyen Talep", Color.FromArgb(224, 242, 254), Color.FromArgb(3, 105, 161));

            Panel bilgiKart = new Panel
            {
                Location = new Point(24, 235),
                Size = new Size(678, 170),
                BackColor = Color.FromArgb(240, 253, 244),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSdgBaslik = new Label
            {
                Text = "BM Sürdürülebilir Kalkınma Amaçları Katkısı",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 128, 61),
                Location = new Point(20, 18),
                AutoSize = true
            };

            Label lblSdgDetay = new Label
            {
                Text = "SDG 12 (Sorumlu Tüketim ve Üretim): Gün sonunda kalan ekmekler israftan kurtarılır.\n" +
                       "SDG 2 (Açlığa Son): Askıda ekmekler ihtiyaç sahiplerine ücretsiz ulaştırılır.\n\n" +
                       "Yetki: " + _firinci.YetkiBilgisi(),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(20, 54),
                Size = new Size(630, 96)
            };

            bilgiKart.Controls.Add(lblSdgDetay);
            bilgiKart.Controls.Add(lblSdgBaslik);
            pnlIstatistik.Controls.Add(bilgiKart);
            pnlIstatistik.Controls.Add(baslik);
            pnlIstatistik.Controls.Add(serit);
            this.Controls.Add(pnlIstatistik);
        }

        private Label StatKartiEkle(Panel parent, int x, int y, string baslikMetin, Color arkaRenk, Color yaziRenk)
        {
            Panel kart = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(210, 130),
                BackColor = arkaRenk,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTanim = new Label
            {
                Text = baslikMetin,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = yaziRenk,
                Location = new Point(16, 18),
                AutoSize = true
            };

            Label lblDeger = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = yaziRenk,
                Location = new Point(16, 52),
                AutoSize = true
            };

            kart.Controls.Add(lblDeger);
            kart.Controls.Add(lblTanim);
            parent.Controls.Add(kart);
            return lblDeger;
        }

        private void IstatistikleriYenile()
        {
            int bekleyen = 0;
            foreach (Rezervasyon r in VeriDeposu.Rezervasyonlar)
            {
                if (r.Durum == "Bekliyor") bekleyen++;
            }

            if (lblStatIlanDeger != null) lblStatIlanDeger.Text = VeriDeposu.Ilanlar.Count.ToString();
            if (lblStatKurtarilanDeger != null) lblStatKurtarilanDeger.Text = VeriDeposu.KurtarilanEkmekSayisi.ToString();
            if (lblStatBekleyenDeger != null) lblStatBekleyenDeger.Text = bekleyen.ToString();
        }

        private void AyarPaneliniHazirla()
        {
            if (pnlAyarlar != null) return;

            pnlAyarlar = new Panel
            {
                Location = new Point(242, 22),
                Size = new Size(726, 570),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel serit = new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = Color.FromArgb(124, 58, 237)
            };

            Label baslik = new Label
            {
                Text = "Fırın Profil Ayarları",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(109, 40, 217),
                Location = new Point(24, 24),
                AutoSize = true
            };

            Label lblFirin = new Label
            {
                Text = "Fırın Adı",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 78),
                AutoSize = true
            };

            txtAyarFirinAdi = new TextBox
            {
                Text = _firinci.FirinAdi,
                Font = new Font("Segoe UI", 11F),
                Location = new Point(24, 104),
                Size = new Size(380, 27),
                BackColor = Color.FromArgb(255, 251, 235)
            };

            Label lblAdres = new Label
            {
                Text = "Fırın Adresi / Konum",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 152),
                AutoSize = true
            };

            txtAyarAdres = new TextBox
            {
                Text = _firinci.Adres,
                Font = new Font("Segoe UI", 11F),
                Location = new Point(24, 178),
                Size = new Size(380, 27),
                BackColor = Color.FromArgb(255, 251, 235)
            };

            Button btnKaydet = new Button
            {
                Text = "Bilgileri Kaydet",
                Location = new Point(24, 230),
                Size = new Size(200, 42),
                BackColor = Color.FromArgb(124, 58, 237),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAyarFirinAdi.Text))
                {
                    MessageBox.Show("Fırın adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _firinci.FirinAdi = txtAyarFirinAdi.Text.Trim();
                _firinci.Adres = string.IsNullOrWhiteSpace(txtAyarAdres.Text) ? "Merkez" : txtAyarAdres.Text.Trim();
                lblUserName.Text = _firinci.FirinAdi;
                lblAvatar.Text = _firinci.FirinAdi.Substring(0, 1).ToUpper();
                this.Text = "EkmekKöprüsü - " + _firinci.BilgiGetir();
                MessageBox.Show("Fırın bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            pnlAyarlar.Controls.Add(btnKaydet);
            pnlAyarlar.Controls.Add(txtAyarAdres);
            pnlAyarlar.Controls.Add(lblAdres);
            pnlAyarlar.Controls.Add(txtAyarFirinAdi);
            pnlAyarlar.Controls.Add(lblFirin);
            pnlAyarlar.Controls.Add(baslik);
            pnlAyarlar.Controls.Add(serit);
            this.Controls.Add(pnlAyarlar);
        }

        private void BtnCikis_Click(object? sender, EventArgs e)
        {
            _cikisYapildi = true;
            if (_girisForm != null)
                _girisForm.Show();
            else
                new GirisForm().Show();
            this.Close();
        }

        private void IlanTuru_Changed(object? sender, EventArgs e)
        {
            if (rbAskida.Checked)
            {
                txtFiyat.Text = "0.00 (Askıda Ekmek)";
                txtFiyat.Enabled = false;
            }
            else
            {
                txtFiyat.Text = "4.00";
                txtFiyat.Enabled = true;
            }
        }

        private void BtnYayinla_Click(object? sender, EventArgs e)
        {
            string tur = cmbEkmekTuru.SelectedItem?.ToString() ?? "Somun Ekmek";
            string ilanTuruMetin = rbAskida.Checked ? "Askıda" : "Bayat";
            IlanTuru ilanTuru = rbAskida.Checked ? IlanTuru.Askida : IlanTuru.Bayat;
            int adet = (int)nudAdet.Value;

            double fiyat = 0;
            if (!rbAskida.Checked)
            {
                string fiyatMetin = txtFiyat.Text.Trim().Replace(',', '.');
                if (!double.TryParse(fiyatMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out fiyat) || fiyat <= 0)
                {
                    MessageBox.Show("Lütfen geçerli bir indirimli fiyat girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string konum = string.IsNullOrWhiteSpace(_firinci.Adres) ? "Merkez" : _firinci.Adres;
            VeriDeposu.IlanEkle(tur, ilanTuru, adet, fiyat, _firinci.FirinAdi, konum);
            _firinci.IlanYayinla();
            IlanListesiniYenile();

            string bildirim = BildirimServisi.Gonder(_firinci, $"{tur} ({ilanTuruMetin}) - {adet} adet ilan yayınlandı.");
            MessageBox.Show(bildirim, "EkmekKöprüsü", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnTeslim_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKod.Text) || txtKod.Text == "EKM-8492")
            {
                MessageBox.Show("Lütfen teslim edilecek gerçek kodu girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Rezervasyon? onaylanan = VeriDeposu.TeslimOnayla(txtKod.Text);
            if (onaylanan == null)
            {
                MessageBox.Show("Bu koda ait bekleyen bir rezervasyon bulunamadı!\nÖnce tüketici ekranından rezervasyon yapın veya Rezervasyonlar sekmesinden kodu kontrol edin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string bildirim = BildirimServisi.Gonder(_firinci, $"Kod: {onaylanan.DogrulamaKodu} ({onaylanan.EkmekTuru}) teslim edildi.");
            MessageBox.Show($"{bildirim}\n\nKurtarılan ekmek sayısı: {VeriDeposu.KurtarilanEkmekSayisi}", "Teslimat Onayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtKod.Text = "EKM-8492";
            txtKod.ForeColor = Color.FromArgb(148, 163, 184);
        }

        private void lblUserName_Click(object sender, EventArgs e) { }

        private void FirinciForm_Load(object sender, EventArgs e) { }
    }
}
