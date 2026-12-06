#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_ImageClassifier.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private FlowLayoutPanel pnlUstButonlar = null!;
        private Button btnGoruntuSec = null!;
        private Button btnKlasorTopluTahmin = null!;
        private Button btnModeliEgit = null!;
        private Button btnModelYukle = null!;
        private Button btnSonuclariKaydet = null!;

        private TableLayoutPanel tblAna = null!;
        private GroupBox grpGoruntu = null!;
        private TableLayoutPanel tblGoruntuIcerik = null!;
        private PictureBox picGoruntu = null!;
        private Label lblSecilenDosya = null!;

        private TableLayoutPanel tblSag = null!;
        private GroupBox grpTahmin = null!;
        private TableLayoutPanel tblTahminIcerik = null!;
        private Label lblTahminBaslik = null!;
        private Label lblTahminEtiketi = null!;
        private Label lblGuvenBaslik = null!;
        private Label lblGuvenSkoru = null!;

        private GroupBox grpSinifSkorlari = null!;
        private DataGridView dgvSinifSkorlari = null!;

        private GroupBox grpTopluSonuclar = null!;
        private DataGridView dgvTopluSonuclar = null!;

        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblDurum = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            pnlUstButonlar = new FlowLayoutPanel();
            btnGoruntuSec = new Button();
            btnKlasorTopluTahmin = new Button();
            btnModeliEgit = new Button();
            btnModelYukle = new Button();
            btnSonuclariKaydet = new Button();

            tblAna = new TableLayoutPanel();
            grpGoruntu = new GroupBox();
            tblGoruntuIcerik = new TableLayoutPanel();
            picGoruntu = new PictureBox();
            lblSecilenDosya = new Label();

            tblSag = new TableLayoutPanel();
            grpTahmin = new GroupBox();
            tblTahminIcerik = new TableLayoutPanel();
            lblTahminBaslik = new Label();
            lblTahminEtiketi = new Label();
            lblGuvenBaslik = new Label();
            lblGuvenSkoru = new Label();

            grpSinifSkorlari = new GroupBox();
            dgvSinifSkorlari = new DataGridView();

            grpTopluSonuclar = new GroupBox();
            dgvTopluSonuclar = new DataGridView();

            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();

            pnlUstButonlar.SuspendLayout();
            tblAna.SuspendLayout();
            grpGoruntu.SuspendLayout();
            tblGoruntuIcerik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
            tblSag.SuspendLayout();
            grpTahmin.SuspendLayout();
            tblTahminIcerik.SuspendLayout();
            grpSinifSkorlari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinifSkorlari).BeginInit();
            grpTopluSonuclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopluSonuclar).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // pnlUstButonlar
            pnlUstButonlar.Dock = DockStyle.Top;
            pnlUstButonlar.AutoSize = true;
            pnlUstButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlUstButonlar.WrapContents = true;
            pnlUstButonlar.Padding = new Padding(12, 10, 12, 10);
            pnlUstButonlar.BackColor = Color.FromArgb(245, 247, 250);
            pnlUstButonlar.Controls.Add(btnGoruntuSec);
            pnlUstButonlar.Controls.Add(btnKlasorTopluTahmin);
            pnlUstButonlar.Controls.Add(btnModeliEgit);
            pnlUstButonlar.Controls.Add(btnModelYukle);
            pnlUstButonlar.Controls.Add(btnSonuclariKaydet);

            ButonAyarla(btnGoruntuSec, "Görüntü Seç", BtnGoruntuSec_Click);
            ButonAyarla(btnKlasorTopluTahmin, "Klasör Toplu Tahmin", BtnKlasorTopluTahmin_Click);
            ButonAyarla(btnModeliEgit, "Modeli Eğit", BtnModeliEgit_Click);
            ButonAyarla(btnModelYukle, "Model Yükle (.zip)", BtnModelYukle_Click);
            ButonAyarla(btnSonuclariKaydet, "Sonuçları Kaydet", BtnSonuclariKaydet_Click);

            // tblAna
            tblAna.Dock = DockStyle.Fill;
            tblAna.ColumnCount = 2;
            tblAna.RowCount = 1;
            tblAna.Padding = new Padding(12, 8, 12, 10);
            tblAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tblAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tblAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblAna.Controls.Add(grpGoruntu, 0, 0);
            tblAna.Controls.Add(tblSag, 1, 0);

            // grpGoruntu
            grpGoruntu.Text = "Seçilen Görüntü";
            grpGoruntu.Dock = DockStyle.Fill;
            grpGoruntu.Padding = new Padding(10);
            grpGoruntu.Margin = new Padding(0, 0, 10, 0);
            grpGoruntu.Controls.Add(tblGoruntuIcerik);

            tblGoruntuIcerik.Dock = DockStyle.Fill;
            tblGoruntuIcerik.ColumnCount = 1;
            tblGoruntuIcerik.RowCount = 2;
            tblGoruntuIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblGoruntuIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblGoruntuIcerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblGoruntuIcerik.Controls.Add(picGoruntu, 0, 0);
            tblGoruntuIcerik.Controls.Add(lblSecilenDosya, 0, 1);

            picGoruntu.Dock = DockStyle.Fill;
            picGoruntu.BorderStyle = BorderStyle.FixedSingle;
            picGoruntu.BackColor = Color.White;
            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.Margin = new Padding(0, 0, 0, 8);

            lblSecilenDosya.Text = "Dosya seçilmedi.";
            lblSecilenDosya.Dock = DockStyle.Fill;
            lblSecilenDosya.AutoSize = true;
            lblSecilenDosya.AutoEllipsis = true;
            lblSecilenDosya.Padding = new Padding(2, 4, 2, 2);

            // tblSag
            tblSag.Dock = DockStyle.Fill;
            tblSag.ColumnCount = 1;
            tblSag.RowCount = 3;
            tblSag.Margin = new Padding(0);
            tblSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblSag.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            tblSag.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
            tblSag.Controls.Add(grpTahmin, 0, 0);
            tblSag.Controls.Add(grpSinifSkorlari, 0, 1);
            tblSag.Controls.Add(grpTopluSonuclar, 0, 2);

            // grpTahmin
            grpTahmin.Text = "Tahmin Sonucu";
            grpTahmin.Dock = DockStyle.Fill;
            grpTahmin.AutoSize = true;
            grpTahmin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpTahmin.Padding = new Padding(12, 8, 12, 10);
            grpTahmin.Margin = new Padding(0, 0, 0, 8);
            grpTahmin.Controls.Add(tblTahminIcerik);

            tblTahminIcerik.Dock = DockStyle.Fill;
            tblTahminIcerik.AutoSize = true;
            tblTahminIcerik.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblTahminIcerik.ColumnCount = 2;
            tblTahminIcerik.RowCount = 2;
            tblTahminIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblTahminIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTahminIcerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblTahminIcerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblTahminIcerik.Controls.Add(lblTahminBaslik, 0, 0);
            tblTahminIcerik.Controls.Add(lblTahminEtiketi, 1, 0);
            tblTahminIcerik.Controls.Add(lblGuvenBaslik, 0, 1);
            tblTahminIcerik.Controls.Add(lblGuvenSkoru, 1, 1);

            lblTahminBaslik.Text = "Tahmin Edilen Kategori:";
            lblTahminBaslik.AutoSize = true;
            lblTahminBaslik.Anchor = AnchorStyles.Left;
            lblTahminBaslik.Margin = new Padding(0, 4, 14, 6);

            lblTahminEtiketi.Text = "-";
            lblTahminEtiketi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTahminEtiketi.ForeColor = Color.FromArgb(20, 75, 140);
            lblTahminEtiketi.AutoSize = true;
            lblTahminEtiketi.Anchor = AnchorStyles.Left;
            lblTahminEtiketi.Margin = new Padding(0, 0, 0, 6);

            lblGuvenBaslik.Text = "Güven Skoru:";
            lblGuvenBaslik.AutoSize = true;
            lblGuvenBaslik.Anchor = AnchorStyles.Left;
            lblGuvenBaslik.Margin = new Padding(0, 2, 14, 2);

            lblGuvenSkoru.Text = "-";
            lblGuvenSkoru.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblGuvenSkoru.AutoSize = true;
            lblGuvenSkoru.Anchor = AnchorStyles.Left;
            lblGuvenSkoru.Margin = new Padding(0, 0, 0, 2);

            // grpSinifSkorlari
            grpSinifSkorlari.Text = "Tüm Sınıfların Güven Skorları";
            grpSinifSkorlari.Dock = DockStyle.Fill;
            grpSinifSkorlari.Padding = new Padding(10);
            grpSinifSkorlari.Margin = new Padding(0, 0, 0, 8);
            grpSinifSkorlari.Controls.Add(dgvSinifSkorlari);

            TabloAyarla(dgvSinifSkorlari);

            // grpTopluSonuclar
            grpTopluSonuclar.Text = "Toplu Tahmin Sonuçları";
            grpTopluSonuclar.Dock = DockStyle.Fill;
            grpTopluSonuclar.Padding = new Padding(10);
            grpTopluSonuclar.Margin = new Padding(0);
            grpTopluSonuclar.Controls.Add(dgvTopluSonuclar);

            TabloAyarla(dgvTopluSonuclar);
            dgvTopluSonuclar.CellClick += DgvTopluSonuclar_CellClick;

            // statusStrip
            statusStrip.Items.Add(lblDurum);
            lblDurum.Text = "Hazır";

            // MainForm
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 820);
            MinimumSize = new Size(1050, 680);
            Text = "YMH 219 - ML.NET Görüntü Sınıflandırma";
            Font = new Font("Segoe UI", 9.5F);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(tblAna);
            Controls.Add(pnlUstButonlar);
            Controls.Add(statusStrip);
            Load += MainForm_Load;

            pnlUstButonlar.ResumeLayout(false);
            pnlUstButonlar.PerformLayout();
            tblAna.ResumeLayout(false);
            grpGoruntu.ResumeLayout(false);
            tblGoruntuIcerik.ResumeLayout(false);
            tblGoruntuIcerik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
            tblSag.ResumeLayout(false);
            tblSag.PerformLayout();
            grpTahmin.ResumeLayout(false);
            grpTahmin.PerformLayout();
            tblTahminIcerik.ResumeLayout(false);
            tblTahminIcerik.PerformLayout();
            grpSinifSkorlari.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSinifSkorlari).EndInit();
            grpTopluSonuclar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopluSonuclar).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ButonAyarla(Button buton, string metin, System.EventHandler tiklamaOlayi)
        {
            buton.Text = metin;
            buton.AutoSize = true;
            buton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buton.Padding = new Padding(10, 5, 10, 5);
            buton.Margin = new Padding(0, 0, 6, 0);
            buton.UseVisualStyleBackColor = true;
            buton.Click += tiklamaOlayi;
        }

        private void TabloAyarla(DataGridView tablo)
        {
            tablo.Dock = DockStyle.Fill;
            tablo.AllowUserToAddRows = false;
            tablo.AllowUserToDeleteRows = false;
            tablo.ReadOnly = true;
            tablo.RowHeadersVisible = false;
            tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.BackgroundColor = Color.White;
        }
    }
}
