using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

//librerie che si occupano del font personalizzato per poterlo poi far vedere sui vari dispositivi senza averlo installato effettivamente nel pc
using System.Drawing.Text;
using System.IO;

namespace FinalUltimateNotes
{
    public partial class FrmFinalità : Form
    {
        PrivateFontCollection fonts = new PrivateFontCollection(); //collezione che si occupa di raccogliere un font personalizzato presente nelle risorse del progetto

        public FrmFinalità()
        {
            InitializeComponent();
        }
        //eventi della form
        #region Eventi
        private void FrmFinalità_Load(object sender, EventArgs e)
        {
            string fontPath = Path.Combine(Application.StartupPath, "Resources", "SpecialGothicExpandedOne-Regular.ttf");//definizione del percorso al file del font personalizzato 
            fonts.AddFontFile(fontPath);//registrazione del font nel sistema di gestione font dell'applicazione

            lblTitolo.Font = new Font(fonts.Families[0], 24, FontStyle.Bold);//modifica il font del titolo
        }

        private void FrmFinalità_HelpButtonClicked(object sender, CancelEventArgs e)
        {
            this.TopMost = false;//sposta in secondo piano la form per mostrare la presentazione
            //apre la presentazione pitch del gioco, in cui spieghiamo tutto il lavoro che c'è stato dietro, come abbiamo sviluppato il tutto
            Process.Start("https://www.canva.com/design/DAGZAztVe0M/ctET-QhYyeYC3K8VDtgUHQ/edit?utm_content=DAGZAztVe0M&utm_campaign=designshare&utm_medium=link2&utm_source=sharebutton");//ti manda alla pagina web
        }

        private void FrmFinalità_KeyDown(object sender, KeyEventArgs e)
        {
            //chiude la form quando viene premuto il tasto Escape
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }
        #endregion
    }
}
