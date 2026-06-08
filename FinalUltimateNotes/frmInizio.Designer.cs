namespace FinalUltimateNotes
{
    partial class FrmInizio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmInizio));
            this.pbGioca = new System.Windows.Forms.PictureBox();
            this.pbImpostazioni = new System.Windows.Forms.PictureBox();
            this.pbEsci = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblGioca = new System.Windows.Forms.Label();
            this.lblPersonalizzazione = new System.Windows.Forms.Label();
            this.lblEsci = new System.Windows.Forms.Label();
            this.lblClassifica = new System.Windows.Forms.Label();
            this.pbClassifica = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbGioca)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbImpostazioni)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEsci)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbClassifica)).BeginInit();
            this.SuspendLayout();
            // 
            // pbGioca
            // 
            this.pbGioca.BackColor = System.Drawing.Color.Transparent;
            this.pbGioca.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbGioca.BackgroundImage")));
            this.pbGioca.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbGioca.Location = new System.Drawing.Point(78, 540);
            this.pbGioca.Name = "pbGioca";
            this.pbGioca.Size = new System.Drawing.Size(215, 215);
            this.pbGioca.TabIndex = 0;
            this.pbGioca.TabStop = false;
            this.pbGioca.Click += new System.EventHandler(this.pbGioca_Click);
            // 
            // pbImpostazioni
            // 
            this.pbImpostazioni.BackColor = System.Drawing.Color.Transparent;
            this.pbImpostazioni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbImpostazioni.Image = ((System.Drawing.Image)(resources.GetObject("pbImpostazioni.Image")));
            this.pbImpostazioni.Location = new System.Drawing.Point(144, 761);
            this.pbImpostazioni.Name = "pbImpostazioni";
            this.pbImpostazioni.Size = new System.Drawing.Size(100, 100);
            this.pbImpostazioni.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbImpostazioni.TabIndex = 1;
            this.pbImpostazioni.TabStop = false;
            this.pbImpostazioni.Click += new System.EventHandler(this.pbImpostazioni_Click);
            // 
            // pbEsci
            // 
            this.pbEsci.BackColor = System.Drawing.Color.Transparent;
            this.pbEsci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbEsci.Image = ((System.Drawing.Image)(resources.GetObject("pbEsci.Image")));
            this.pbEsci.Location = new System.Drawing.Point(68, 58);
            this.pbEsci.Name = "pbEsci";
            this.pbEsci.Size = new System.Drawing.Size(75, 75);
            this.pbEsci.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbEsci.TabIndex = 2;
            this.pbEsci.TabStop = false;
            this.pbEsci.Click += new System.EventHandler(this.pbEsci_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1920, 1080);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // lblGioca
            // 
            this.lblGioca.AutoSize = true;
            this.lblGioca.BackColor = System.Drawing.Color.Transparent;
            this.lblGioca.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblGioca.Font = new System.Drawing.Font("Microsoft Sans Serif", 80.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGioca.ForeColor = System.Drawing.Color.White;
            this.lblGioca.Location = new System.Drawing.Point(299, 584);
            this.lblGioca.Name = "lblGioca";
            this.lblGioca.Size = new System.Drawing.Size(394, 120);
            this.lblGioca.TabIndex = 4;
            this.lblGioca.Text = "GIOCA";
            this.lblGioca.Click += new System.EventHandler(this.lblGioca_Click);
            // 
            // lblPersonalizzazione
            // 
            this.lblPersonalizzazione.AutoSize = true;
            this.lblPersonalizzazione.BackColor = System.Drawing.Color.Transparent;
            this.lblPersonalizzazione.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblPersonalizzazione.Font = new System.Drawing.Font("Microsoft Sans Serif", 35.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonalizzazione.ForeColor = System.Drawing.Color.White;
            this.lblPersonalizzazione.Location = new System.Drawing.Point(263, 781);
            this.lblPersonalizzazione.Name = "lblPersonalizzazione";
            this.lblPersonalizzazione.Size = new System.Drawing.Size(404, 54);
            this.lblPersonalizzazione.TabIndex = 5;
            this.lblPersonalizzazione.Text = "Personalizzazione";
            this.lblPersonalizzazione.Click += new System.EventHandler(this.lblImpostazioni_Click);
            // 
            // lblEsci
            // 
            this.lblEsci.AutoSize = true;
            this.lblEsci.BackColor = System.Drawing.Color.Transparent;
            this.lblEsci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblEsci.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEsci.ForeColor = System.Drawing.Color.Red;
            this.lblEsci.Location = new System.Drawing.Point(63, 136);
            this.lblEsci.Name = "lblEsci";
            this.lblEsci.Size = new System.Drawing.Size(68, 29);
            this.lblEsci.TabIndex = 6;
            this.lblEsci.Text = "ESCI";
            this.lblEsci.Click += new System.EventHandler(this.lblEsci_Click);
            // 
            // lblClassifica
            // 
            this.lblClassifica.AutoSize = true;
            this.lblClassifica.BackColor = System.Drawing.Color.Transparent;
            this.lblClassifica.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblClassifica.Font = new System.Drawing.Font("Microsoft Sans Serif", 35.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassifica.ForeColor = System.Drawing.Color.White;
            this.lblClassifica.Location = new System.Drawing.Point(263, 900);
            this.lblClassifica.Name = "lblClassifica";
            this.lblClassifica.Size = new System.Drawing.Size(224, 54);
            this.lblClassifica.TabIndex = 8;
            this.lblClassifica.Text = "Classifica";
            this.lblClassifica.Click += new System.EventHandler(this.lblClassifica_Click);
            // 
            // pbClassifica
            // 
            this.pbClassifica.BackColor = System.Drawing.Color.Transparent;
            this.pbClassifica.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbClassifica.Image = ((System.Drawing.Image)(resources.GetObject("pbClassifica.Image")));
            this.pbClassifica.Location = new System.Drawing.Point(144, 877);
            this.pbClassifica.Name = "pbClassifica";
            this.pbClassifica.Size = new System.Drawing.Size(100, 100);
            this.pbClassifica.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbClassifica.TabIndex = 7;
            this.pbClassifica.TabStop = false;
            this.pbClassifica.Click += new System.EventHandler(this.pbClassifica_Click);
            // 
            // FrmInizio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.lblClassifica);
            this.Controls.Add(this.pbClassifica);
            this.Controls.Add(this.lblEsci);
            this.Controls.Add(this.lblPersonalizzazione);
            this.Controls.Add(this.lblGioca);
            this.Controls.Add(this.pbEsci);
            this.Controls.Add(this.pbImpostazioni);
            this.Controls.Add(this.pbGioca);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmInizio";
            this.Text = "Final Ultimate Notes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmInizio_FormClosing);
            this.Load += new System.EventHandler(this.FrmInizio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbGioca)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbImpostazioni)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEsci)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbClassifica)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbGioca;
        private System.Windows.Forms.PictureBox pbImpostazioni;
        private System.Windows.Forms.PictureBox pbEsci;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblGioca;
        private System.Windows.Forms.Label lblPersonalizzazione;
        private System.Windows.Forms.Label lblEsci;
        private System.Windows.Forms.Label lblClassifica;
        private System.Windows.Forms.PictureBox pbClassifica;
    }
}