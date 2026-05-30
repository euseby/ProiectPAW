namespace ProiectLicitatii
{
    partial class PanouStatistici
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCandidati = new System.Windows.Forms.Label();
            this.lblOferte = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCandidati
            // 
            this.lblCandidati.AutoSize = true;
            this.lblCandidati.Location = new System.Drawing.Point(10, 13);
            this.lblCandidati.Name = "lblCandidati";
            this.lblCandidati.Size = new System.Drawing.Size(111, 16);
            this.lblCandidati.TabIndex = 0;
            this.lblCandidati.Text = "Total Candidati: 0";
            // 
            // lblOferte
            // 
            this.lblOferte.AutoSize = true;
            this.lblOferte.Location = new System.Drawing.Point(12, 51);
            this.lblOferte.Name = "lblOferte";
            this.lblOferte.Size = new System.Drawing.Size(90, 16);
            this.lblOferte.TabIndex = 1;
            this.lblOferte.Text = "Total Oferte: 0";
            // 
            // PanouStatistici
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblOferte);
            this.Controls.Add(this.lblCandidati);
            this.Name = "PanouStatistici";
            this.Size = new System.Drawing.Size(169, 77);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCandidati;
        private System.Windows.Forms.Label lblOferte;
    }
}
