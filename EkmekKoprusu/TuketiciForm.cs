using System;
using System.Drawing;
using System.Windows.Forms;
using EkmekKoprusu.Models;

namespace EkmekKoprusu
{
    public partial class TuketiciForm : Form
    {
        private Tuketici _tuketici;
        private GirisForm? _girisForm;
        private bool _cikisYapildi;
        private string _aktifFiltre = "tumu";

        private FlowLayoutPanel? pnlKartAkisi;
        private Panel? pnlTalepler;
        private ListView? lvTalepler;
        private Panel? pnlIstatistik;
        private Label? lblStatRezerveDeger;
        private Label? lblStatKurtarilanDeger;
        private Label? lblStatAktifIlanDeger;

        public TuketiciForm() : this(new Tuketici(0, "Efe", "Evci", "efeevci", "1234", "", "Merkez"), null)
        {
        }

        public TuketiciForm(Tuketici tuketici, GirisForm? girisForm = null)
        {
            InitializeComponent();
            _tuketici = tuketici;
            _girisForm = girisForm;

            lblName.Text = tuketici.TamAd();
            this.Text = "EkmekKöprüsü - " + tuketici.BilgiGetir();

            kart1.Visible = false;
            kart2.Visible = false;
            kart3.Visible = false;
            kart4.Visible = false;

            KartAkisiOlustur();
            SetupEvents();
            KartlariYenile();
        }

        private void KartAkisiOlustur()
        {
            pnlKartAkisi = new FlowLayoutPanel
            {
                Location = new Point(242, 98),
                Size = new Size(734, 498),
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            this.Controls.Add(pnlKartAkisi);
        }

        private void SetupEvents()
        {
            btnEkmekBul.Click += (s, e) => SekmeDegistir("bul");
            btnTalepler.Click += (s, e) => SekmeDegistir("talepler");
            btnIstatistik.Click += (s, e) => SekmeDegistir("istatistik");
            btnCikis.Click += BtnCikis_Click;

            btnFiltreTumu.Click += (s, e) => Filtrele("tumu");
            btnFiltreAskida.Click += (s, e) => Filtrele("askida");
            btnFiltreBayat.Click += (s, e) => Filtrele("bayat");

            this.FormClosed += (s, e) =>
            {
                if (!_cikisYapildi && _girisForm != null)
                    Application.Exit();
            };
        }

        private void Filtrele(string filtre)
        {
            _aktifFiltre = filtre;

            btnFiltreTumu.BackColor = Color.White;
            btnFiltreTumu.ForeColor = Color.FromArgb(71, 85, 105);
            btnFiltreAskida.BackColor = Color.FromArgb(220, 252, 231);
            btnFiltreAskida.ForeColor = Color.FromArgb(21, 128, 61);
            btnFiltreBayat.BackColor = Color.FromArgb(254, 243, 199);
            btnFiltreBayat.ForeColor = Color.FromArgb(180, 83, 9);

            if (filtre == "tumu")
            {
                btnFiltreTumu.BackColor = Color.FromArgb(15, 23, 42);
                btnFiltreTumu.ForeColor = Color.White;
            }
            else if (filtre == "askida")
            {
                btnFiltreAskida.BackColor = Color.FromArgb(22, 163, 74);
                btnFiltreAskida.ForeColor = Color.White;
            }
            else if (filtre == "bayat")
            {
                btnFiltreBayat.BackColor = Color.FromArgb(217, 119, 6);
                btnFiltreBayat.ForeColor = Color.White;
            }

            KartlariYenile();
        }

        private void KartlariYenile()
        {
            if (pnlKartAkisi == null) return;
            pnlKartAkisi.Controls.Clear();

            foreach (EkmekIlani ilan in VeriDeposu.Ilanlar)
            {
                if (_aktifFiltre == "askida" && ilan.IlanTuru != IlanTuru.Askida) continue;
                if (_aktifFiltre == "bayat" && ilan.IlanTuru != IlanTuru.Bayat) continue;

                pnlKartAkisi.Controls.Add(KartOlustur(ilan));
            }
        }

        private Panel KartOlustur(EkmekIlani ilan)
        {
            bool askida = ilan.IlanTuru == IlanTuru.Askida;
            bool tukendi = ilan.Adet <= 0;

            Panel kart = new Panel
            {
                Size = new Size(348, 210),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(8, 6, 8, 12)
            };

            Panel serit = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = askida ? Color.FromArgb(22, 163, 74) : Color.FromArgb(217, 119, 6)
            };

            Label lblBadge = new Label
            {
                Text = askida ? "ASKIDA" : "İNDİRİMLİ",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Size = new Size(76, 20),
                Location = new Point(254, 16),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = askida ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 243, 199),
                ForeColor = askida ? Color.FromArgb(21, 128, 61) : Color.FromArgb(180, 83, 9)
            };

