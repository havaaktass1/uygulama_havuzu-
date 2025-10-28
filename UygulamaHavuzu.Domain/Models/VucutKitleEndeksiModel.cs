namespace UygulamaHavuzu.Domain.Models
{
    public class VucutKitleEndeksiModel
    {
        public float BoyCm { get; set; }
        public float KiloKg { get; set; }

        public float BKI => KiloKg / ((BoyCm / 100) * (BoyCm / 100));

        public string Sonuc
        {
            get
            {
                if (BKI < 18.5) return "Zayıf";
                if (BKI < 25) return "Normal";
                if (BKI < 30) return "Kilolu";
                return "Obez";
            }
        }
    }
}