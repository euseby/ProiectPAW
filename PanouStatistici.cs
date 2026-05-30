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
    public partial class PanouStatistici : UserControl
    {
        public PanouStatistici()
        {
            InitializeComponent();
        }
        public void ActualizeazaDate(int numarCandidati, int numarOferte)
        {
            lblCandidati.Text = "Total Candidați: " + numarCandidati.ToString();
            lblOferte.Text = "Total Oferte: " + numarOferte.ToString();
        }
    }
}