            Label lblAd = new Label
            {
                Text = ilan.FirinAdi,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(16, 16),
                AutoSize = true
            };

            Label lblKonum = new Label
            {
                Text = ilan.Konum,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(16, 38),
                AutoSize = true
            };

            Label lblEkmek = new Label
            {
                Text = ilan.EkmekTuru,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(217, 119, 6),
                Location = new Point(16, 66),
                AutoSize = true
            };

            Panel cizgi = new Panel
            {
                Size = new Size(314, 1),
                Location = new Point(16, 100),
                BackColor = Color.FromArgb(226, 232, 240)
            };

            Label lblAdet = new Label
            {
                Text = tukendi ? "Tükendi" : $"{ilan.Adet} Adet",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = tukendi ? Color.FromArgb(185, 28, 28) : Color.FromArgb(51, 65, 85),
                Location = new Point(16, 114),
                AutoSize = true
            };

            Label lblFiyat = new Label
            {
                Text = askida ? "ÜCRETSİZ" : $"{ilan.Fiyat:0.00} TL",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = askida ? Color.FromArgb(22, 163, 74) : Color.FromArgb(180, 83, 9),
                Location = new Point(252, 114),
                AutoSize = true
            };

            Button btnAksiyon = new Button
            {
                Size = new Size(314, 38),
                Location = new Point(16, 150),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Cursor = tukendi ? Cursors.Default : Cursors.Hand,
                Enabled = !tukendi
            };
            btnAksiyon.FlatAppearance.BorderSize = 0;

            if (tukendi)
            {
                btnAksiyon.Text = "Stok Tükendi";
                btnAksiyon.BackColor = Color.FromArgb(148, 163, 184);
            }
            else if (askida)
            {
                btnAksiyon.Text = "Rezerve Et (Kod Al)";
                btnAksiyon.BackColor = Color.FromArgb(22, 163, 74);
            }
            else
            {
                btnAksiyon.Text = "Satın Al (Kod Al)";
                btnAksiyon.BackColor = Color.FromArgb(217, 119, 6);
            }

            btnAksiyon.Click += (s, e) => IslemYap(ilan);

            kart.Controls.Add(btnAksiyon);
            kart.Controls.Add(lblFiyat);
            kart.Controls.Add(lblAdet);
            kart.Controls.Add(cizgi);
            kart.Controls.Add(lblEkmek);
            kart.Controls.Add(lblKonum);
            kart.Controls.Add(lblAd);
            kart.Controls.Add(lblBadge);
            kart.Controls.Add(serit);
            return kart;
        }

