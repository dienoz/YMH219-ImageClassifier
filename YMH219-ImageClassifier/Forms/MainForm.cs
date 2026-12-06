using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using YMH219_ImageClassifier.Models;
using YMH219_ImageClassifier.Services;

namespace YMH219_ImageClassifier.Forms
{
    public partial class MainForm : Form
    {
        private readonly GoruntuSiniflandiriciServisi siniflandirici;
        private readonly GoruntuOzellikCikarici ozellikCikarici;
        private readonly OrnekVeriUretici veriUretici;

        private readonly string datasetKlasoru;
        private readonly string sampleKlasoru;
        private readonly string varsayilanModelYolu;

        private readonly List<TopluTahminKaydi> sonTopluSonuclar;
        private readonly List<string> sonTopluDosyaYollari;
        private string? sonTahminEdilenDosya;
        private string? sonTahminEtiketi;
        private double sonTahminGuveni;
        private List<SinifSkoru> sonSinifSkorlari;

        public MainForm()
        {
            InitializeComponent();

            siniflandirici = new GoruntuSiniflandiriciServisi();
            ozellikCikarici = new GoruntuOzellikCikarici();
            veriUretici = new OrnekVeriUretici();

            string uygulamaDizini = AppDomain.CurrentDomain.BaseDirectory;
            datasetKlasoru = Path.Combine(uygulamaDizini, "Dataset");
            sampleKlasoru = Path.Combine(uygulamaDizini, "SampleImages");
            varsayilanModelYolu = Path.Combine(uygulamaDizini, "model.zip");

            sonTopluSonuclar = new List<TopluTahminKaydi>();
            sonTopluDosyaYollari = new List<string>();
            sonSinifSkorlari = new List<SinifSkoru>();

            TabloSutunlariniHazirla();
        }

