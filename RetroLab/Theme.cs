using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace RetroLab
{
    /// <summary>
    /// RAPOR BÖLÜM 3: Tasarım dili. Renk paleti ve tüm formlara tek noktadan uygulanan tema.
    /// Kullanım: formun yapıcısında InitializeComponent() sonrasında Theme.Apply(this);
    /// Koddan elle renk verilmiş (UseVisualStyleBackColor = false) butonlara dokunulmaz.
    /// </summary>
    public static class Theme
    {
        // --- Palet (rapor 3.2) ---
        public static readonly Color Bakir = ColorTranslator.FromHtml("#8A4B1F");      // marka, birincil buton
        public static readonly Color BakirKoyu = ColorTranslator.FromHtml("#6F3B17");  // birincil buton üzerine gelince
        public static readonly Color BakirAcik = ColorTranslator.FromHtml("#F3E6DA");  // seçili satır, ikincil hover
        public static readonly Color Petrol = ColorTranslator.FromHtml("#1F5F5B");     // ikincil, canlı müzayede
        public static readonly Color Murekkep = ColorTranslator.FromHtml("#1F2933");   // ana metin
        public static readonly Color Kursun = ColorTranslator.FromHtml("#5F6B76");     // ikincil metin
        public static readonly Color Krem = ColorTranslator.FromHtml("#F6F1EA");       // sayfa zemini
        public static readonly Color Parsomen = ColorTranslator.FromHtml("#D9D2C7");   // kenarlık, ayırıcı
        public static readonly Color Altin = ColorTranslator.FromHtml("#A67C00");      // yalnızca nadir eser yıldızı/rozet
        public static readonly Color Basari = ColorTranslator.FromHtml("#2E7D32");
        public static readonly Color Uyari = ColorTranslator.FromHtml("#9A5B00");
        public static readonly Color UyariAcik = ColorTranslator.FromHtml("#FCE8B2");
        public static readonly Color Hata = ColorTranslator.FromHtml("#B3261E");
        public static readonly Color HataAcik = ColorTranslator.FromHtml("#FBE9E7");
        public static readonly Color Bilgi = ColorTranslator.FromHtml("#1F5F8B");

        private static readonly Color SatirAlternatif = ColorTranslator.FromHtml("#FBF8F4");
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        private static readonly string[] DangerWords =
        {
            "reddet", "sil", "iptal et", "askıya", "men et", "kaldır", "yetkiyi geri", "teminat kes"
        };

        private static readonly string[] SecondaryWords =
        {
            "vazgeç", "iptal", "kapat", "geri", "yenile", "çıkış", "gözat", "seç", "yükle",
            "ziyaretçi", "gez", "temizle", "filtre", "incele", "göster", "detay", "belge",
            "görsel", "satıcıya sor", "mesaj", "şikayet", "sertifika"
        };

        /// <summary>Kontrole ve altındaki tüm kontrollere temayı uygular; sonradan eklenenlere de uygular.</summary>
        public static void Apply(Control root)
        {
            if (root == null) return;
            StyleControl(root);
            foreach (Control child in root.Controls)
                Apply(child);

            root.ControlAdded -= OnControlAdded;
            root.ControlAdded += OnControlAdded;
        }

        private static void OnControlAdded(object sender, ControlEventArgs e)
        {
            Apply(e.Control);
        }

        private static void StyleControl(Control c)
        {
            Form f = c as Form;
            if (f != null)
            {
                if (f.BackColor == SystemColors.Control) f.BackColor = Krem;
                if (f.ForeColor == SystemColors.ControlText) f.ForeColor = Murekkep;
                return;
            }

            Button b = c as Button;
            if (b != null)
            {
                if (b.UseVisualStyleBackColor) StyleButton(b);
                return;
            }

            TabPage tp = c as TabPage;
            if (tp != null)
            {
                if (tp.UseVisualStyleBackColor)
                {
                    tp.UseVisualStyleBackColor = false;
                    tp.BackColor = Krem;
                }
                return;
            }

            DataGridView g = c as DataGridView;
            if (g != null)
            {
                StyleGrid(g);
                return;
            }

            TextBox tb = c as TextBox;
            if (tb != null)
            {
                tb.BorderStyle = BorderStyle.FixedSingle;
                return;
            }

            LinkLabel ll = c as LinkLabel;
            if (ll != null)
            {
                ll.LinkColor = Bakir;
                ll.ActiveLinkColor = Petrol;
                ll.VisitedLinkColor = Bakir;
                return;
            }

            Label l = c as Label;
            if (l != null)
            {
                string n = l.Name ?? "";
                if (n.StartsWith("lblTitle", StringComparison.Ordinal))
                {
                    l.ForeColor = Bakir;
                    l.Font = new Font("Georgia", l.Font.Size, FontStyle.Bold);
                }
                else if (n.IndexOf("Warning", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         n.IndexOf("Error", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    l.ForeColor = Hata;
                }
            }
        }

        // 0 = birincil (dolu bakır), 1 = ikincil (çerçeveli), 2 = tehlikeli (kırmızı çerçeve)
        private static int Classify(string text)
        {
            string t = (text ?? "").ToLower(Tr).Trim();
            if (t == "ret") return 2;
            foreach (string d in DangerWords)
                if (t.Contains(d)) return 2;
            foreach (string s in SecondaryWords)
                if (t.Contains(s)) return 1;
            return 0;
        }

        private static void StyleButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 1;

            if (!b.Enabled)
            {
                b.BackColor = Parsomen;
                b.ForeColor = Kursun;
                b.FlatAppearance.BorderColor = Parsomen;
                b.FlatAppearance.MouseOverBackColor = Parsomen;
                b.FlatAppearance.MouseDownBackColor = Parsomen;
                b.Cursor = Cursors.Default;
            }
            else
            {
                switch (Classify(b.Text))
                {
                    case 1:
                        b.BackColor = Color.White;
                        b.ForeColor = Bakir;
                        b.FlatAppearance.BorderColor = Bakir;
                        b.FlatAppearance.MouseOverBackColor = BakirAcik;
                        b.FlatAppearance.MouseDownBackColor = Parsomen;
                        break;
                    case 2:
                        b.BackColor = Color.White;
                        b.ForeColor = Hata;
                        b.FlatAppearance.BorderColor = Hata;
                        b.FlatAppearance.MouseOverBackColor = HataAcik;
                        b.FlatAppearance.MouseDownBackColor = HataAcik;
                        break;
                    default:
                        b.BackColor = Bakir;
                        b.ForeColor = Color.White;
                        b.FlatAppearance.BorderColor = Bakir;
                        b.FlatAppearance.MouseOverBackColor = BakirKoyu;
                        b.FlatAppearance.MouseDownBackColor = BakirKoyu;
                        break;
                }
            }

            b.EnabledChanged -= OnButtonEnabledChanged;
            b.EnabledChanged += OnButtonEnabledChanged;
        }

        // Buton açılıp kapanınca (pasif/aktif) görünümü tazele; elle renk verilmiş butonlara dokunma.
        private static void OnButtonEnabledChanged(object sender, EventArgs e)
        {
            Button b = sender as Button;
            if (b == null) return;
            Color bg = b.BackColor;
            if (bg == Bakir || bg == Parsomen || bg == Color.White || bg == HataAcik)
                StyleButton(b);
        }

        private static void StyleGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Color.White;
            g.GridColor = Parsomen;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            g.ColumnHeadersDefaultCellStyle.BackColor = Krem;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Murekkep;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Krem;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Murekkep;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(g.Font, FontStyle.Bold);

            g.DefaultCellStyle.ForeColor = Murekkep;
            g.DefaultCellStyle.SelectionBackColor = BakirAcik;
            g.DefaultCellStyle.SelectionForeColor = Murekkep;
            g.AlternatingRowsDefaultCellStyle.BackColor = SatirAlternatif;
        }
    }
}