        private void IslemYap(EkmekIlani ilan)
        {
            Rezervasyon? rezervasyon = VeriDeposu.RezervasyonOlustur(ilan, _tuketici);
            if (rezervasyon == null)
            {
                MessageBox.Show("Bu ilandaki ekmekler tükenmiştir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KartlariYenile();
                return;
            }

            KartlariYenile();

            string detay = ilan.IlanTuru == IlanTuru.Askida
                ? $"{ilan.FirinAdi} için askıda ekmek rezervasyonunuz alındı."
                : $"{ilan.FirinAdi} ({ilan.Fiyat:0.00} TL) indirimli ekmek siparişi oluşturuldu.";

            string bildirim = BildirimServisi.Gonder(_tuketici, detay);
            MessageBox.Show(
                $"{bildirim}\n\nTeslimat Kodunuz: {rezervasyon.DogrulamaKodu}\nFırından bu kod ile teslim alabilirsiniz.",
                "İşlem Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void SekmeDegistir(string sekme)
        {
            btnEkmekBul.BackColor = Color.FromArgb(30, 41, 59);
            btnTalepler.BackColor = Color.FromArgb(30, 41, 59);
            btnIstatistik.BackColor = Color.FromArgb(30, 41, 59);

            lblBaslik.Visible = false;
            btnFiltreTumu.Visible = false;
            btnFiltreAskida.Visible = false;
            btnFiltreBayat.Visible = false;
            if (pnlKartAkisi != null) pnlKartAkisi.Visible = false;
            if (pnlTalepler != null) pnlTalepler.Visible = false;
            if (pnlIstatistik != null) pnlIstatistik.Visible = false;

            if (sekme == "bul")
            {
                btnEkmekBul.BackColor = Color.FromArgb(22, 163, 74);
                lblBaslik.Visible = true;
                btnFiltreTumu.Visible = true;
                btnFiltreAskida.Visible = true;
                btnFiltreBayat.Visible = true;
                if (pnlKartAkisi != null)
                {
                    KartlariYenile();
                    pnlKartAkisi.Visible = true;
                }
            }
            else if (sekme == "talepler")
            {
                btnTalepler.BackColor = Color.FromArgb(217, 119, 6);
                TalepPaneliniHazirla();
                TalepleriYenile();
                pnlTalepler!.Visible = true;
            }
            else if (sekme == "istatistik")
            {
                btnIstatistik.BackColor = Color.FromArgb(2, 132, 199);
                IstatistikPaneliniHazirla();
                IstatistikleriYenile();
                pnlIstatistik!.Visible = true;
            }
        }

        private void TalepPaneliniHazirla()
        {
            if (pnlTalepler != null) return;

            pnlTalepler = new Panel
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
                BackColor = Color.FromArgb(217, 119, 6)
            };

            Label baslik = new Label
            {
                Text = "Oluşturduğum Talepler ve Doğrulama Kodlarım",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 83, 9),
                Location = new Point(24, 22),
                AutoSize = true
            };

            lvTalepler = new ListView
            {
                Location = new Point(24, 65),
                Size = new Size(678, 475),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            lvTalepler.Columns.Add("Kod", 110);
            lvTalepler.Columns.Add("Fırın", 180);
            lvTalepler.Columns.Add("Ekmek Türü", 150);
            lvTalepler.Columns.Add("Saat", 110);
            lvTalepler.Columns.Add("Durum", 120);

            pnlTalepler.Controls.Add(lvTalepler);
            pnlTalepler.Controls.Add(baslik);
            pnlTalepler.Controls.Add(serit);
            this.Controls.Add(pnlTalepler);
        }

        private void TalepleriYenile()
        {
            if (lvTalepler == null) return;
            lvTalepler.Items.Clear();

            foreach (Rezervasyon r in VeriDeposu.Rezervasyonlar)
            {
                ListViewItem item = new ListViewItem(r.DogrulamaKodu);
                item.SubItems.AddRange(new string[]
                {
                    r.FirinAdi,
                    r.EkmekTuru,
                    r.Tarih.ToString("HH:mm"),
                    r.Durum
                });
                item.BackColor = r.Durum == "Teslim Edildi"
                    ? Color.FromArgb(220, 252, 231)
                    : Color.FromArgb(254, 243, 199);
                lvTalepler.Items.Add(item);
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
                Text = "Toplumsal Katkı ve İsraf Önleme İstatistikleri",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(3, 105, 161),
                Location = new Point(24, 24),
                AutoSize = true
            };

            lblStatRezerveDeger = StatKartiEkle(pnlIstatistik, 24, 75, "Taleplerim", Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9));
            lblStatKurtarilanDeger = StatKartiEkle(pnlIstatistik, 258, 75, "Kurtarılan Ekmek", Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61));
            lblStatAktifIlanDeger = StatKartiEkle(pnlIstatistik, 492, 75, "Açık Paylaşımlar", Color.FromArgb(224, 242, 254), Color.FromArgb(3, 105, 161));

            Panel bilgiKart = new Panel
            {
                Location = new Point(24, 235),
                Size = new Size(678, 170),
                BackColor = Color.FromArgb(240, 253, 244),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSdgBaslik = new Label
            {
                Text = "EkmekKöprüsü ile İsrafı Önle",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 128, 61),
                Location = new Point(20, 18),
                AutoSize = true
            };

            Label lblSdgDetay = new Label
            {
                Text = "SDG 12 (Sorumlu Tüketim ve Üretim): Bayat ekmeklerin değerlendirilmesi sağlanır.\n" +
                       "SDG 2 (Açlığa Son): Askıda ekmek paylaşımı ile dayanışma güçlenir.\n\n" +
                       "Yetki: " + _tuketici.YetkiBilgisi(),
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
            int aktifIlan = 0;
            foreach (EkmekIlani ilan in VeriDeposu.Ilanlar)
            {
                if (ilan.Adet > 0) aktifIlan++;
            }

            if (lblStatRezerveDeger != null) lblStatRezerveDeger.Text = _tuketici.ToplamRezervasyonSayisi.ToString();
            if (lblStatKurtarilanDeger != null) lblStatKurtarilanDeger.Text = VeriDeposu.KurtarilanEkmekSayisi.ToString();
            if (lblStatAktifIlanDeger != null) lblStatAktifIlanDeger.Text = aktifIlan.ToString();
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

        private void lblName_Click(object sender, EventArgs e) { }
    }
}
