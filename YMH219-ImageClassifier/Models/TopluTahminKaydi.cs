namespace YMH219_ImageClassifier.Models
{
    public class TopluTahminKaydi
    {
        public string DosyaAdi { get; set; }
        public string TahminEdilenKategori { get; set; }
        public double GuvenYuzdesi { get; set; }

        public TopluTahminKaydi(string dosyaAdi, string tahminEdilenKategori, double guvenYuzdesi)
        {
            DosyaAdi = dosyaAdi;
            TahminEdilenKategori = tahminEdilenKategori;
            GuvenYuzdesi = guvenYuzdesi;
        }
    }
}
