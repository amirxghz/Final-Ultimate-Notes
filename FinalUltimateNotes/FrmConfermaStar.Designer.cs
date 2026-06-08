namespace FinalUltimateNotes
{
    partial class FrmConfermaStar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConfermaStar));
            this.pbConfermaMilo = new System.Windows.Forms.PictureBox();
            this.pbTornaIndietro = new System.Windows.Forms.PictureBox();
            this.pbConferma = new System.Windows.Forms.PictureBox();
            this.pbConfermaLilKodi = new System.Windows.Forms.PictureBox();
            this.pbConfermaKali = new System.Windows.Forms.PictureBox();
            this.pbConfermaDuskell = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfermaMilo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTornaIndietro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConferma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfermaLilKodi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfermaKali)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfermaDuskell)).BeginInit();
            this.SuspendLayout();
            // 
            // pbConfermaMilo
            // 
            this.pbConfermaMilo.Image = global::FinalUltimateNotes.Properties.Resources.ConfermaSceltaMilo;
            this.pbConfermaMilo.Location = new System.Drawing.Point(0, 0);
            this.pbConfermaMilo.Name = "pbConfermaMilo";
            this.pbConfermaMilo.Size = new System.Drawing.Size(1920, 1080);
            this.pbConfermaMilo.TabIndex = 6;
            this.pbConfermaMilo.TabStop = false;
            this.pbConfermaMilo.Visible = false;
            // 
            // pbTornaIndietro
            // 
            this.pbTornaIndietro.BackColor = System.Drawing.Color.Transparent;
            this.pbTornaIndietro.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbTornaIndietro.BackgroundImage")));
            this.pbTornaIndietro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbTornaIndietro.Location = new System.Drawing.Point(1562, 760);
            this.pbTornaIndietro.Name = "pbTornaIndietro";
            this.pbTornaIndietro.Size = new System.Drawing.Size(200, 200);
            this.pbTornaIndietro.TabIndex = 5;
            this.pbTornaIndietro.TabStop = false;
            this.pbTornaIndietro.Click += new System.EventHandler(this.pbTornaIndietro_Click);
            // 
            // pbConferma
            // 
            this.pbConferma.BackColor = System.Drawing.Color.Transparent;
            this.pbConferma.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbConferma.BackgroundImage")));
            this.pbConferma.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbConferma.Location = new System.Drawing.Point(1562, 371);
            this.pbConferma.Name = "pbConferma";
            this.pbConferma.Size = new System.Drawing.Size(200, 200);
            this.pbConferma.TabIndex = 4;
            this.pbConferma.TabStop = false;
            this.pbConferma.Click += new System.EventHandler(this.pbConferma_Click);
            // 
            // pbConfermaLilKodi
            // 
            this.pbConfermaLilKodi.Image = global::FinalUltimateNotes.Properties.Resources.ConfermaSceltaLilKodi;
            this.pbConfermaLilKodi.InitialImage = null;
            this.pbConfermaLilKodi.Location = new System.Drawing.Point(0, 0);
            this.pbConfermaLilKodi.Name = "pbConfermaLilKodi";
            this.pbConfermaLilKodi.Size = new System.Drawing.Size(1920, 1080);
            this.pbConfermaLilKodi.TabIndex = 7;
            this.pbConfermaLilKodi.TabStop = false;
            this.pbConfermaLilKodi.Visible = false;
            // 
            // pbConfermaKali
            // 
            this.pbConfermaKali.Image = global::FinalUltimateNotes.Properties.Resources.ConfermaSceltaKali;
            this.pbConfermaKali.Location = new System.Drawing.Point(0, 0);
            this.pbConfermaKali.Name = "pbConfermaKali";
            this.pbConfermaKali.Size = new System.Drawing.Size(1920, 1080);
            this.pbConfermaKali.TabIndex = 8;
            this.pbConfermaKali.TabStop = false;
            this.pbConfermaKali.Visible = false;
            // 
            // pbConfermaDuskell
            // 
            this.pbConfermaDuskell.Image = global::FinalUltimateNotes.Properties.Resources.ConfermaSceltaDuskell;
            this.pbConfermaDuskell.Location = new System.Drawing.Point(0, 0);
            this.pbConfermaDuskell.Name = "pbConfermaDuskell";
            this.pbConfermaDuskell.Size = new System.Drawing.Size(1920, 1080);
            this.pbConfermaDuskell.TabIndex = 9;
            this.pbConfermaDuskell.TabStop = false;
            this.pbConfermaDuskell.Visible = false;
            // 
            // FrmConfermaStar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::FinalUltimateNotes.Properties.Resources.SfondoConfermaScelta;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.pbTornaIndietro);
            this.Controls.Add(this.pbConferma);
            this.Controls.Add(this.pbConfermaKali);
            this.Controls.Add(this.pbConfermaLilKodi);
            this.Controls.Add(this.pbConfermaMilo);
            this.Controls.Add(this.pbConfermaDuskell);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmConfermaStar";
            this.Text = "Final Ultimate Notes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmConfermaStar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbConfermaMilo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTornaIndietro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConferma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfermaLilKodi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfermaKali)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConfermaDuskell)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbTornaIndietro;
        private System.Windows.Forms.PictureBox pbConferma;
        private System.Windows.Forms.PictureBox pbConfermaMilo;
        private System.Windows.Forms.PictureBox pbConfermaLilKodi;
        private System.Windows.Forms.PictureBox pbConfermaKali;
        private System.Windows.Forms.PictureBox pbConfermaDuskell;
    }
}