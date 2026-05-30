using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProiectLicitatii
{
    public partial class FormGrafic : Form
    {
        private List<Oferta> ofertePentruGrafic;
        public FormGrafic(List<Oferta> oferte)
        {
            InitializeComponent();
            ofertePentruGrafic = oferte;
            panelGrafic.Paint += PanelGrafic_Paint;
            panelGrafic.Resize += (s, e) => panelGrafic.Invalidate();
        }
        private void PanelGrafic_Paint(object sender, PaintEventArgs e)
        {
            
            if (ofertePentruGrafic == null || ofertePentruGrafic.Count == 0)
                return;

            Graphics g = e.Graphics;

            
            var oferteGrupate = ofertePentruGrafic
                .GroupBy(o => o.LicitatieTarget.ObiectLicitat)
                .ToList();

            
            double maxValoareTotal = ofertePentruGrafic.Max(o => o.ValoareOferita);

            
            int margini = 60; 
            int latimePanou = panelGrafic.Width - margini * 2;
            int inaltimePanou = panelGrafic.Height - margini * 2;

            
            int latimeGrup = latimePanou / oferteGrupate.Count;
            
            int maxOferte = oferteGrupate.Max(grup => grup.Count());

            
            int latimeBara = (int)((latimeGrup * 0.8) / maxOferte);
            int distantaIntreBareGrup = (int)((latimeGrup * 0.2) / (maxOferte + 1));

            
            Color[] culori = { Color.SteelBlue, Color.ForestGreen, Color.OrangeRed, Color.SlateGray };

            
            g.DrawLine(Pens.Black, margini, margini, margini, margini + inaltimePanou);
            g.DrawString("Suma Oferită (RON)", this.Font, Brushes.Black, margini - 50, margini + inaltimePanou / 2 - 50, new StringFormat(StringFormatFlags.DirectionVertical));

            
            g.DrawString("Comparativ Oferte pe Categorii de Licitație", new Font(this.Font, FontStyle.Bold), Brushes.Black, margini + latimePanou / 2 - 100, margini / 2 - 10);

            
            for (int treapta = 0; treapta <= 5; treapta++)
            {
                int yAxis = margini + inaltimePanou - (int)((inaltimePanou / 5.0) * treapta);
                double valoare = (maxValoareTotal / 5.0) * treapta;
                g.DrawString(valoare.ToString() + " RON", this.Font, Brushes.Black, margini - 55, yAxis - 7);
                g.DrawLine(Pens.LightGray, margini, yAxis, margini + latimePanou, yAxis); // Linii de grid
            }

            
            List<string> numeOfertantiUnici = ofertePentruGrafic.Select(o => o.Ofertant.Nume).Distinct().ToList();

            for (int iGrup = 0; iGrup < oferteGrupate.Count; iGrup++)
            {
                var grupLicitație = oferteGrupate[iGrup];
                int xGrupStart = margini + iGrup * latimeGrup;

                g.DrawString(grupLicitație.Key, new Font(this.Font, FontStyle.Italic), Brushes.Black, xGrupStart + latimeGrup / 2 - 30, margini + inaltimePanou + 10);

                
                int iBara = 0;
                foreach (Oferta o in grupLicitație)
                {
                    
                    int indexCuloare = numeOfertantiUnici.IndexOf(o.Ofertant.Nume);
                    Brush pensulaBare = new SolidBrush(culori[indexCuloare % culori.Length]);

                    int inaltimeBara = (int)((o.ValoareOferita / maxValoareTotal) * (inaltimePanou));
                    int x = xGrupStart + distantaIntreBareGrup + iBara * (latimeBara + distantaIntreBareGrup);
                    int y = margini + inaltimePanou - inaltimeBara;

                    
                    g.FillRectangle(pensulaBare, x, y, latimeBara, inaltimeBara);

                    
                    g.DrawString(o.ValoareOferita.ToString() + " RON", this.Font, Brushes.Black, x, y - 20);

                    
                    g.DrawString(o.Ofertant.Nume, new Font(this.Font.FontFamily, 7f), Brushes.White, x, margini + inaltimePanou - 15);

                    iBara++;
                }
            }
        }
    }
}
