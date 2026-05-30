namespace ProiectLicitatii
{
    partial class FormAdaugaOferta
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbCandidati = new System.Windows.Forms.ComboBox();
            this.cbLicitatii = new System.Windows.Forms.ComboBox();
            this.numSuma = new System.Windows.Forms.NumericUpDown();
            this.btnSalveazaOferta = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.numSuma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(93, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Selecteaza Candidat";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(102, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Selecteaza Licitatie";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(100, 246);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Suma Oferita (RON)";
            // 
            // cbCandidati
            // 
            this.cbCandidati.FormattingEnabled = true;
            this.cbCandidati.Location = new System.Drawing.Point(253, 64);
            this.cbCandidati.Name = "cbCandidati";
            this.cbCandidati.Size = new System.Drawing.Size(277, 24);
            this.cbCandidati.TabIndex = 3;
            // 
            // cbLicitatii
            // 
            this.cbLicitatii.FormattingEnabled = true;
            this.cbLicitatii.Location = new System.Drawing.Point(256, 148);
            this.cbLicitatii.Name = "cbLicitatii";
            this.cbLicitatii.Size = new System.Drawing.Size(274, 24);
            this.cbLicitatii.TabIndex = 4;
            // 
            // numSuma
            // 
            this.numSuma.DecimalPlaces = 2;
            this.numSuma.Location = new System.Drawing.Point(256, 243);
            this.numSuma.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.numSuma.Name = "numSuma";
            this.numSuma.Size = new System.Drawing.Size(274, 22);
            this.numSuma.TabIndex = 5;
            // 
            // btnSalveazaOferta
            // 
            this.btnSalveazaOferta.Location = new System.Drawing.Point(155, 335);
            this.btnSalveazaOferta.Name = "btnSalveazaOferta";
            this.btnSalveazaOferta.Size = new System.Drawing.Size(321, 46);
            this.btnSalveazaOferta.TabIndex = 6;
            this.btnSalveazaOferta.Text = "Depune Oferta";
            this.btnSalveazaOferta.UseVisualStyleBackColor = true;
            this.btnSalveazaOferta.Click += new System.EventHandler(this.btnSalveazaOferta_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FormAdaugaOferta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSalveazaOferta);
            this.Controls.Add(this.numSuma);
            this.Controls.Add(this.cbLicitatii);
            this.Controls.Add(this.cbCandidati);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormAdaugaOferta";
            this.Text = "FormAdaugaOferta";
            ((System.ComponentModel.ISupportInitialize)(this.numSuma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbCandidati;
        private System.Windows.Forms.ComboBox cbLicitatii;
        private System.Windows.Forms.NumericUpDown numSuma;
        private System.Windows.Forms.Button btnSalveazaOferta;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}