namespace FinalUltimateNotes
{
    partial class FrmRiepilogoPartita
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRiepilogoPartita));
            this.pbStarVincente = new System.Windows.Forms.PictureBox();
            this.pbGioca = new System.Windows.Forms.PictureBox();
            this.pbClassifica = new System.Windows.Forms.PictureBox();
            this.pbTornaIndietro = new System.Windows.Forms.PictureBox();
            this.lblGioca = new System.Windows.Forms.Label();
            this.pbStarPerdente = new System.Windows.Forms.PictureBox();
            this.lblGiocatoreVincente = new System.Windows.Forms.Label();
            this.lblGiocatorePerdente = new System.Windows.Forms.Label();
            this.lblEsci = new System.Windows.Forms.Label();
            this.pbEsci = new System.Windows.Forms.PictureBox();
            this.lblComboLunghezza1st = new System.Windows.Forms.Label();
            this.lblComboLunghezza2nd = new System.Windows.Forms.Label();
            this.lblPunteggio1st = new System.Windows.Forms.Label();
            this.lblPunteggio2nd = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbStarVincente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGioca)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbClassifica)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTornaIndietro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStarPerdente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEsci)).BeginInit();
            this.SuspendLayout();
            // 
            // pbStarVincente
            // 
            this.pbStarVincente.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.pbStarVincente, "pbStarVincente");
            this.pbStarVincente.Name = "pbStarVincente";
            this.pbStarVincente.TabStop = false;
            // 
            // pbGioca
            // 
            this.pbGioca.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.pbGioca, "pbGioca");
            this.pbGioca.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbGioca.Name = "pbGioca";
            this.pbGioca.TabStop = false;
            this.pbGioca.Click += new System.EventHandler(this.pbGioca_Click);
            // 
            // pbClassifica
            // 
            this.pbClassifica.BackColor = System.Drawing.Color.Transparent;
            this.pbClassifica.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.pbClassifica, "pbClassifica");
            this.pbClassifica.Name = "pbClassifica";
            this.pbClassifica.TabStop = false;
            this.pbClassifica.Click += new System.EventHandler(this.pbClassifica_Click);
            // 
            // pbTornaIndietro
            // 
            this.pbTornaIndietro.BackColor = System.Drawing.Color.Transparent;
            this.pbTornaIndietro.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.pbTornaIndietro, "pbTornaIndietro");
            this.pbTornaIndietro.Name = "pbTornaIndietro";
            this.pbTornaIndietro.TabStop = false;
            this.pbTornaIndietro.Click += new System.EventHandler(this.pbHome_Click);
            // 
            // lblGioca
            // 
            resources.ApplyResources(this.lblGioca, "lblGioca");
            this.lblGioca.BackColor = System.Drawing.Color.Transparent;
            this.lblGioca.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblGioca.ForeColor = System.Drawing.Color.White;
            this.lblGioca.Name = "lblGioca";
            this.lblGioca.Click += new System.EventHandler(this.lblGioca_Click);
            // 
            // pbStarPerdente
            // 
            this.pbStarPerdente.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.pbStarPerdente, "pbStarPerdente");
            this.pbStarPerdente.Name = "pbStarPerdente";
            this.pbStarPerdente.TabStop = false;
            // 
            // lblGiocatoreVincente
            // 
            resources.ApplyResources(this.lblGiocatoreVincente, "lblGiocatoreVincente");
            this.lblGiocatoreVincente.BackColor = System.Drawing.Color.Transparent;
            this.lblGiocatoreVincente.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblGiocatoreVincente.ForeColor = System.Drawing.Color.Black;
            this.lblGiocatoreVincente.Name = "lblGiocatoreVincente";
            // 
            // lblGiocatorePerdente
            // 
            resources.ApplyResources(this.lblGiocatorePerdente, "lblGiocatorePerdente");
            this.lblGiocatorePerdente.BackColor = System.Drawing.Color.Transparent;
            this.lblGiocatorePerdente.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblGiocatorePerdente.ForeColor = System.Drawing.Color.Black;
            this.lblGiocatorePerdente.Name = "lblGiocatorePerdente";
            // 
            // lblEsci
            // 
            resources.ApplyResources(this.lblEsci, "lblEsci");
            this.lblEsci.BackColor = System.Drawing.Color.Transparent;
            this.lblEsci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblEsci.ForeColor = System.Drawing.Color.Red;
            this.lblEsci.Name = "lblEsci";
            this.lblEsci.Click += new System.EventHandler(this.lblEsci_Click);
            // 
            // pbEsci
            // 
            this.pbEsci.BackColor = System.Drawing.Color.Transparent;
            this.pbEsci.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.pbEsci, "pbEsci");
            this.pbEsci.Name = "pbEsci";
            this.pbEsci.TabStop = false;
            this.pbEsci.Click += new System.EventHandler(this.pbEsci_Click);
            // 
            // lblComboLunghezza1st
            // 
            resources.ApplyResources(this.lblComboLunghezza1st, "lblComboLunghezza1st");
            this.lblComboLunghezza1st.BackColor = System.Drawing.Color.Transparent;
            this.lblComboLunghezza1st.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblComboLunghezza1st.ForeColor = System.Drawing.Color.Black;
            this.lblComboLunghezza1st.Name = "lblComboLunghezza1st";
            // 
            // lblComboLunghezza2nd
            // 
            resources.ApplyResources(this.lblComboLunghezza2nd, "lblComboLunghezza2nd");
            this.lblComboLunghezza2nd.BackColor = System.Drawing.Color.Transparent;
            this.lblComboLunghezza2nd.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblComboLunghezza2nd.ForeColor = System.Drawing.Color.Black;
            this.lblComboLunghezza2nd.Name = "lblComboLunghezza2nd";
            // 
            // lblPunteggio1st
            // 
            resources.ApplyResources(this.lblPunteggio1st, "lblPunteggio1st");
            this.lblPunteggio1st.BackColor = System.Drawing.Color.Transparent;
            this.lblPunteggio1st.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblPunteggio1st.ForeColor = System.Drawing.Color.Black;
            this.lblPunteggio1st.Name = "lblPunteggio1st";
            // 
            // lblPunteggio2nd
            // 
            resources.ApplyResources(this.lblPunteggio2nd, "lblPunteggio2nd");
            this.lblPunteggio2nd.BackColor = System.Drawing.Color.Transparent;
            this.lblPunteggio2nd.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblPunteggio2nd.ForeColor = System.Drawing.Color.Black;
            this.lblPunteggio2nd.Name = "lblPunteggio2nd";
            // 
            // FrmRiepilogoPartita
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::FinalUltimateNotes.Properties.Resources.RiepilogoPartita;
            this.Controls.Add(this.lblPunteggio2nd);
            this.Controls.Add(this.lblPunteggio1st);
            this.Controls.Add(this.lblComboLunghezza2nd);
            this.Controls.Add(this.lblComboLunghezza1st);
            this.Controls.Add(this.lblEsci);
            this.Controls.Add(this.pbEsci);
            this.Controls.Add(this.lblGiocatorePerdente);
            this.Controls.Add(this.lblGiocatoreVincente);
            this.Controls.Add(this.pbStarPerdente);
            this.Controls.Add(this.lblGioca);
            this.Controls.Add(this.pbTornaIndietro);
            this.Controls.Add(this.pbClassifica);
            this.Controls.Add(this.pbGioca);
            this.Controls.Add(this.pbStarVincente);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmRiepilogoPartita";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmRiepilogoPartita_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbStarVincente)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGioca)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbClassifica)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTornaIndietro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStarPerdente)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEsci)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbStarVincente;
        private System.Windows.Forms.PictureBox pbGioca;
        private System.Windows.Forms.PictureBox pbClassifica;
        private System.Windows.Forms.PictureBox pbTornaIndietro;
        private System.Windows.Forms.Label lblGioca;
        private System.Windows.Forms.PictureBox pbStarPerdente;
        private System.Windows.Forms.Label lblGiocatoreVincente;
        private System.Windows.Forms.Label lblGiocatorePerdente;
        private System.Windows.Forms.Label lblEsci;
        private System.Windows.Forms.PictureBox pbEsci;
        private System.Windows.Forms.Label lblComboLunghezza1st;
        private System.Windows.Forms.Label lblComboLunghezza2nd;
        private System.Windows.Forms.Label lblPunteggio1st;
        private System.Windows.Forms.Label lblPunteggio2nd;
    }
}