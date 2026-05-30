using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProiectLicitatii
{
    public partial class FormAdaugaCandidat : Form

    {
        public Candidat CandidatCreat { get; private set; }
        public FormAdaugaCandidat()
        {
            InitializeComponent();
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool formularValid = true;

            if (string.IsNullOrWhiteSpace(tbCNP.Text) || tbCNP.Text.Length != 13)
            {
                errorProvider1.SetError(tbCNP, "CNP-ul trebuie să aiba exact 13 caractere!");
                formularValid = false;
            }

            if (string.IsNullOrWhiteSpace(tbNume.Text))
            {
                errorProvider1.SetError(tbNume, "Numele este obligatoriu!");
                formularValid = false;
            }

            if (string.IsNullOrWhiteSpace(tbTelefon.Text))
            {
                errorProvider1.SetError(tbTelefon, "Telefonul este obligatoriu!");
                formularValid = false;
            }
            else if (!tbTelefon.Text.All(char.IsDigit) || tbTelefon.Text.Length != 10)
            {
                errorProvider1.SetError(tbTelefon, "Telefonul trebuie să contina 10 cifre!");
                formularValid = false;
            }
            if (!string.IsNullOrWhiteSpace(tbEmail.Text))
            {
                string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                if (!Regex.IsMatch(tbEmail.Text, pattern))
                {
                    errorProvider1.SetError(tbEmail, "Email invalid!");
                    formularValid = false;
                }
            }
            if (formularValid)
            {
                try
                {
                    CandidatCreat = new Candidat(tbCNP.Text,tbNume.Text,tbEmail.Text,tbTelefon.Text,tbAdresa.Text);
                    this.DialogResult = DialogResult.OK;
                    this.Close(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("A aparut o eroare la crearea candidatului: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        public void IncarcaDateInFormular(Candidat c)
        {
            tbCNP.Text = c.CNP;
            tbNume.Text = c.Nume;
            tbEmail.Text = c.Email;
            tbTelefon.Text = c.Telefon;
            tbAdresa.Text = c.Adresa;
        }

        private void FormAdaugaCandidat_Load(object sender, EventArgs e)
        {

        }

        private void tbCNP_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbNume_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbTelefon_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbAdresa_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbCNP_KeyDown(object sender, KeyEventArgs e)
        {
            //daca apasa ENTER
            if(e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendKeys.Send("{TAB}");
            }
        }

        private void tbNume_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; 
                SendKeys.Send("{TAB}");    
            }
        }

        private void tbEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendKeys.Send("{TAB}");
            }
        }

        private void tbTelefon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendKeys.Send("{TAB}");
            }
        }

        private void tbAdresa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSalveaza.PerformClick();
            }
        }
    }
}
