namespace EkmekKoprusu.Models
{
    public class Tuketici : Kullanici, IBildirim
    {
        private string _ilce;
        private int _toplamRezervasyonSayisi;

        public string Ilce
        {
            get { return _ilce; }
            set { _ilce = value; }
        }

        public int ToplamRezervasyonSayisi
        {
            get { return _toplamRezervasyonSayisi; }
        }

        public Tuketici(int id, string ad, string soyad, string kullaniciAdi, string sifre, string telefon, string ilce)
            : base(id, ad, soyad, kullaniciAdi, sifre, telefon, "Tuketici")
        {
            _ilce = ilce;
            _toplamRezervasyonSayisi = 0;
        }

        public void RezervasyonYap()
        {
            _toplamRezervasyonSayisi++;
        }

        public override string BilgiGetir()
        {
            return base.BilgiGetir() + " - İlçe: " + _ilce;
        }

        public override string YetkiBilgisi()
        {
            return "Askıda ve indirimli ekmek rezervasyonu yapma yetkisine sahiptir.";
        }

        public string BildirimGonder(string mesaj)
        {
            return "[Tüketici Bildirimi - " + TamAd() + "]: " + mesaj;
        }
    }
}
