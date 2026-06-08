namespace FinalUltimateNotes
{
    partial class FrmClassifica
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmClassifica));
            this.lvClassifica = new System.Windows.Forms.ListView();
            this.chGiocatore = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chPartiteGiocate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chVittorie = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chVittoriePercentuale = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblTitolo = new System.Windows.Forms.Label();
            this.cbOrdinaPer = new System.Windows.Forms.ComboBox();
            this.lblOrdinaPer = new System.Windows.Forms.Label();
            this.tbCerca = new System.Windows.Forms.TextBox();
            this.pbEliminaRicerca = new System.Windows.Forms.PictureBox();
            this.pbCercaGiocatore = new System.Windows.Forms.PictureBox();
            this.pbTipoOrdinamento = new System.Windows.Forms.PictureBox();
            this.pbLogoFUN = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbEliminaRicerca)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCercaGiocatore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTipoOrdinamento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoFUN)).BeginInit();
            this.SuspendLayout();
            // 
            // lvClassifica
            // 
            this.lvClassifica.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvClassifica.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chGiocatore,
            this.chPartiteGiocate,
            this.chVittorie,
            this.chVittoriePercentuale});
            this.lvClassifica.FullRowSelect = true;
            this.lvClassifica.GridLines = true;
            this.lvClassifica.HideSelection = false;
            this.lvClassifica.Location = new System.Drawing.Point(161, 93);
            this.lvClassifica.Name = "lvClassifica";
            this.lvClassifica.Size = new System.Drawing.Size(647, 400);
            this.lvClassifica.TabIndex = 0;
            this.lvClassifica.UseCompatibleStateImageBehavior = false;
            this.lvClassifica.View = System.Windows.Forms.View.Details;
            this.lvClassifica.Resize += new System.EventHandler(this.lvClassifica_Resize);
            // 
            // chGiocatore
            // 
            this.chGiocatore.Text = "Giocatore";
            this.chGiocatore.Width = 160;
            // 
            // chPartiteGiocate
            // 
            this.chPartiteGiocate.Text = "Partite Giocate";
            this.chPartiteGiocate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.chPartiteGiocate.Width = 160;
            // 
            // chVittorie
            // 
            this.chVittorie.Text = "Vittorie";
            this.chVittorie.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.chVittorie.Width = 160;
            // 
            // chVittoriePercentuale
            // 
            this.chVittoriePercentuale.Text = "% Vittorie";
            this.chVittoriePercentuale.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.chVittoriePercentuale.Width = 160;
            // 
            // lblTitolo
            // 
            this.lblTitolo.AutoSize = true;
            this.lblTitolo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitolo.ForeColor = System.Drawing.Color.White;
            this.lblTitolo.Location = new System.Drawing.Point(154, 53);
            this.lblTitolo.Name = "lblTitolo";
            this.lblTitolo.Size = new System.Drawing.Size(291, 37);
            this.lblTitolo.TabIndex = 1;
            this.lblTitolo.Text = "Classifica Globale";
            // 
            // cbOrdinaPer
            // 
            this.cbOrdinaPer.BackColor = System.Drawing.Color.White;
            this.cbOrdinaPer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbOrdinaPer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOrdinaPer.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOrdinaPer.ForeColor = System.Drawing.Color.Black;
            this.cbOrdinaPer.FormattingEnabled = true;
            this.cbOrdinaPer.Location = new System.Drawing.Point(12, 123);
            this.cbOrdinaPer.MaxDropDownItems = 4;
            this.cbOrdinaPer.Name = "cbOrdinaPer";
            this.cbOrdinaPer.Size = new System.Drawing.Size(134, 32);
            this.cbOrdinaPer.TabIndex = 3;
            this.cbOrdinaPer.SelectedIndexChanged += new System.EventHandler(this.cbOrdinaPer_SelectedIndexChanged);
            // 
            // lblOrdinaPer
            // 
            this.lblOrdinaPer.AutoSize = true;
            this.lblOrdinaPer.BackColor = System.Drawing.Color.Transparent;
            this.lblOrdinaPer.Font = new System.Drawing.Font("Arial", 15.75F);
            this.lblOrdinaPer.ForeColor = System.Drawing.Color.White;
            this.lblOrdinaPer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOrdinaPer.Location = new System.Drawing.Point(41, 93);
            this.lblOrdinaPer.Name = "lblOrdinaPer";
            this.lblOrdinaPer.Size = new System.Drawing.Size(114, 24);
            this.lblOrdinaPer.TabIndex = 4;
            this.lblOrdinaPer.Text = "Ordina per:";
            this.lblOrdinaPer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbCerca
            // 
            this.tbCerca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tbCerca.Font = new System.Drawing.Font("Arial", 15.75F);
            this.tbCerca.ForeColor = System.Drawing.Color.LightGray;
            this.tbCerca.Location = new System.Drawing.Point(577, 58);
            this.tbCerca.Name = "tbCerca";
            this.tbCerca.Size = new System.Drawing.Size(207, 32);
            this.tbCerca.TabIndex = 46;
            this.tbCerca.Text = "Giocatore...";
            this.tbCerca.TextChanged += new System.EventHandler(this.tbCerca_TextChanged);
            this.tbCerca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbCerca_KeyPress);
            // 
            // pbEliminaRicerca
            // 
            this.pbEliminaRicerca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbEliminaRicerca.BackColor = System.Drawing.Color.Transparent;
            this.pbEliminaRicerca.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbEliminaRicerca.Image = global::FinalUltimateNotes.Properties.Resources.EliminaIcon;
            this.pbEliminaRicerca.Location = new System.Drawing.Point(790, 63);
            this.pbEliminaRicerca.Name = "pbEliminaRicerca";
            this.pbEliminaRicerca.Size = new System.Drawing.Size(20, 20);
            this.pbEliminaRicerca.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbEliminaRicerca.TabIndex = 48;
            this.pbEliminaRicerca.TabStop = false;
            this.pbEliminaRicerca.Click += new System.EventHandler(this.pbEliminaRicerca_Click);
            // 
            // pbCercaGiocatore
            // 
            this.pbCercaGiocatore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbCercaGiocatore.BackColor = System.Drawing.Color.Transparent;
            this.pbCercaGiocatore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCercaGiocatore.Image = global::FinalUltimateNotes.Properties.Resources.CercaIcon;
            this.pbCercaGiocatore.Location = new System.Drawing.Point(541, 58);
            this.pbCercaGiocatore.Name = "pbCercaGiocatore";
            this.pbCercaGiocatore.Size = new System.Drawing.Size(30, 30);
            this.pbCercaGiocatore.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCercaGiocatore.TabIndex = 47;
            this.pbCercaGiocatore.TabStop = false;
            this.pbCercaGiocatore.Click += new System.EventHandler(this.pbCercaGiocatore_Click);
            // 
            // pbTipoOrdinamento
            // 
            this.pbTipoOrdinamento.BackColor = System.Drawing.Color.Transparent;
            this.pbTipoOrdinamento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbTipoOrdinamento.Image = global::FinalUltimateNotes.Properties.Resources.OrdinamentoDecrescenteIcon;
            this.pbTipoOrdinamento.Location = new System.Drawing.Point(5, 87);
            this.pbTipoOrdinamento.Name = "pbTipoOrdinamento";
            this.pbTipoOrdinamento.Size = new System.Drawing.Size(30, 30);
            this.pbTipoOrdinamento.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbTipoOrdinamento.TabIndex = 5;
            this.pbTipoOrdinamento.TabStop = false;
            this.pbTipoOrdinamento.Click += new System.EventHandler(this.pbTipoOrdinamento_Click);
            // 
            // pbLogoFUN
            // 
            this.pbLogoFUN.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbLogoFUN.BackColor = System.Drawing.Color.Transparent;
            this.pbLogoFUN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbLogoFUN.Image = ((System.Drawing.Image)(resources.GetObject("pbLogoFUN.Image")));
            this.pbLogoFUN.Location = new System.Drawing.Point(864, -11);
            this.pbLogoFUN.Name = "pbLogoFUN";
            this.pbLogoFUN.Size = new System.Drawing.Size(100, 100);
            this.pbLogoFUN.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbLogoFUN.TabIndex = 2;
            this.pbLogoFUN.TabStop = false;
            this.pbLogoFUN.Click += new System.EventHandler(this.pbLogoFUN_Click);
            // 
            // FrmClassifica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Controls.Add(this.pbEliminaRicerca);
            this.Controls.Add(this.pbCercaGiocatore);
            this.Controls.Add(this.tbCerca);
            this.Controls.Add(this.pbTipoOrdinamento);
            this.Controls.Add(this.cbOrdinaPer);
            this.Controls.Add(this.lblOrdinaPer);
            this.Controls.Add(this.pbLogoFUN);
            this.Controls.Add(this.lblTitolo);
            this.Controls.Add(this.lvClassifica);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.MaximumSize = new System.Drawing.Size(1920, 1080);
            this.MinimumSize = new System.Drawing.Size(976, 579);
            this.Name = "FrmClassifica";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Final Ultimate Notes";
            this.Load += new System.EventHandler(this.FrmClassifica_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmClassifica_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pbEliminaRicerca)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCercaGiocatore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTipoOrdinamento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoFUN)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvClassifica;
        private System.Windows.Forms.ColumnHeader chGiocatore;
        private System.Windows.Forms.ColumnHeader chPartiteGiocate;
        private System.Windows.Forms.ColumnHeader chVittorie;
        private System.Windows.Forms.ColumnHeader chVittoriePercentuale;
        private System.Windows.Forms.Label lblTitolo;
        private System.Windows.Forms.PictureBox pbLogoFUN;
        private System.Windows.Forms.ComboBox cbOrdinaPer;
        private System.Windows.Forms.Label lblOrdinaPer;
        private System.Windows.Forms.PictureBox pbTipoOrdinamento;
        private System.Windows.Forms.TextBox tbCerca;
        private System.Windows.Forms.PictureBox pbCercaGiocatore;
        private System.Windows.Forms.PictureBox pbEliminaRicerca;
    }
}