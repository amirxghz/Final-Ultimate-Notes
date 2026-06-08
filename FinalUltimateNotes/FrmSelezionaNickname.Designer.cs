namespace FinalUltimateNotes
{
    partial class FrmSelezionaNickname
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSelezionaNickname));
            this.tbNickname1 = new System.Windows.Forms.TextBox();
            this.tbNickname2 = new System.Windows.Forms.TextBox();
            this.btnPronto1 = new System.Windows.Forms.Button();
            this.btnPronto2 = new System.Windows.Forms.Button();
            this.lblNickname1 = new System.Windows.Forms.Label();
            this.lblPrimoGiocatore = new System.Windows.Forms.Label();
            this.lblSecondoGiocatore = new System.Windows.Forms.Label();
            this.lblNickname2 = new System.Windows.Forms.Label();
            this.pbTornaIndietro = new System.Windows.Forms.PictureBox();
            this.pbFinalità = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbTornaIndietro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFinalità)).BeginInit();
            this.SuspendLayout();
            // 
            // tbNickname1
            // 
            this.tbNickname1.BackColor = System.Drawing.SystemColors.Window;
            this.tbNickname1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbNickname1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNickname1.ForeColor = System.Drawing.Color.LightGray;
            this.tbNickname1.Location = new System.Drawing.Point(251, 551);
            this.tbNickname1.MaxLength = 15;
            this.tbNickname1.Name = "tbNickname1";
            this.tbNickname1.Size = new System.Drawing.Size(591, 46);
            this.tbNickname1.TabIndex = 0;
            this.tbNickname1.Text = "Inserire il nickname...";
            this.tbNickname1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbNickname1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNickname1_KeyPress);
            // 
            // tbNickname2
            // 
            this.tbNickname2.BackColor = System.Drawing.SystemColors.Window;
            this.tbNickname2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbNickname2.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNickname2.ForeColor = System.Drawing.Color.LightGray;
            this.tbNickname2.Location = new System.Drawing.Point(1103, 551);
            this.tbNickname2.MaxLength = 15;
            this.tbNickname2.Name = "tbNickname2";
            this.tbNickname2.Size = new System.Drawing.Size(591, 46);
            this.tbNickname2.TabIndex = 1;
            this.tbNickname2.Text = "Inserire il nickname...";
            this.tbNickname2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbNickname2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbNickname2_KeyPress);
            // 
            // btnPronto1
            // 
            this.btnPronto1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPronto1.Font = new System.Drawing.Font("Microsoft Sans Serif", 39.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPronto1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnPronto1.Location = new System.Drawing.Point(361, 661);
            this.btnPronto1.Name = "btnPronto1";
            this.btnPronto1.Size = new System.Drawing.Size(302, 86);
            this.btnPronto1.TabIndex = 2;
            this.btnPronto1.Text = "Pronto";
            this.btnPronto1.UseVisualStyleBackColor = true;
            this.btnPronto1.Visible = false;
            this.btnPronto1.Click += new System.EventHandler(this.btPronto1_Click);
            // 
            // btnPronto2
            // 
            this.btnPronto2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPronto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 39.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPronto2.ForeColor = System.Drawing.Color.Violet;
            this.btnPronto2.Location = new System.Drawing.Point(1244, 661);
            this.btnPronto2.Name = "btnPronto2";
            this.btnPronto2.Size = new System.Drawing.Size(302, 86);
            this.btnPronto2.TabIndex = 3;
            this.btnPronto2.Text = "Pronto";
            this.btnPronto2.UseVisualStyleBackColor = true;
            this.btnPronto2.Visible = false;
            this.btnPronto2.Click += new System.EventHandler(this.btPronto2_Click);
            // 
            // lblNickname1
            // 
            this.lblNickname1.AutoSize = true;
            this.lblNickname1.BackColor = System.Drawing.Color.Transparent;
            this.lblNickname1.Font = new System.Drawing.Font("Microsoft Sans Serif", 60F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNickname1.ForeColor = System.Drawing.Color.White;
            this.lblNickname1.Location = new System.Drawing.Point(250, 369);
            this.lblNickname1.Name = "lblNickname1";
            this.lblNickname1.Size = new System.Drawing.Size(469, 91);
            this.lblNickname1.TabIndex = 4;
            this.lblNickname1.Text = "NICKNAME";
            // 
            // lblPrimoGiocatore
            // 
            this.lblPrimoGiocatore.AutoSize = true;
            this.lblPrimoGiocatore.BackColor = System.Drawing.Color.Transparent;
            this.lblPrimoGiocatore.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.lblPrimoGiocatore.ForeColor = System.Drawing.Color.White;
            this.lblPrimoGiocatore.Location = new System.Drawing.Point(295, 450);
            this.lblPrimoGiocatore.Name = "lblPrimoGiocatore";
            this.lblPrimoGiocatore.Size = new System.Drawing.Size(400, 46);
            this.lblPrimoGiocatore.TabIndex = 5;
            this.lblPrimoGiocatore.Text = "PRIMO GIOCATORE";
            // 
            // lblSecondoGiocatore
            // 
            this.lblSecondoGiocatore.AutoSize = true;
            this.lblSecondoGiocatore.BackColor = System.Drawing.Color.Transparent;
            this.lblSecondoGiocatore.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSecondoGiocatore.ForeColor = System.Drawing.Color.White;
            this.lblSecondoGiocatore.Location = new System.Drawing.Point(1094, 450);
            this.lblSecondoGiocatore.Name = "lblSecondoGiocatore";
            this.lblSecondoGiocatore.Size = new System.Drawing.Size(473, 46);
            this.lblSecondoGiocatore.TabIndex = 7;
            this.lblSecondoGiocatore.Text = "SECONDO GIOCATORE";
            // 
            // lblNickname2
            // 
            this.lblNickname2.AutoSize = true;
            this.lblNickname2.BackColor = System.Drawing.Color.Transparent;
            this.lblNickname2.Font = new System.Drawing.Font("Microsoft Sans Serif", 60F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNickname2.ForeColor = System.Drawing.Color.White;
            this.lblNickname2.Location = new System.Drawing.Point(1086, 369);
            this.lblNickname2.Name = "lblNickname2";
            this.lblNickname2.Size = new System.Drawing.Size(469, 91);
            this.lblNickname2.TabIndex = 6;
            this.lblNickname2.Text = "NICKNAME";
            // 
            // pbTornaIndietro
            // 
            this.pbTornaIndietro.BackColor = System.Drawing.Color.Transparent;
            this.pbTornaIndietro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbTornaIndietro.Image = ((System.Drawing.Image)(resources.GetObject("pbTornaIndietro.Image")));
            this.pbTornaIndietro.Location = new System.Drawing.Point(12, 12);
            this.pbTornaIndietro.Name = "pbTornaIndietro";
            this.pbTornaIndietro.Size = new System.Drawing.Size(101, 101);
            this.pbTornaIndietro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbTornaIndietro.TabIndex = 9;
            this.pbTornaIndietro.TabStop = false;
            this.pbTornaIndietro.Click += new System.EventHandler(this.pbTornaIndietro_Click);
            // 
            // pbFinalità
            // 
            this.pbFinalità.BackColor = System.Drawing.Color.Transparent;
            this.pbFinalità.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbFinalità.BackgroundImage")));
            this.pbFinalità.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbFinalità.Location = new System.Drawing.Point(1807, 12);
            this.pbFinalità.Name = "pbFinalità";
            this.pbFinalità.Size = new System.Drawing.Size(101, 107);
            this.pbFinalità.TabIndex = 11;
            this.pbFinalità.TabStop = false;
            this.pbFinalità.Click += new System.EventHandler(this.pbFinalità_Click);
            // 
            // FrmSelezionaNickname
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.pbFinalità);
            this.Controls.Add(this.pbTornaIndietro);
            this.Controls.Add(this.lblSecondoGiocatore);
            this.Controls.Add(this.lblNickname2);
            this.Controls.Add(this.lblPrimoGiocatore);
            this.Controls.Add(this.lblNickname1);
            this.Controls.Add(this.btnPronto2);
            this.Controls.Add(this.btnPronto1);
            this.Controls.Add(this.tbNickname2);
            this.Controls.Add(this.tbNickname1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1920, 1080);
            this.Name = "FrmSelezionaNickname";
            this.Text = "Final Ultimate Notes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmSelezionaNickname_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbTornaIndietro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFinalità)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbNickname1;
        private System.Windows.Forms.TextBox tbNickname2;
        private System.Windows.Forms.Button btnPronto1;
        private System.Windows.Forms.Button btnPronto2;
        private System.Windows.Forms.Label lblNickname1;
        private System.Windows.Forms.Label lblPrimoGiocatore;
        private System.Windows.Forms.Label lblSecondoGiocatore;
        private System.Windows.Forms.Label lblNickname2;
        private System.Windows.Forms.PictureBox pbTornaIndietro;
        private System.Windows.Forms.PictureBox pbFinalità;
    }
}

