namespace EkmekKoprusu.Models
{
    public enum IlanTuru
    {
        Askida,
        Bayat
    }

    public class EkmekIlani
    {
        private int _id;
        private string _ekmekTuru;
        private IlanTuru _ilanTuru;
        private int _baslangicAdet;
        private int _adet;
        private double _fiyat;
        private string _firinAdi;
        private string _konum;
        private string _durum;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string EkmekTuru
        {
            get { return _ekmekTuru; }
            set { _ekmekTuru = value; }
        }

        public IlanTuru IlanTuru
        {
            get { return _ilanTuru; }
            set { _ilanTuru = value; }
        }

        public int BaslangicAdet
        {
            get { return _baslangicAdet; }
        }

        public int Adet
        {
            get { return _adet; }
            set { _adet = value; }
        }

        public double Fiyat
        {
            get { return _fiyat; }
            set { _fiyat = value; }
        }

        public string FirinAdi
        {
            get { return _firinAdi; }
            set { _firinAdi = value; }
        }

        public string Konum
        {
            get { return _konum; }
            set { _konum = value; }
        }

        public string Durum
        {
            get { return _durum; }
            set { _durum = value; }
        }

        public EkmekIlani(int id, string ekmekTuru, IlanTuru ilanTuru, int adet, double fiyat, string firinAdi, string konum = "Merkez")
        {
            _id = id;
            _ekmekTuru = ekmekTuru;
            _ilanTuru = ilanTuru;
            _baslangicAdet = adet;
            _adet = adet;
            _fiyat = ilanTuru == IlanTuru.Askida ? 0 : fiyat;
            _firinAdi = firinAdi;
            _konum = konum;
            _durum = adet > 0 ? "Aktif" : "Kapandi";
        }

        public bool AdetDusur()
        {
            if (_adet > 0)
            {
                _adet--;
                if (_adet == 0)
                    _durum = "Kapandi";
                return true;
            }
            return false;
        }
    }
}
