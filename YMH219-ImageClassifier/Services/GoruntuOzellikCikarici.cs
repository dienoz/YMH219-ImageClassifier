using System;
using System.Drawing;
using System.IO;
using YMH219_ImageClassifier.Models;

namespace YMH219_ImageClassifier.Services
{
    public class GoruntuOzellikCikarici
    {
        private const int HedefGenislik = 32;
        private const int HedefYukseklik = 32;

        public bool DesteklenenGoruntuMu(string dosyaYolu)
        {
            string uzanti = Path.GetExtension(dosyaYolu).ToLowerInvariant();
            return uzanti == ".png"
                || uzanti == ".jpg"
                || uzanti == ".jpeg"
                || uzanti == ".bmp"
                || uzanti == ".gif";
        }

        public float[] OzellikCikar(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
            {
                throw new ModelHatasi("Görüntü dosyası bulunamadı: " + dosyaYolu);
            }

            if (!DesteklenenGoruntuMu(dosyaYolu))
            {
                throw new ModelHatasi("Desteklenmeyen dosya uzantısı. Lütfen PNG, JPG, BMP veya GIF seçin.");
            }

            try
            {
                using (Bitmap orijinal = new Bitmap(dosyaYolu))
                using (Bitmap kucuk = new Bitmap(HedefGenislik, HedefYukseklik))
                {
                    using (Graphics cizim = Graphics.FromImage(kucuk))
                    {
                        cizim.DrawImage(orijinal, 0, 0, HedefGenislik, HedefYukseklik);
                    }

                    float[] vektor = new float[HedefGenislik * HedefYukseklik];
                    int indeks = 0;

                    for (int y = 0; y < HedefYukseklik; y++)
                    {
                        for (int x = 0; x < HedefGenislik; x++)
                        {
                            Color piksel = kucuk.GetPixel(x, y);
                            float gri = (0.299f * piksel.R + 0.587f * piksel.G + 0.114f * piksel.B) / 255.0f;
                            vektor[indeks] = gri;
                            indeks++;
                        }
                    }

                    return vektor;
                }
            }
            catch (ModelHatasi)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ModelHatasi("Görüntü dosyası okunamadı veya bozuk: " + Path.GetFileName(dosyaYolu), ex);
            }
        }
    }
}
