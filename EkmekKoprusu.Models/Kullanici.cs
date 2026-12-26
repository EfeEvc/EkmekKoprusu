namespace EkmekKoprusu.Models
{
    public abstract class Kullanici
    {
        private int _id;
        private string _ad;
        private string _soyad;
        private string _kullaniciAdi;
        private string _sifre;
        private string _telefon;
        private string _rol;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Ad
        {
            get { return _ad; }
            set { _ad = value; }
        }

        public string Soyad
        {
            get { return _soyad; }
            set { _soyad = value; }
        }

        public string KullaniciAdi
        {
            get { return _kullaniciAdi; }
            set { _kullaniciAdi = value; }
        }

        public string Sifre
        {
            get { return _sifre; }
            set { _sifre = value; }
        }

        public string Telefon
        {
            get { return _telefon; }
            set { _telefon = value; }
        }

        public string Rol
        {
            get { return _rol; }
            set { _rol = value; }
        }

        public Kullanici(int id, string ad, string soyad, string kullaniciAdi, string sifre, string telefon, string rol)
        {
            _id = id;
            _ad = ad;
            _soyad = soyad;
            _kullaniciAdi = kullaniciAdi;
            _sifre = sifre;
            _telefon = telefon;
            _rol = rol;
        }

        public string TamAd()
        {
            return _ad + " " + _soyad;
        }

        public virtual string BilgiGetir()
        {
            return TamAd() + " (" + _rol + ")";
        }

        public abstract string YetkiBilgisi();
    }
}
