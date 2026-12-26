using System.Collections.Generic;

namespace EkmekKoprusu.Models
{
    public static class VeriDeposu
    {
        public static List<EkmekIlani> Ilanlar { get; } = new List<EkmekIlani>
        {
            new EkmekIlani(1, "Somun Ekmek", IlanTuru.Askida, 12, 0, "Evciler Halk Ekmek", "Toptancılar Sitesi (58m)"),
            new EkmekIlani(2, "Tam Buğday", IlanTuru.Askida, 8, 0, "Meydan Ekmek", "Ata Sanayi (650m)"),
            new EkmekIlani(3, "Bayat Somun", IlanTuru.Bayat, 25, 15.00, "Gül Unlu Mamül.", "Kümbet (1.1km)"),
            new EkmekIlani(4, "Simit ve Poğaça", IlanTuru.Bayat, 15, 10.00, "Altın Başak Fırını", "İstasyon Caddesi (3km)")
        };

        public static List<Rezervasyon> Rezervasyonlar { get; } = new List<Rezervasyon>();

        public static int KurtarilanEkmekSayisi { get; set; } = 34;

        public static EkmekIlani IlanEkle(string ekmekTuru, IlanTuru ilanTuru, int adet, double fiyat, string firinAdi, string konum)
        {
            int yeniId = Ilanlar.Count + 1;
            EkmekIlani yeniIlan = new EkmekIlani(yeniId, ekmekTuru, ilanTuru, adet, fiyat, firinAdi, konum);
            Ilanlar.Insert(0, yeniIlan);
            return yeniIlan;
        }

        public static Rezervasyon? RezervasyonOlustur(EkmekIlani ilan, Tuketici tuketici)
        {
            if (!ilan.AdetDusur())
                return null;

            tuketici.RezervasyonYap();
            Rezervasyon rezervasyon = new Rezervasyon(Rezervasyonlar.Count + 1, ilan.Id, tuketici.TamAd(), ilan.FirinAdi, ilan.EkmekTuru);
            Rezervasyonlar.Add(rezervasyon);
            return rezervasyon;
        }

        public static Rezervasyon? TeslimOnayla(string kod)
        {
            foreach (Rezervasyon r in Rezervasyonlar)
            {
                if (r.KoduDogrula(kod))
                {
                    KurtarilanEkmekSayisi++;
                    return r;
                }
            }
            return null;
        }
    }
}
