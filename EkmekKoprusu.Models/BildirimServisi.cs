namespace EkmekKoprusu.Models
{
    public class BildirimServisi
    {
        public static string Gonder(IBildirim bildirimAlan, string mesaj)
        {
            return bildirimAlan.BildirimGonder(mesaj);
        }
    }
}
