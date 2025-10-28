namespace UygulamaHavuzu.Domain.Entities
{
    public class HavaDurumuModel
    {
        public string SehirAdi { get; set; }
        public string UlkeKodu { get; set; }
        public double Sicaklik { get; set; }
        public string Aciklama { get; set; }
        public double RuzgarHizi { get; set; }
        public int Nem { get; set; }
        public string IkonKodu { get; set; }
        public DateTime Gundogumu { get; set; }
        public string GundogumuFormatli => Gundogumu.ToString("HH:mm:ss");
        public string IkonURL => $"https://openweathermap.org/img/wn/{IkonKodu}@2x.png";
    }
}
