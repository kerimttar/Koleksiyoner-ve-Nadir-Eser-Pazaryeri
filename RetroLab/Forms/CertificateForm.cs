using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RetroLab.Forms
{
    public class CertificateForm : Form
    {
        private readonly string _productTitle;
        private readonly string _certificateCode;
        private readonly string _originCountry;
        private readonly decimal? _estimatedValue;
        private readonly string _storeName;

        public CertificateForm(string productTitle, string certificateCode, string originCountry, decimal? estimatedValue, string storeName)
        {
            _productTitle = productTitle;
            _certificateCode = certificateCode;
            _originCountry = string.IsNullOrWhiteSpace(originCountry) ? "Belirtilmemiş" : originCountry;
            _estimatedValue = estimatedValue;
            _storeName = storeName;

            this.Text = "RetroLab - Dijital Orijinallik Sertifikası";
            this.Size = new Size(640, 460);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(248, 243, 232); // Antik parşömen rengi
            this.DoubleBuffered = true;

            Button btnClose = new Button
            {
                Text = "Belgeyi Kapat",
                Size = new Size(130, 34),
                Location = new Point((this.ClientSize.Width - 130) / 2, 372),
                BackColor = Color.FromArgb(62, 39, 35),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color gold = Color.FromArgb(184, 134, 11);
            Color darkBrown = Color.FromArgb(62, 39, 35);

            // Çift katlı antik sertifika çerçevesi
            using (Pen outerPen = new Pen(darkBrown, 3))
            using (Pen innerPen = new Pen(gold, 1.5f))
            {
                g.DrawRectangle(outerPen, 16, 16, ClientSize.Width - 32, ClientSize.Height - 32);
                g.DrawRectangle(innerPen, 24, 24, ClientSize.Width - 48, ClientSize.Height - 48);
            }

            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };

            // Başlıklar
            using (Font fHeader = new Font("Georgia", 18, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 10, FontStyle.Italic))
            using (Brush bBrown = new SolidBrush(darkBrown))
            using (Brush bGold = new SolidBrush(gold))
            {
                g.DrawString("RETROLAB EXPERTISE", fSub, bGold, new RectangleF(0, 38, ClientSize.Width, 24), center);
                g.DrawString("ORİJİNALLİK VE NADİR ESER SERTİFİKASI", fHeader, bBrown, new RectangleF(0, 64, ClientSize.Width, 36), center);
            }

            // Ayırıcı çizgi
            using (Pen linePen = new Pen(gold, 1.2f))
            {
                g.DrawLine(linePen, 70, 108, ClientSize.Width - 70, 108);
            }

            // Sertifika Detayları
            using (Font fLabel = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font fVal = new Font("Segoe UI", 10.5f, FontStyle.Regular))
            using (Font fCode = new Font("Consolas", 13, FontStyle.Bold))
            using (Brush bText = new SolidBrush(Color.FromArgb(45, 35, 30)))
            using (Brush bGold = new SolidBrush(gold))
            {
                int leftX = 65;
                int valX = 230;
                int y = 130;
                int step = 36;

                g.DrawString("Eser Adı:", fLabel, bText, leftX, y);
                g.DrawString(_productTitle, fVal, bText, valX, y);

                y += step;
                g.DrawString("Satıcı Mağaza:", fLabel, bText, leftX, y);
                g.DrawString(_storeName, fVal, bText, valX, y);

                y += step;
                g.DrawString("Menşei (Köken):", fLabel, bText, leftX, y);
                g.DrawString(_originCountry, fVal, bText, valX, y);

                y += step;
                g.DrawString("Eksper Değerlemesi:", fLabel, bText, leftX, y);
                string estText = _estimatedValue.HasValue && _estimatedValue.Value > 0
                    ? $"{_estimatedValue.Value:N2} ₺"
                    : "Koleksiyon Değeri Onaylı";
                g.DrawString(estText, fVal, bText, valX, y);

                y += step + 8;
                g.DrawString("Sertifika Kayıt No:", fLabel, bText, leftX, y + 3);
                g.DrawString(_certificateCode, fCode, bGold, valX, y);
            }

            // Alt Onay Mührü & Açıklama
            using (Font fNote = new Font("Segoe UI", 8.5f, FontStyle.Italic))
            using (Brush bGray = new SolidBrush(Color.FromArgb(100, 90, 80)))
            {
                g.DrawString(
                    "Bu eser RetroLab Nadir Eser Küratör Kurulu tarafından incelenmiş ve orijinalliği onaylanmıştır.",
                    fNote, bGray, new RectangleF(40, 325, ClientSize.Width - 80, 30), center);
            }
        }
    }
}