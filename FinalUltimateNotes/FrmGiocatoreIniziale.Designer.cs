namespace FinalUltimateNotes
{
    partial class FrmGiocatoreIniziale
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGiocatoreIniziale));
            this.tmrSchermataAttiva = new System.Windows.Forms.Timer(this.components);
            this.pbGiocatoreIniziale = new System.Windows.Forms.PictureBox();
            this.lblInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbGiocatoreIniziale)).BeginInit();
            this.SuspendLayout();
            // 
            // tmrSchermataAttiva
            // 
            this.tmrSchermataAttiva.Interval = 2500;
            this.tmrSchermataAttiva.Tick += new System.EventHandler(this.tmrSchermataAttiva_Tick);
            // 
            // pbGiocatoreIniziale
            // 
            this.pbGiocatoreIniziale.BackColor = System.Drawing.Color.Transparent;
            this.pbGiocatoreIniziale.Cursor = System.Windows.Forms.Cursors.AppStarting;
            this.pbGiocatoreIniziale.InitialImage = null;
            this.pbGiocatoreIniziale.Location = new System.Drawing.Point(0, 0);
            this.pbGiocatoreIniziale.Name = "pbGiocatoreIniziale";
            this.pbGiocatoreIniziale.Size = new System.Drawing.Size(1920, 1080);
            this.pbGiocatoreIniziale.TabIndex = 2;
            this.pbGiocatoreIniziale.TabStop = false;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.BackColor = System.Drawing.Color.Black;
            this.lblInfo.Font = new System.Drawing.Font("Arial", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.ForeColor = System.Drawing.Color.White;
            this.lblInfo.Location = new System.Drawing.Point(553, 9);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(793, 44);
            this.lblInfo.TabIndex = 4;
            this.lblInfo.Text = "Premere un qualsiasi tasto per continuare...";
            // 
            // FrmGiocatoreIniziale
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.pbGiocatoreIniziale);
            this.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmGiocatoreIniziale";
            this.Text = "Final Ultimate Notes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmGiocatoreIniziale_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmGiocatoreIniziale_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pbGiocatoreIniziale)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pbGiocatoreIniziale;
        private System.Windows.Forms.Timer tmrSchermataAttiva;
        private System.Windows.Forms.Label lblInfo;
    }
}