        private void TabloSutunlariniHazirla()
        {
            dgvSinifSkorlari.Columns.Clear();
            dgvSinifSkorlari.Columns.Add("colKategori", "Kategori");
            dgvSinifSkorlari.Columns.Add("colGuven", "Güven (%)");

            dgvTopluSonuclar.Columns.Clear();
            dgvTopluSonuclar.Columns.Add("colDosya", "Dosya Adı");
            dgvTopluSonuclar.Columns.Add("colTahmin", "Tahmin");
            dgvTopluSonuclar.Columns.Add("colYuzde", "Güven (%)");
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                veriUretici.VeriSetiniHazirla(datasetKlasoru, sampleKlasoru);

                if (File.Exists(varsayilanModelYolu))
                {
                    siniflandirici.ModeliYukle(varsayilanModelYolu);
                    DurumGuncelle("Hazır model yüklendi. Kategori sayısı: " + siniflandirici.SinifSayisi);
                }
                else
                {
                    siniflandirici.ModeliEgit(datasetKlasoru, varsayilanModelYolu);
                    DurumGuncelle("Örnek veri seti ile model eğitildi. Kategori sayısı: " + siniflandirici.SinifSayisi);
                }
            }
            catch (ModelHatasi ex)
            {
                DurumGuncelle("Başlangıç uyarısı: " + ex.Message);
                MessageBox.Show(ex.Message, "Model Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                DurumGuncelle("Başlangıçta beklenmeyen hata oluştu.");
                MessageBox.Show("Başlangıç hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGoruntuSec_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Sınıflandırılacak Görüntüyü Seçin";
                dialog.Filter = "Resim Dosyaları|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Tüm Dosyalar|*.*";
                if (Directory.Exists(sampleKlasoru))
                {
                    dialog.InitialDirectory = sampleKlasoru;
                }

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                TekGoruntuTahminEt(dialog.FileName);
            }
        }

        private void BtnKlasorTopluTahmin_Click(object? sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Toplu tahmin yapılacak görüntü klasörünü seçin";
                if (Directory.Exists(sampleKlasoru))
                {
                    dialog.SelectedPath = sampleKlasoru;
                }

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string[] dosyalar = Directory.GetFiles(dialog.SelectedPath);
                    sonTopluSonuclar.Clear();
                    sonTopluDosyaYollari.Clear();
                    dgvTopluSonuclar.Rows.Clear();

                    int basariliSayisi = 0;
                    for (int i = 0; i < dosyalar.Length; i++)
                    {
                        string dosya = dosyalar[i];
                        if (!ozellikCikarici.DesteklenenGoruntuMu(dosya))
                        {
                            continue;
                        }

                        string etiket = siniflandirici.TahminEt(dosya, out double guven, out _);
                        string dosyaAdi = Path.GetFileName(dosya);

                        sonTopluSonuclar.Add(new TopluTahminKaydi(dosyaAdi, etiket, guven));
                        sonTopluDosyaYollari.Add(dosya);
                        dgvTopluSonuclar.Rows.Add(dosyaAdi, etiket, "%" + guven.ToString("0.00"));
                        basariliSayisi++;
                    }

                    if (basariliSayisi == 0)
                    {
                        MessageBox.Show("Seçilen klasörde desteklenen görüntü dosyası bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DurumGuncelle("Klasörde uygun görüntü bulunamadı.");
                        return;
                    }

                    TekGoruntuTahminEt(sonTopluDosyaYollari[0]);
                    DurumGuncelle("Toplu tahmin tamamlandı. İşlenen görüntü sayısı: " + basariliSayisi);
                }
                catch (ModelHatasi ex)
                {
                    MessageBox.Show(ex.Message, "Tahmin Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DurumGuncelle("Toplu tahmin başarısız: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Toplu tahmin sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DurumGuncelle("Toplu tahmin hatası.");
                }
            }
        }

        private void BtnModeliEgit_Click(object? sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Alt klasörleri kategori adı olan eğitim veri seti klasörünü seçin";
                if (Directory.Exists(datasetKlasoru))
                {
                    dialog.SelectedPath = datasetKlasoru;
                }

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    DurumGuncelle("Model eğitiliyor, lütfen bekleyin...");
                    Application.DoEvents();

                    siniflandirici.ModeliEgit(dialog.SelectedPath, varsayilanModelYolu);
                    DurumGuncelle("Model başarıyla eğitildi ve kaydedildi. Kategori sayısı: " + siniflandirici.SinifSayisi);
                    MessageBox.Show("Model eğitimi tamamlandı!\nEğitilen kategori sayısı: " + siniflandirici.SinifSayisi,
                        "Eğitim Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (ModelHatasi ex)
                {
                    DurumGuncelle("Eğitim hatası: " + ex.Message);
                    MessageBox.Show(ex.Message, "Eğitim Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    DurumGuncelle("Model eğitimi başarısız oldu.");
                    MessageBox.Show("Beklenmeyen eğitim hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnModelYukle_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "ML.NET Model Dosyası Seçin";
                dialog.Filter = "ML.NET Model Dosyası|*.zip|Tüm Dosyalar|*.*";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    siniflandirici.ModeliYukle(dialog.FileName);
                    DurumGuncelle("Model yüklendi: " + Path.GetFileName(dialog.FileName));
                    MessageBox.Show("Model başarıyla yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (ModelHatasi ex)
                {
                    DurumGuncelle("Model yüklenemedi: " + ex.Message);
                    MessageBox.Show(ex.Message, "Model Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    DurumGuncelle("Model yükleme hatası.");
                    MessageBox.Show("Model yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnSonuclariKaydet_Click(object? sender, EventArgs e)
        {
            if (sonTopluSonuclar.Count == 0 && string.IsNullOrEmpty(sonTahminEdilenDosya))
            {
                MessageBox.Show("Kaydedilecek bir tahmin sonucu bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Tahmin Sonuçlarını Kaydet";
                dialog.Filter = "CSV Dosyası|*.csv|Metin Dosyası|*.txt";
                dialog.FileName = "tahmin_sonuclari.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    StringBuilder icerik = new StringBuilder();
                    if (sonTopluSonuclar.Count > 0)
                    {
                        icerik.AppendLine("DosyaAdi;TahminEdilenKategori;GuvenYuzdesi");
                        for (int i = 0; i < sonTopluSonuclar.Count; i++)
                        {
                            TopluTahminKaydi kayit = sonTopluSonuclar[i];
                            icerik.AppendLine(kayit.DosyaAdi + ";" + kayit.TahminEdilenKategori + ";" + kayit.GuvenYuzdesi.ToString("0.00"));
                        }
                    }
                    else
                    {
                        icerik.AppendLine("DosyaAdi;TahminEdilenKategori;GuvenYuzdesi");
                        icerik.AppendLine(Path.GetFileName(sonTahminEdilenDosya) + ";" + sonTahminEtiketi + ";" + sonTahminGuveni.ToString("0.00"));
                        icerik.AppendLine();
                        icerik.AppendLine("Kategori;GuvenYuzdesi");
                        for (int i = 0; i < sonSinifSkorlari.Count; i++)
                        {
                            icerik.AppendLine(sonSinifSkorlari[i].Kategori + ";" + sonSinifSkorlari[i].GuvenYuzdesi.ToString("0.00"));
                        }
                    }

                    File.WriteAllText(dialog.FileName, icerik.ToString(), Encoding.UTF8);
                    DurumGuncelle("Sonuçlar kaydedildi: " + Path.GetFileName(dialog.FileName));
                    MessageBox.Show("Sonuçlar başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilirken hata oluştu: " + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvTopluSonuclar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < sonTopluDosyaYollari.Count)
            {
                TekGoruntuTahminEt(sonTopluDosyaYollari[e.RowIndex]);
            }
        }

        private void TekGoruntuTahminEt(string dosyaYolu)
        {
            try
            {
                string tahmin = siniflandirici.TahminEt(dosyaYolu, out double guven, out List<SinifSkoru> tumSkorlar);

                GoruntuyuGoster(dosyaYolu);

                lblSecilenDosya.Text = Path.GetFileName(dosyaYolu);
                lblTahminEtiketi.Text = tahmin;
                lblGuvenSkoru.Text = "%" + guven.ToString("0.00");

                dgvSinifSkorlari.Rows.Clear();
                for (int i = 0; i < tumSkorlar.Count; i++)
                {
                    dgvSinifSkorlari.Rows.Add(tumSkorlar[i].Kategori, "%" + tumSkorlar[i].GuvenYuzdesi.ToString("0.00"));
                }

                sonTahminEdilenDosya = dosyaYolu;
                sonTahminEtiketi = tahmin;
                sonTahminGuveni = guven;
                sonSinifSkorlari = tumSkorlar;

                DurumGuncelle("Tahmin tamamlandı: " + tahmin + " (%" + guven.ToString("0.00") + ")");
            }
            catch (ModelHatasi ex)
            {
                MessageBox.Show(ex.Message, "Tahmin Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumGuncelle("Tahmin uyarısı: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görüntü işlenirken beklenmeyen hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumGuncelle("Görüntü işleme hatası.");
            }
        }

        private void GoruntuyuGoster(string dosyaYolu)
        {
            using (Bitmap gecici = new Bitmap(dosyaYolu))
            {
                Image? eski = picGoruntu.Image;
                picGoruntu.Image = new Bitmap(gecici);
                eski?.Dispose();
            }
        }

        private void DurumGuncelle(string mesaj)
        {
            lblDurum.Text = mesaj;
        }
    }
}
