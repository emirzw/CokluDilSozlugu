using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using GTranslate.Translators; // NuGet'ten indirdiğimiz kütüphane

namespace CokluDilSozlugu
{
    public partial class Form1 : Form
    {
        // --- NESNELER ---
        private ComboBox cmbSource, cmbTarget;
        private RichTextBox txtInput, txtOutput;
        private Button btnTranslate, btnSwitch, btnClear;
        private Label lblStatus;

        // --- ÇEVİRİ SERVİSİ ---
        // Google Translate servisini kullanmak için nesne oluşturuyoruz
        private readonly AggregateTranslator translator;

        // Dil Kodları Sözlüğü (Görünen Ad -> ISO Kodu)
        private Dictionary<string, string> languages = new Dictionary<string, string>
        {
            {"Türkçe", "tr"}, {"İngilizce", "en"}, {"Almanca", "de"},
            {"Fransızca", "fr"}, {"İspanyolca", "es"}, {"İtalyanca", "it"},
            {"Rusça", "ru"}, {"Japonca", "ja"}, {"Çince", "zh-CN"},
            {"Arapça", "ar"}
        };

        public Form1()
        {
            translator = new AggregateTranslator(); // Servisi başlat
            InitializeDesign();
        }

        private void InitializeDesign()
        {
            // Form Temel Ayarları
            this.Text = "Pro Translate AI - Online Çeviri";
            this.Size = new Size(950, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(28, 28, 30); // Deep Dark Tema
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header
            Label lblTitle = new Label
            {
                Text = "🌐 Global Translator",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 20)
            };
            this.Controls.Add(lblTitle);

            // Dil Seçimi
            string[] langList = new string[languages.Count];
            languages.Keys.CopyTo(langList, 0);

            cmbSource = CreateCombo(30, 80, langList);
            cmbSource.SelectedIndex = 0; // Türkçe

            btnSwitch = CreateButton("⇄", 240, 78, 50, 32, Color.FromArgb(60, 60, 60), (s, e) => SwitchLangs());

            cmbTarget = CreateCombo(310, 80, langList);
            cmbTarget.SelectedIndex = 1; // İngilizce

            // Metin Alanları
            txtInput = CreateRichBox(30, 140, 420, 250);
            txtInput.Text = "Merhaba, nasılsın?"; // Örnek metin

            txtOutput = CreateRichBox(480, 140, 420, 250);
            txtOutput.BackColor = Color.FromArgb(40, 40, 42); // Biraz daha koyu
            txtOutput.ReadOnly = true;

            // Durum Çubuğu (Yükleniyor vs. yazmak için)
            lblStatus = new Label
            {
                Text = "Hazır",
                ForeColor = Color.Gray,
                Location = new Point(30, 530),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Italic)
            };
            this.Controls.Add(lblStatus);

            // İşlem Butonları
            btnTranslate = CreateButton("ÇEVİRİ YAP", 30, 410, 420, 50, Color.FromArgb(0, 120, 215), async (s, e) => await TranslateAsync());
            btnTranslate.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            btnClear = CreateButton("Temizle", 480, 410, 150, 50, Color.IndianRed, (s, e) => { txtInput.Clear(); txtOutput.Clear(); lblStatus.Text = "Temizlendi."; });
        }

        // --- YARDIMCI METOTLAR ---

        private ComboBox CreateCombo(int x, int y, string[] items)
        {
            ComboBox cb = new ComboBox();
            cb.Location = new Point(x, y);
            cb.Size = new Size(190, 35);
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Font = new Font("Segoe UI", 11);
            cb.Items.AddRange(items);
            this.Controls.Add(cb);
            return cb;
        }

        private RichTextBox CreateRichBox(int x, int y, int w, int h)
        {
            RichTextBox rtb = new RichTextBox();
            rtb.Location = new Point(x, y);
            rtb.Size = new Size(w, h);
            rtb.BorderStyle = BorderStyle.None;
            rtb.BackColor = Color.FromArgb(50, 50, 55);
            rtb.ForeColor = Color.White;
            rtb.Font = new Font("Calibri", 14);
            rtb.Padding = new Padding(15);
            this.Controls.Add(rtb);
            return rtb;
        }

        private Button CreateButton(string text, int x, int y, int w, int h, Color bg, EventHandler clickEvent)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Click += clickEvent;
            this.Controls.Add(btn);
            return btn;
        }

        // --- MANTIK (LOGIC) ---

        private void SwitchLangs()
        {
            int temp = cmbSource.SelectedIndex;
            cmbSource.SelectedIndex = cmbTarget.SelectedIndex;
            cmbTarget.SelectedIndex = temp;

            // Eğer çeviri varsa metinleri de yer değiştir
            if (!string.IsNullOrWhiteSpace(txtOutput.Text))
            {
                string txtTemp = txtInput.Text;
                txtInput.Text = txtOutput.Text;
                txtOutput.Text = txtTemp;
            }
        }

        // ASYNC (Asenkron) Metot: Arayüz donmadan internetten veri çeker
        private async Task TranslateAsync()
        {
            string textToTranslate = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(textToTranslate))
            {
                MessageBox.Show("Lütfen çevrilecek bir metin girin.");
                return;
            }

            // Arayüzü "Meşgul" moduna al
            btnTranslate.Enabled = false;
            btnTranslate.Text = "Çevriliyor...";
            lblStatus.Text = "İnternet üzerinden çeviri yapılıyor...";
            lblStatus.ForeColor = Color.Yellow;

            try
            {
                // Seçilen dillerin ISO kodlarını al (Örn: "Türkçe" -> "tr")
                string srcCode = languages[cmbSource.SelectedItem.ToString()];
                string targetCode = languages[cmbTarget.SelectedItem.ToString()];

                // Kütüphaneyi kullanarak çeviri yap
                var result = await translator.TranslateAsync(textToTranslate, targetCode, srcCode);

                txtOutput.Text = result.Translation;
                lblStatus.Text = "İşlem Başarılı: " + result.Service; // Hangi servisi kullandıysa yazar (Google/Bing)
                lblStatus.ForeColor = Color.LimeGreen;
            }
            catch (Exception ex)
            {
                txtOutput.Text = "Hata oluştu!";
                MessageBox.Show("Bağlantı Hatası: " + ex.Message);
                lblStatus.Text = "Hata.";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                // İşlem bitince butonları eski haline getir
                btnTranslate.Enabled = true;
                btnTranslate.Text = "ÇEVİRİ YAP";
            }
        }
    }
}