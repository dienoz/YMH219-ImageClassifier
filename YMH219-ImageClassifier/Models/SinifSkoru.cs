namespace YMH219_ImageClassifier.Models
{
    public class SinifSkoru
    {
        public string Kategori { get; set; }
        public double GuvenYuzdesi { get; set; }

        public SinifSkoru(string kategori, double guvenYuzdesi)
        {
            Kategori = kategori;
            GuvenYuzdesi = guvenYuzdesi;
        }
    }
}
