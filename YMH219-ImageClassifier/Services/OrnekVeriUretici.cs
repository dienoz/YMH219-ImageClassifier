using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace YMH219_ImageClassifier.Services
{
    public class OrnekVeriUretici
    {
        private readonly Random rastgele = new Random(42);

        public void VeriSetiniHazirla(string datasetKlasoru, string sampleKlasoru)
        {
            Directory.CreateDirectory(datasetKlasoru);
            Directory.CreateDirectory(sampleKlasoru);

            if (!KlasorlerdeGoruntuVarMi(datasetKlasoru))
            {
                string[] kategoriler = { "Daire", "Kare", "Ucgen" };
                for (int k = 0; k < kategoriler.Length; k++)
                {
                    string kategori = kategoriler[k];
                    string kategoriKlasoru = Path.Combine(datasetKlasoru, kategori);
                    Directory.CreateDirectory(kategoriKlasoru);

                    for (int i = 1; i <= 25; i++)
                    {
                        string dosyaAdi = kategori.ToLowerInvariant() + "_" + i.ToString("D2") + ".png";
                        string tamYol = Path.Combine(kategoriKlasoru, dosyaAdi);
                        SekilGoruntusuOlustur(kategori, tamYol);
                    }
                }
            }

            if (Directory.GetFiles(sampleKlasoru, "*.png").Length == 0)
            {
                SekilGoruntusuOlustur("Daire", Path.Combine(sampleKlasoru, "ornek_daire_1.png"));
                SekilGoruntusuOlustur("Daire", Path.Combine(sampleKlasoru, "ornek_daire_2.png"));
                SekilGoruntusuOlustur("Kare", Path.Combine(sampleKlasoru, "ornek_kare_1.png"));
                SekilGoruntusuOlustur("Kare", Path.Combine(sampleKlasoru, "ornek_kare_2.png"));
                SekilGoruntusuOlustur("Ucgen", Path.Combine(sampleKlasoru, "ornek_ucgen_1.png"));
                SekilGoruntusuOlustur("Ucgen", Path.Combine(sampleKlasoru, "ornek_ucgen_2.png"));
            }
        }

        private bool KlasorlerdeGoruntuVarMi(string datasetKlasoru)
        {
            string[] altKlasorler = Directory.GetDirectories(datasetKlasoru);
            if (altKlasorler.Length < 2)
            {
                return false;
            }

            int doluKlasorSayisi = 0;
            for (int i = 0; i < altKlasorler.Length; i++)
            {
                if (Directory.GetFiles(altKlasorler[i], "*.png").Length > 0)
                {
                    doluKlasorSayisi++;
                }
            }

            return doluKlasorSayisi >= 2;
        }

        private void SekilGoruntusuOlustur(string kategori, string dosyaYolu)
        {
            const int boyut = 128;
            int sekilBoyutu = rastgele.Next(66, 90);
            int x = (boyut - sekilBoyutu) / 2 + rastgele.Next(-8, 9);
            int y = (boyut - sekilBoyutu) / 2 + rastgele.Next(-8, 9);

            Color dolguRengi = Color.FromArgb(
                rastgele.Next(20, 120),
                rastgele.Next(20, 120),
                rastgele.Next(20, 140));

            using (Bitmap bmp = new Bitmap(boyut, boyut))
            using (Graphics g = Graphics.FromImage(bmp))
            using (Brush firca = new SolidBrush(dolguRengi))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                if (kategori == "Daire")
                {
                    g.FillEllipse(firca, x, y, sekilBoyutu, sekilBoyutu);
                }
                else if (kategori == "Kare")
                {
                    g.FillRectangle(firca, x, y, sekilBoyutu, sekilBoyutu);
                }
                else
                {
                    Point[] noktalar =
                    {
                        new Point(x + sekilBoyutu / 2, y),
                        new Point(x, y + sekilBoyutu),
                        new Point(x + sekilBoyutu, y + sekilBoyutu)
                    };
                    g.FillPolygon(firca, noktalar);
                }

                bmp.Save(dosyaYolu, ImageFormat.Png);
            }
        }
    }
}
