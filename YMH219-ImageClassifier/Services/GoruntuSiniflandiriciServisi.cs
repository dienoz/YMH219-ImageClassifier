using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.ML;
using Microsoft.ML.Data;
using YMH219_ImageClassifier.Models;

namespace YMH219_ImageClassifier.Services
{
    public class GoruntuSiniflandiriciServisi
    {
        private readonly MLContext mlContext;
        private readonly GoruntuOzellikCikarici ozellikCikarici;
        private ITransformer? aktifModel;
        private PredictionEngine<GoruntuVerisi, TahminSonucu>? tahminMotoru;
        private List<string> sinifEtiketleri;

        public GoruntuSiniflandiriciServisi()
        {
            mlContext = new MLContext(seed: 1);
            ozellikCikarici = new GoruntuOzellikCikarici();
            sinifEtiketleri = new List<string>();
        }

        public bool ModelHazirMi
        {
            get { return tahminMotoru != null; }
        }

        public int SinifSayisi
        {
            get { return sinifEtiketleri.Count; }
        }

        public List<string> SinifEtiketleriniGetir()
        {
            return new List<string>(sinifEtiketleri);
        }

        public void ModeliEgit(string datasetKlasoru, string modelYolu)
        {
            if (string.IsNullOrWhiteSpace(datasetKlasoru) || !Directory.Exists(datasetKlasoru))
            {
                throw new ModelHatasi("Eğitim veri seti klasörü bulunamadı: " + datasetKlasoru);
            }

            List<GoruntuVerisi> egitimListesi = new List<GoruntuVerisi>();
            List<string> bulunanKategoriler = new List<string>();

            string[] altKlasorler = Directory.GetDirectories(datasetKlasoru);
            for (int i = 0; i < altKlasorler.Length; i++)
            {
                string kategoriKlasoru = altKlasorler[i];
                string kategoriAdi = Path.GetFileName(kategoriKlasoru);
                string[] dosyalar = Directory.GetFiles(kategoriKlasoru);
                int gecerliGoruntuSayisi = 0;

                for (int j = 0; j < dosyalar.Length; j++)
                {
                    string dosya = dosyalar[j];
                    if (!ozellikCikarici.DesteklenenGoruntuMu(dosya))
                    {
                        continue;
                    }

                    GoruntuVerisi veri = new GoruntuVerisi();
                    veri.Etiket = kategoriAdi;
                    veri.Ozellikler = ozellikCikarici.OzellikCikar(dosya);
                    egitimListesi.Add(veri);
                    gecerliGoruntuSayisi++;
                }

                if (gecerliGoruntuSayisi > 0)
                {
                    bulunanKategoriler.Add(kategoriAdi);
                }
            }

            if (bulunanKategoriler.Count < 2)
            {
                throw new ModelHatasi("Model eğitimi için en az 2 farklı kategori klasörü ve geçerli görüntüler gereklidir.");
            }

            try
            {
                IDataView veriGorunumu = mlContext.Data.LoadFromEnumerable(egitimListesi);

                var islemHatti = mlContext.Transforms.Conversion.MapValueToKey(
                        outputColumnName: "Label",
                        inputColumnName: nameof(GoruntuVerisi.Etiket))
                    .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(
                        labelColumnName: "Label",
                        featureColumnName: nameof(GoruntuVerisi.Ozellikler)))
                    .Append(mlContext.Transforms.Conversion.MapKeyToValue(
                        outputColumnName: "PredictedLabel"));

                aktifModel = islemHatti.Fit(veriGorunumu);

                string? modelKlasoru = Path.GetDirectoryName(modelYolu);
                if (!string.IsNullOrEmpty(modelKlasoru))
                {
                    Directory.CreateDirectory(modelKlasoru);
                }

                mlContext.Model.Save(aktifModel, veriGorunumu.Schema, modelYolu);

                tahminMotoru?.Dispose();
                tahminMotoru = mlContext.Model.CreatePredictionEngine<GoruntuVerisi, TahminSonucu>(aktifModel);
                sinifEtiketleri = EtiketleriOku(tahminMotoru.OutputSchema);
            }
            catch (ModelHatasi)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ModelHatasi("Model eğitilirken bir hata oluştu.", ex);
            }
        }

        public void ModeliYukle(string modelYolu)
        {
            if (string.IsNullOrWhiteSpace(modelYolu) || !File.Exists(modelYolu))
            {
                throw new ModelHatasi("Model dosyası bulunamadı: " + modelYolu);
            }

            try
            {
                ITransformer yuklenenModel = mlContext.Model.Load(modelYolu, out DataViewSchema _);
                PredictionEngine<GoruntuVerisi, TahminSonucu> yeniMotor =
                    mlContext.Model.CreatePredictionEngine<GoruntuVerisi, TahminSonucu>(yuklenenModel);

                tahminMotoru?.Dispose();
                aktifModel = yuklenenModel;
                tahminMotoru = yeniMotor;
                sinifEtiketleri = EtiketleriOku(tahminMotoru.OutputSchema);
            }
            catch (Exception ex)
            {
                throw new ModelHatasi("Model dosyası yüklenemedi veya geçersiz: " + Path.GetFileName(modelYolu), ex);
            }
        }

        public string TahminEt(string goruntuYolu, out double enYuksekGuven, out List<SinifSkoru> tumSkorlar)
        {
            if (tahminMotoru == null)
            {
                throw new ModelHatasi("Tahmin yapmadan önce bir model eğitmeli veya yüklemelisiniz.");
            }

            float[] vektor = ozellikCikarici.OzellikCikar(goruntuYolu);

            GoruntuVerisi girdi = new GoruntuVerisi();
            girdi.Ozellikler = vektor;

            TahminSonucu sonuc = tahminMotoru.Predict(girdi);

            tumSkorlar = new List<SinifSkoru>();
            for (int i = 0; i < sonuc.Skorlar.Length; i++)
            {
                string kategori = i < sinifEtiketleri.Count
                    ? sinifEtiketleri[i]
                    : "Kategori " + (i + 1);

                double yuzde = Math.Round(sonuc.Skorlar[i] * 100.0, 2);
                if (yuzde < 0.0)
                {
                    yuzde = 0.0;
                }
                else if (yuzde > 100.0)
                {
                    yuzde = 100.0;
                }

                tumSkorlar.Add(new SinifSkoru(kategori, yuzde));
            }

            SkorlariSirala(tumSkorlar);

            enYuksekGuven = tumSkorlar.Count > 0 ? tumSkorlar[0].GuvenYuzdesi : 0.0;
            return sonuc.TahminEdilenEtiket;
        }

        private List<string> EtiketleriOku(DataViewSchema sema)
        {
            List<string> etiketler = new List<string>();
            VBuffer<ReadOnlyMemory<char>> degerler = default;

            DataViewSchema.Column? skorSutunu = sema.GetColumnOrNull("Score");
            if (skorSutunu.HasValue && skorSutunu.Value.HasSlotNames())
            {
                skorSutunu.Value.GetSlotNames(ref degerler);
            }
            else
            {
                DataViewSchema.Column? etiketSutunu = sema.GetColumnOrNull("Label");
                if (etiketSutunu.HasValue && etiketSutunu.Value.HasKeyValues())
                {
                    etiketSutunu.Value.GetKeyValues(ref degerler);
                }
            }

            foreach (ReadOnlyMemory<char> parca in degerler.DenseValues())
            {
                etiketler.Add(parca.ToString());
            }

            return etiketler;
        }

        private void SkorlariSirala(List<SinifSkoru> skorlar)
        {
            for (int i = 0; i < skorlar.Count - 1; i++)
            {
                for (int j = i + 1; j < skorlar.Count; j++)
                {
                    if (skorlar[j].GuvenYuzdesi > skorlar[i].GuvenYuzdesi)
                    {
                        SinifSkoru gecici = skorlar[i];
                        skorlar[i] = skorlar[j];
                        skorlar[j] = gecici;
                    }
                }
            }
        }
    }
}
