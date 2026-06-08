namespace FinalUltimateNotes
{
    partial class FrmGiocoInPausa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGiocoInPausa));
            this.pbVolumeAttivato = new System.Windows.Forms.PictureBox();
            this.pbFinalità = new System.Windows.Forms.PictureBox();
            this.pbHome = new System.Windows.Forms.PictureBox();
            this.pbAbbandonaPartita = new System.Windows.Forms.PictureBox();
            this.pbRiprendiPartita = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbVolumeAttivato)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFinalità)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAbbandonaPartita)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRiprendiPartita)).BeginInit();
            this.SuspendLayout();
            // 
            // pbVolumeAttivato
            // 
            this.pbVolumeAttivato.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbVolumeAttivato.Image = global::FinalUltimateNotes.Properties.Resources.MusicaON;
            this.pbVolumeAttivato.Location = new System.Drawing.Point(12, 12);
            this.pbVolumeAttivato.Name = "pbVolumeAttivato";
            this.pbVolumeAttivato.Size = new System.Drawing.Size(75, 75);
            this.pbVolumeAttivato.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbVolumeAttivato.TabIndex = 31;
            this.pbVolumeAttivato.TabStop = false;
            this.pbVolumeAttivato.Click += new System.EventHandler(this.pbVolumeAttivato_Click);
            // 
            // pbFinalità
            // 
            this.pbFinalità.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.pbFinalità.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbFinalità.BackgroundImage")));
            this.pbFinalità.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbFinalità.Location = new System.Drawing.Point(506, 109);
            this.pbFinalità.Name = "pbFinalità";
            this.pbFinalità.Size = new System.Drawing.Size(101, 107);
            this.pbFinalità.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFinalità.TabIndex = 30;
            this.pbFinalità.TabStop = false;
            this.pbFinalità.Click += new System.EventHandler(this.pbFinalità_Click);
            // 
            // pbHome
            // 
            this.pbHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.pbHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbHome.Image = ((System.Drawing.Image)(resources.GetObject("pbHome.Image")));
            this.pbHome.Location = new System.Drawing.Point(172, 109);
            this.pbHome.Name = "pbHome";
            this.pbHome.Size = new System.Drawing.Size(107, 107);
            this.pbHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbHome.TabIndex = 29;
            this.pbHome.TabStop = false;
            this.pbHome.Click += new System.EventHandler(this.pbHome_Click);
            // 
            // pbAbbandonaPartita
            // 
            this.pbAbbandonaPartita.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.pbAbbandonaPartita.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbAbbandonaPartita.Image = ((System.Drawing.Image)(resources.GetObject("pbAbbandonaPartita.Image")));
            this.pbAbbandonaPartita.Location = new System.Drawing.Point(694, 12);
            this.pbAbbandonaPartita.Name = "pbAbbandonaPartita";
            this.pbAbbandonaPartita.Size = new System.Drawing.Size(75, 75);
            this.pbAbbandonaPartita.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbAbbandonaPartita.TabIndex = 28;
            this.pbAbbandonaPartita.TabStop = false;
            this.pbAbbandonaPartita.Click += new System.EventHandler(this.pbAbbandonaPartita_Click);
            // 
            // pbRiprendiPartita
            // 
            this.pbRiprendiPartita.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.pbRiprendiPartita.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbRiprendiPartita.BackgroundImage")));
            this.pbRiprendiPartita.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbRiprendiPartita.Location = new System.Drawing.Point(285, 48);
            this.pbRiprendiPartita.Name = "pbRiprendiPartita";
            this.pbRiprendiPartita.Size = new System.Drawing.Size(215, 215);
            this.pbRiprendiPartita.TabIndex = 27;
            this.pbRiprendiPartita.TabStop = false;
            this.pbRiprendiPartita.Click += new System.EventHandler(this.pbRiprendiPartita_Click);
            // 
            // FrmGiocoInPausa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(781, 311);
            this.Controls.Add(this.pbVolumeAttivato);
            this.Controls.Add(this.pbFinalità);
            this.Controls.Add(this.pbHome);
            this.Controls.Add(this.pbAbbandonaPartita);
            this.Controls.Add(this.pbRiprendiPartita);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "FrmGiocoInPausa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Partita in pausa";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FrmGiocoInPausa_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmGiocoInPausa_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pbVolumeAttivato)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFinalità)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAbbandonaPartita)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRiprendiPartita)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbVolumeAttivato;
        private System.Windows.Forms.PictureBox pbFinalità;
        private System.Windows.Forms.PictureBox pbHome;
        private System.Windows.Forms.PictureBox pbAbbandonaPartita;
        private System.Windows.Forms.PictureBox pbRiprendiPartita;
    }
}