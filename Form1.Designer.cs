namespace ProiectLicitatii
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.candidatiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugaCandidatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fisierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salveazaDatetxtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.preiaDatetxtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.oferteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugaOfertaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.veziGraficOferteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lvCandidati = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmsCandidati = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.stergeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.lvOferte = new System.Windows.Forms.ListView();
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnPrintFactura = new System.Windows.Forms.Button();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.panouStatistici1 = new ProiectLicitatii.PanouStatistici();
            this.menuStrip1.SuspendLayout();
            this.cmsCandidati.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.candidatiToolStripMenuItem,
            this.fisierToolStripMenuItem,
            this.oferteToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1212, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // candidatiToolStripMenuItem
            // 
            this.candidatiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaCandidatToolStripMenuItem});
            this.candidatiToolStripMenuItem.Name = "candidatiToolStripMenuItem";
            this.candidatiToolStripMenuItem.Size = new System.Drawing.Size(87, 26);
            this.candidatiToolStripMenuItem.Text = "Candidati";
            // 
            // adaugaCandidatToolStripMenuItem
            // 
            this.adaugaCandidatToolStripMenuItem.Name = "adaugaCandidatToolStripMenuItem";
            this.adaugaCandidatToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
            this.adaugaCandidatToolStripMenuItem.Text = "Adauga Candidat";
            this.adaugaCandidatToolStripMenuItem.Click += new System.EventHandler(this.adaugaCandidatToolStripMenuItem_Click);
            // 
            // fisierToolStripMenuItem
            // 
            this.fisierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salveazaDatetxtToolStripMenuItem,
            this.preiaDatetxtToolStripMenuItem});
            this.fisierToolStripMenuItem.Name = "fisierToolStripMenuItem";
            this.fisierToolStripMenuItem.Size = new System.Drawing.Size(57, 26);
            this.fisierToolStripMenuItem.Text = "Fisier";
            // 
            // salveazaDatetxtToolStripMenuItem
            // 
            this.salveazaDatetxtToolStripMenuItem.Name = "salveazaDatetxtToolStripMenuItem";
            this.salveazaDatetxtToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.salveazaDatetxtToolStripMenuItem.Text = "Salveaza date (.txt)";
            this.salveazaDatetxtToolStripMenuItem.Click += new System.EventHandler(this.salveazaDatetxtToolStripMenuItem_Click);
            // 
            // preiaDatetxtToolStripMenuItem
            // 
            this.preiaDatetxtToolStripMenuItem.Name = "preiaDatetxtToolStripMenuItem";
            this.preiaDatetxtToolStripMenuItem.Size = new System.Drawing.Size(218, 26);
            this.preiaDatetxtToolStripMenuItem.Text = "Preia date (.txt)";
            this.preiaDatetxtToolStripMenuItem.Click += new System.EventHandler(this.preiaDatetxtToolStripMenuItem_Click);
            // 
            // oferteToolStripMenuItem
            // 
            this.oferteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaOfertaToolStripMenuItem,
            this.veziGraficOferteToolStripMenuItem});
            this.oferteToolStripMenuItem.Name = "oferteToolStripMenuItem";
            this.oferteToolStripMenuItem.Size = new System.Drawing.Size(65, 26);
            this.oferteToolStripMenuItem.Text = "Oferte";
            // 
            // adaugaOfertaToolStripMenuItem
            // 
            this.adaugaOfertaToolStripMenuItem.Name = "adaugaOfertaToolStripMenuItem";
            this.adaugaOfertaToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
            this.adaugaOfertaToolStripMenuItem.Text = "Adauga Oferta";
            this.adaugaOfertaToolStripMenuItem.Click += new System.EventHandler(this.adaugaOfertaToolStripMenuItem_Click);
            // 
            // veziGraficOferteToolStripMenuItem
            // 
            this.veziGraficOferteToolStripMenuItem.Name = "veziGraficOferteToolStripMenuItem";
            this.veziGraficOferteToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
            this.veziGraficOferteToolStripMenuItem.Text = "Vezi Grafic Oferte";
            this.veziGraficOferteToolStripMenuItem.Click += new System.EventHandler(this.veziGraficOferteToolStripMenuItem_Click);
            // 
            // lvCandidati
            // 
            this.lvCandidati.AllowDrop = true;
            this.lvCandidati.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.lvCandidati.ContextMenuStrip = this.cmsCandidati;
            this.lvCandidati.FullRowSelect = true;
            this.lvCandidati.HideSelection = false;
            this.lvCandidati.Location = new System.Drawing.Point(30, 72);
            this.lvCandidati.Name = "lvCandidati";
            this.lvCandidati.Size = new System.Drawing.Size(532, 382);
            this.lvCandidati.TabIndex = 1;
            this.lvCandidati.UseCompatibleStateImageBehavior = false;
            this.lvCandidati.View = System.Windows.Forms.View.Details;
            this.lvCandidati.DragDrop += new System.Windows.Forms.DragEventHandler(this.lvCandidati_DragDrop);
            this.lvCandidati.DragEnter += new System.Windows.Forms.DragEventHandler(this.lvCandidati_DragEnter);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "CNP";
            this.columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Nume";
            this.columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Email";
            this.columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Telefon";
            this.columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Adresa";
            this.columnHeader5.Width = 100;
            // 
            // cmsCandidati
            // 
            this.cmsCandidati.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsCandidati.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stergeToolStripMenuItem});
            this.cmsCandidati.Name = "cmsCandidati";
            this.cmsCandidati.Size = new System.Drawing.Size(122, 28);
            // 
            // stergeToolStripMenuItem
            // 
            this.stergeToolStripMenuItem.Name = "stergeToolStripMenuItem";
            this.stergeToolStripMenuItem.Size = new System.Drawing.Size(121, 24);
            this.stergeToolStripMenuItem.Text = "Sterge";
            this.stergeToolStripMenuItem.Click += new System.EventHandler(this.stergeToolStripMenuItem_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Location = new System.Drawing.Point(316, 473);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(215, 46);
            this.btnModifica.TabIndex = 3;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(54, 474);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(211, 44);
            this.btnSterge.TabIndex = 4;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // lvOferte
            // 
            this.lvOferte.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8});
            this.lvOferte.FullRowSelect = true;
            this.lvOferte.HideSelection = false;
            this.lvOferte.Location = new System.Drawing.Point(581, 72);
            this.lvOferte.Name = "lvOferte";
            this.lvOferte.Size = new System.Drawing.Size(574, 381);
            this.lvOferte.TabIndex = 5;
            this.lvOferte.UseCompatibleStateImageBehavior = false;
            this.lvOferte.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Candidat";
            this.columnHeader6.Width = 150;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Licitatie";
            this.columnHeader7.Width = 150;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Suma Oferita";
            this.columnHeader8.Width = 100;
            // 
            // btnPrintFactura
            // 
            this.btnPrintFactura.Location = new System.Drawing.Point(831, 474);
            this.btnPrintFactura.Name = "btnPrintFactura";
            this.btnPrintFactura.Size = new System.Drawing.Size(261, 45);
            this.btnPrintFactura.TabIndex = 6;
            this.btnPrintFactura.Text = "Printeaza Factura";
            this.btnPrintFactura.UseVisualStyleBackColor = true;
            this.btnPrintFactura.Click += new System.EventHandler(this.btnPrintFactura_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // panouStatistici1
            // 
            this.panouStatistici1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panouStatistici1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panouStatistici1.Location = new System.Drawing.Point(581, 474);
            this.panouStatistici1.Name = "panouStatistici1";
            this.panouStatistici1.Size = new System.Drawing.Size(227, 86);
            this.panouStatistici1.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(1212, 696);
            this.Controls.Add(this.panouStatistici1);
            this.Controls.Add(this.btnPrintFactura);
            this.Controls.Add(this.lvOferte);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lvCandidati);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.cmsCandidati.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem candidatiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaCandidatToolStripMenuItem;
        private System.Windows.Forms.ListView lvCandidati;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ContextMenuStrip cmsCandidati;
        private System.Windows.Forms.ToolStripMenuItem stergeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fisierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salveazaDatetxtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem preiaDatetxtToolStripMenuItem;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.ListView lvOferte;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ToolStripMenuItem oferteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaOfertaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem veziGraficOferteToolStripMenuItem;
        private System.Windows.Forms.Button btnPrintFactura;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private PanouStatistici panouStatistici1;
    }
}

