namespace EkmekKoprusu.Models
{
    public class Firinci : Kullanici, IBildirim
    {
        private string _firinAdi;
        private string _adres;
        private int _toplamYayinlananIlan;

        public string FirinAdi
        {
            get { return _firinAdi; }
            set { _firinAdi = value; }
        }

        public string Adres
        {
            get { return _adres; }
            set { _adres = value; }
        }

        public int ToplamYayinlananIlan
        {
            get { return _toplamYayinlananIlan; }
        }

        public Firinci(int id, string ad, string soyad, string kullaniciAdi, string sifre, string telefon, string firinAdi, string adres)
            : base(id, ad, soyad, kullaniciAdi, sifre, telefon, "Firinci")
        {
            _firinAdi = firinAdi;
            _adres = adres;
            _toplamYayinlananIlan = 0;
        }

        public void IlanYayinla()
        {
            _toplamYayinlananIlan++;
        }

        public override string BilgiGetir()
        {
            return base.BilgiGetir() + " - Fırın: " + _firinAdi;
        }

        public override string YetkiBilgisi()
        {
            return "İlan ekleme ve teslimat onaylama yetkisine sahiptir.";
        }

        public string BildirimGonder(string mesaj)
        {
            return "[Fırıncı Bildirimi - " + _firinAdi + "]: " + mesaj;
        }
    }
}
