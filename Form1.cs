using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ProiectLicitatii
{
    public partial class Form1 : Form
    {
        private List<Candidat> listaCandidati = new List<Candidat>();
        private List<Licitatie> listaLicitatii = new List<Licitatie>();
        private List<Oferta> listaOferte = new List<Oferta>();
        private string stringConexiune = "Data Source=licitatii.db;Version=3;";
        public Form1()
        {
            InitializeComponent();
            InitializeazaBazaDeDate();
            IncarcaCandidatiDinDB();
            AfiseazaCandidati();
            this.Width = 1100;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void adaugaCandidatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAdaugaCandidat formAdaugare = new FormAdaugaCandidat();
            if (formAdaugare.ShowDialog() == DialogResult.OK)
            {
                Candidat candidatNou = formAdaugare.CandidatCreat;
                listaCandidati.Add(candidatNou);
                AdaugaCandidatInDB(candidatNou);
                AfiseazaCandidati();
                MessageBox.Show("Candidatul " + candidatNou.Nume + " a fost adăugat cu succes!", "Succes");
            }
        }
        private void AfiseazaCandidati()
        {
            lvCandidati.Items.Clear();

            foreach (Candidat c in listaCandidati)
            {
                ListViewItem rand = new ListViewItem(c.CNP);

                rand.SubItems.Add(c.Nume);
                rand.SubItems.Add(c.Email);
                rand.SubItems.Add(c.Telefon);
                rand.SubItems.Add(c.Adresa);

                lvCandidati.Items.Add(rand);
            }
            panouStatistici1.ActualizeazaDate(listaCandidati.Count, listaOferte.Count);
        }

        private void stergeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lvCandidati.SelectedItems.Count > 0)
            {
                DialogResult rezultat = MessageBox.Show(
                "Esti sigur ca vrei sa stergi candidatul selectat?",
                "Confirmare Stergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
                if (rezultat == DialogResult.Yes)
                {
                    int indexSelectat = lvCandidati.SelectedIndices[0];
                    Candidat c = listaCandidati[indexSelectat];

                    // 1. ștergere din DB
                    StergeCandidatDinDB(c.CNP);

                    // 2. ștergere din listă
                    listaCandidati.RemoveAt(indexSelectat);

                    // 3. refresh UI
                    AfiseazaCandidati();

                    MessageBox.Show("Candidatul a fost șters din baza de date!", "Succes");
                }
            }
            else 
            {
                MessageBox.Show("Te rog sa selectezi un candidat din tabel inainte de a apasa Sterge!", "Atentie");
            }
        }

        private void salveazaDatetxtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Fisiere text (*.txt)|*.txt";
            sfd.Title = "Salvează lista candidatilor";
            sfd.FileName = "CandidatiExport.txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        foreach (Candidat c in listaCandidati)
                        {
                            sw.WriteLine($"{c.CNP},{c.Nume},{c.Email},{c.Telefon},{c.Adresa}");
                        }
                        MessageBox.Show("Datele au fost salvate cu succes!", "Export Reusit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("A aparut o eroare la salvare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void preiaDatetxtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Fisiere text (*.txt)|*.txt";
            ofd.Title = "Selectează fisierul cu candidati";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamReader sr = new StreamReader(ofd.FileName))
                    {
                        string linie;
                        while ((linie = sr.ReadLine()) != null)
                        {
                            string[] elemente = linie.Split(',');
                            
                            if (elemente.Length == 5)
                            {

                                string cnp = elemente[0].Trim();

                                // Verificăm dacă omul NU există deja în listă (căutăm după CNP)
                                if (!listaCandidati.Any(c => c.CNP == cnp))
                                {
                                    Candidat nou = new Candidat(cnp, elemente[1].Trim(), elemente[2].Trim(), elemente[3].Trim(), elemente[4].Trim());
                                    listaCandidati.Add(nou);
                                }
                            }
                        }
                    }

                    AfiseazaCandidati();
                    MessageBox.Show("Datele au fost importate cu succes!", "Import Reusit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("A aparut o eroare la citire: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (lvCandidati.SelectedItems.Count > 0)
            {
                DialogResult rezultat = MessageBox.Show(
                    "Esti sigur ca vrei sa stergi candidatul?",
                    "Confirmare",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (rezultat == DialogResult.Yes)
                {
                    // Luăm indexul rândului selectat
                    int index = lvCandidati.SelectedIndices[0];

                    // Ștergem din listă
                    listaCandidati.RemoveAt(index);

                    // Reîmprospătăm tabelul
                    AfiseazaCandidati();
                }
            }
            else
            {
                MessageBox.Show("Te rog selecteaza un candidat din tabel mai intai!", "Atentie");
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (lvCandidati.SelectedItems.Count > 0)
            {
                int index = lvCandidati.SelectedIndices[0];
                Candidat deModificat = listaCandidati[index];

                FormAdaugaCandidat frm = new FormAdaugaCandidat();

                frm.IncarcaDateInFormular(deModificat);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    listaCandidati[index] = frm.CandidatCreat;
                    AfiseazaCandidati();
                    MessageBox.Show("Candidatul a fost modificat cu succes!");
                }
            }
            else
            {
                MessageBox.Show("Te rog selecteaza un candidat din tabel pentru a-l modifica!");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listaLicitatii.Add(new Licitatie(1, "Tablou Nicolae Grigorescu", 50000, DateTime.Now.AddDays(5), "Artă"));
            listaLicitatii.Add(new Licitatie(2, "Tesla Model 3 2019", 120000, DateTime.Now.AddDays(2), "Auto"));
            listaLicitatii.Add(new Licitatie(3, "Teren Intravilan Ilfov", 250000, DateTime.Now.AddDays(10), "Imobiliare"));
        }
        private void AfiseazaOferte()
        {
            lvOferte.Items.Clear();

            foreach (Oferta o in listaOferte)
            {
                ListViewItem rand = new ListViewItem(o.Ofertant.Nume);

                rand.SubItems.Add(o.LicitatieTarget.ObiectLicitat);
                rand.SubItems.Add(o.ValoareOferita.ToString() + " RON");

                lvOferte.Items.Add(rand);
            }
            panouStatistici1.ActualizeazaDate(listaCandidati.Count, listaOferte.Count);
        }

        private void adaugaOfertaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listaCandidati.Count == 0)
            {
                MessageBox.Show("Te rog adauga cel puțin un candidat înainte de a face o oferta!", "Atentie");
                return; 
            }
            if (listaLicitatii.Count == 0)
            {
                MessageBox.Show("Nu exista nicio licitatie activa în sistem!", "Atentie");
                return;
            }
            FormAdaugaOferta frmOferta = new FormAdaugaOferta(listaCandidati, listaLicitatii);
            if (frmOferta.ShowDialog() == DialogResult.OK)
            {
                Oferta ofertaNoua = frmOferta.OfertaCreata;
                listaOferte.Add(ofertaNoua);

                AfiseazaOferte();

                MessageBox.Show("Oferta de " + ofertaNoua.ValoareOferita + " RON a fost inregistrata cu succes!", "Succes");
            }
        }

        private void veziGraficOferteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listaOferte.Count > 0)
            {
                FormGrafic frmGrafic = new FormGrafic(listaOferte);
                frmGrafic.ShowDialog();
            }
            else
            {
                MessageBox.Show("Nu exista oferte inregistrate pentru a genera graficul!", "Atentie");
            }
        }

        private void btnPrintFactura_Click(object sender, EventArgs e)
        {
            if (lvOferte.SelectedItems.Count > 0)
            {
                printPreviewDialog1.ShowDialog();
            }
            else
            {
                MessageBox.Show("Te rog selecteaza o oferta din tabel pentru a genera factura!", "Atentie");
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            if (lvOferte.SelectedItems.Count > 0)
            {
                // Preluăm oferta selectată din lista noastră
                int index = lvOferte.SelectedIndices[0];
                Oferta ofertaApasata = listaOferte[index];

                string obiectLicitatCurent = ofertaApasata.LicitatieTarget.ObiectLicitat;
                Oferta ofertaCastigatoare = listaOferte
                    .Where(o => o.LicitatieTarget.ObiectLicitat == obiectLicitatCurent)
                    .OrderByDescending(o => o.ValoareOferita)
                    .FirstOrDefault();
                if (ofertaCastigatoare == null) return;
                Graphics g = e.Graphics;
                Font fontTitlu = new Font("Arial", 16, FontStyle.Bold);
                Font fontSubtitlu = new Font("Arial", 12, FontStyle.Bold);
                Font fontText = new Font("Arial", 12, FontStyle.Regular);

                g.DrawString("FACTURĂ REZULTAT FINAL LICITAȚIE", fontTitlu, Brushes.Black, 100, 100);
                g.DrawString("=================================================", fontText, Brushes.Black, 100, 130);

                // Afișăm obiectul
                g.DrawString("Obiect licitat: " + obiectLicitatCurent, fontSubtitlu, Brushes.Black, 100, 170);
                g.DrawString("Preț de pornire inițial: " + ofertaCastigatoare.LicitatieTarget.PretPornire.ToString() + " RON", fontText, Brushes.Black, 100, 200);

                g.DrawString("-------------------------------------------------------------------------", fontText, Brushes.Black, 100, 230);

                // Datele celui care a dat cel mai mult!
                g.DrawString("CÂȘTIGĂTOR ADJUDECATAR: " + ofertaCastigatoare.Ofertant.Nume, fontSubtitlu, Brushes.Green, 100, 260);
                g.DrawString("CNP Câștigător: " + ofertaCastigatoare.Ofertant.CNP, fontText, Brushes.Black, 100, 290);
                g.DrawString("Suma finală de plată (Ofertă maximă): " + ofertaCastigatoare.ValoareOferita.ToString() + " RON", fontTitlu, Brushes.Black, 100, 330);

                g.DrawString("=================================================", fontText, Brushes.Black, 100, 380);
                g.DrawString("Document generat automat la data de: " + DateTime.Now.ToString("dd/MM/yyyy"), fontText, Brushes.DarkGray, 100, 410);

                g.DrawString("Semnătură Comisie, ......................", fontText, Brushes.Black, 100, 500);
                g.DrawString("Semnătură Adjudecatar, ......................", fontText, Brushes.Black, 450, 500);
            }
        }

        private void lvCandidati_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy; 
            }
            else
            {
                e.Effect = DragDropEffects.None; 
            }
        }

        private void lvCandidati_DragDrop(object sender, DragEventArgs e)
        {
            string[] fisiere = (string[])e.Data.GetData(DataFormats.FileDrop);
            string caleFisier = fisiere[0];
            try
            {
                using (System.IO.StreamReader sr = new System.IO.StreamReader(caleFisier))
                {
                    string linie;
                    while ((linie = sr.ReadLine()) != null)
                    {
                        
                        string[] date = linie.Split(',');

                        if (date.Length >= 5) 
                        {
                            Candidat c = new Candidat(date[0].Trim(), date[1].Trim(), date[2].Trim(), date[3].Trim(), date[4].Trim());
                            listaCandidati.Add(c);
                        }
                    }
                }
                AfiseazaCandidati();
                MessageBox.Show("Candidații au fost importați cu succes prin Drag & Drop!", "Succes");
            }
            catch (Exception ex)
            {
                MessageBox.Show("A apărut o eroare la citirea fișierului: " + ex.Message, "Eroare");
            }
        }
        private void InitializeazaBazaDeDate()
        {
            if (!File.Exists("licitatii.db"))
            {
                File.Create("licitatii.db").Close();
            }

            using (SQLiteConnection conexiune =
                   new SQLiteConnection("Data Source=licitatii.db"))
            {
                conexiune.Open();

                string query = @"CREATE TABLE IF NOT EXISTS Candidati (
                        CNP TEXT PRIMARY KEY,
                        Nume TEXT,
                        Email TEXT,
                        Telefon TEXT,
                        Adresa TEXT)";

                using (SQLiteCommand comanda = new SQLiteCommand(query, conexiune))
                {
                    comanda.ExecuteNonQuery();
                }
            }
        }
        private void AdaugaCandidatInDB(Candidat c)
        {
            using (SQLiteConnection conexiune = new SQLiteConnection(stringConexiune))
            {
                conexiune.Open();

                string query = @"INSERT INTO Candidati 
        (CNP, Nume, Email, Telefon, Adresa)
        VALUES (@CNP, @Nume, @Email, @Telefon, @Adresa)";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@CNP", c.CNP);
                    cmd.Parameters.AddWithValue("@Nume", c.Nume);
                    cmd.Parameters.AddWithValue("@Email", c.Email);
                    cmd.Parameters.AddWithValue("@Telefon", c.Telefon);
                    cmd.Parameters.AddWithValue("@Adresa", c.Adresa);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void IncarcaCandidatiDinDB()
        {
            using (SQLiteConnection conexiune = new SQLiteConnection(stringConexiune))
            {
                conexiune.Open();
                string query = "SELECT * FROM Candidati";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conexiune))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        listaCandidati.Clear(); // Curățăm lista ca să nu dublăm datele

                        while (reader.Read())
                        {
                            Candidat c = new Candidat(
                                reader["CNP"].ToString(),
                                reader["Nume"].ToString(),
                                reader["Email"].ToString(),
                                reader["Telefon"].ToString(),
                                reader["Adresa"].ToString()
                            );
                            listaCandidati.Add(c);
                        }
                    }
                }
            }
        }
        private void StergeCandidatDinDB(string cnp)
        {
            using (SQLiteConnection conexiune = new SQLiteConnection(stringConexiune))
            {
                conexiune.Open();

                string query = "DELETE FROM Candidati WHERE CNP = @CNP";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conexiune))
                {
                    cmd.Parameters.AddWithValue("@CNP", cnp);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

}
