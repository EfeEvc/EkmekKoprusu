using System;

namespace EkmekKoprusu.Models
{
    public class Rezervasyon
    {
        private static readonly Random _rastgele = new Random();
        private int _id;
        private int _ilanId;
        private string _tuketiciAdi;
        private string _firinAdi;
        private string _ekmekTuru;
        private string _dogrulamaKodu;
        private string _durum;
        private DateTime _tarih;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int IlanId
        {
            get { return _ilanId; }
            set { _ilanId = value; }
        }

        public string TuketiciAdi
        {
            get { return _tuketiciAdi; }
            set { _tuketiciAdi = value; }
        }

        public string FirinAdi
        {
            get { return _firinAdi; }
            set { _firinAdi = value; }
        }

        public string EkmekTuru
        {
            get { return _ekmekTuru; }
            set { _ekmekTuru = value; }
        }

        public string DogrulamaKodu
        {
            get { return _dogrulamaKodu; }
        }

        public string Durum
        {
            get { return _durum; }
        }

        public DateTime Tarih
        {
            get { return _tarih; }
        }

        public Rezervasyon(int id, int ilanId, string tuketiciAdi, string firinAdi = "", string ekmekTuru = "")
        {
            _id = id;
            _ilanId = ilanId;
            _tuketiciAdi = tuketiciAdi;
            _firinAdi = firinAdi;
            _ekmekTuru = ekmekTuru;
            _dogrulamaKodu = "EKM-" + _rastgele.Next(1000, 9999);
            _durum = "Bekliyor";
            _tarih = DateTime.Now;
        }

        public bool KoduDogrula(string kod)
        {
            if (!string.IsNullOrWhiteSpace(kod) && string.Equals(_dogrulamaKodu, kod.Trim(), StringComparison.OrdinalIgnoreCase) && _durum == "Bekliyor")
            {
                _durum = "Teslim Edildi";
                return true;
            }
            return false;
        }
    }
}
