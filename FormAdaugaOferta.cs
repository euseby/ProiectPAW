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
    public partial class FormAdaugaOferta : Form
    {
        public Oferta OfertaCreata { get; private set; }
        public FormAdaugaOferta(List<Candidat> candidati, List<Licitatie> licitatii)
        {
            InitializeComponent();

            foreach (Candidat c in candidati)
            {
                cbCandidati.Items.Add(c);
            }

            foreach (Licitatie l in licitatii)
            {
                cbLicitatii.Items.Add(l);
            }
        }

        private void btnSalveazaOferta_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool esteValid = true;

            if (cbCandidati.SelectedItem == null)
            {
                errorProvider1.SetError(cbCandidati, "Te rog selecteaza un candidat!");
                esteValid = false;
            }
            if (cbLicitatii.SelectedItem == null)
            {
                errorProvider1.SetError(cbLicitatii, "Te rog selecteaza o licitatie!");
                esteValid = false;
            }
            if (cbLicitatii.SelectedItem != null)
            {
                Licitatie licitatieSelectata = (Licitatie)cbLicitatii.SelectedItem;

                if ((double)numSuma.Value <= licitatieSelectata.PretPornire)
                {
                    errorProvider1.SetError(numSuma, "Suma trebuie sa fie strict mai mare decat pretul de pornire de " + licitatieSelectata.PretPornire + " RON!");
                    esteValid = false;
                }
            }
            if (esteValid)
            {
                Candidat candidatSelectat = (Candidat)cbCandidati.SelectedItem;
                Licitatie licitatieSelectata = (Licitatie)cbLicitatii.SelectedItem;

                OfertaCreata = new Oferta(licitatieSelectata, candidatSelectat, (double)numSuma.Value, "In Asteptare");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
