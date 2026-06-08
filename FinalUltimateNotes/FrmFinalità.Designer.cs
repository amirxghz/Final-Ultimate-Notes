namespace FinalUltimateNotes
{
    partial class FrmFinalità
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFinalità));
            this.lblTitolo = new System.Windows.Forms.Label();
            this.pbTastiera = new System.Windows.Forms.PictureBox();
            this.rtbFinalità = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbTastiera)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitolo
            // 
            this.lblTitolo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitolo.AutoSize = true;
            this.lblTitolo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitolo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.lblTitolo.Location = new System.Drawing.Point(39, 63);
            this.lblTitolo.Name = "lblTitolo";
            this.lblTitolo.Size = new System.Drawing.Size(228, 37);
            this.lblTitolo.TabIndex = 0;
            this.lblTitolo.Text = "Come giocare";
            // 
            // pbTastiera
            // 
            this.pbTastiera.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pbTastiera.BackColor = System.Drawing.Color.Transparent;
            this.pbTastiera.Image = ((System.Drawing.Image)(resources.GetObject("pbTastiera.Image")));
            this.pbTastiera.Location = new System.Drawing.Point(561, 26);
            this.pbTastiera.Name = "pbTastiera";
            this.pbTastiera.Size = new System.Drawing.Size(371, 488);
            this.pbTastiera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbTastiera.TabIndex = 1;
            this.pbTastiera.TabStop = false;
            // 
            // rtbFinalità
            // 
            this.rtbFinalità.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rtbFinalità.BackColor = System.Drawing.Color.White;
            this.rtbFinalità.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbFinalità.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbFinalità.Location = new System.Drawing.Point(46, 107);
            this.rtbFinalità.Name = "rtbFinalità";
            this.rtbFinalità.ReadOnly = true;
            this.rtbFinalità.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbFinalità.Size = new System.Drawing.Size(509, 351);
            this.rtbFinalità.TabIndex = 2;
            this.rtbFinalità.Text = resources.GetString("rtbFinalità.Text");
            // 
            // FrmFinalità
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Controls.Add(this.rtbFinalità);
            this.Controls.Add(this.pbTastiera);
            this.Controls.Add(this.lblTitolo);
            this.Cursor = System.Windows.Forms.Cursors.Help;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.HelpButton = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(976, 579);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(976, 579);
            this.Name = "FrmFinalità";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Final Ultimate Notes";
            this.TopMost = true;
            this.HelpButtonClicked += new System.ComponentModel.CancelEventHandler(this.FrmFinalità_HelpButtonClicked);
            this.Load += new System.EventHandler(this.FrmFinalità_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmFinalità_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pbTastiera)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitolo;
        private System.Windows.Forms.PictureBox pbTastiera;
        private System.Windows.Forms.RichTextBox rtbFinalità;
    }
}