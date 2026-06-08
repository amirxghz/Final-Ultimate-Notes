using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalUltimateNotes
{
    public partial class FrmGiocatoreIniziale : Form
    {
        //variabili per la form
        #region Strutture dati

        Program.eGIOCATORE_INIZIALE _giocatoreIniziale;//enumeratore che indica quale giocatore inizia la partita
        bool _cambioForm = false; //booleano per controllare il cambio di form
        #endregion

        public FrmGiocatoreIniziale(Program.eGIOCATORE_INIZIALE giocatoreIniziale)
        {
            InitializeComponent();
            //memorizza il giocatore iniziale passato come parametro
            _giocatoreIniziale = giocatoreIniziale;
        }
        //funzioni e procedure usate nella form
        #region Metodi
        /// <summary>
        /// procedura che mostra la gif in base a quale giocatore deve scegliere
        /// </summary>
        /// <param name="eGIOCATORE_INIZIALE">enum che indica o il giocatore 1 o il giocatore 2</param>
        private void CambioImmaginePictureBox(Program.eGIOCATORE_INIZIALE eGIOCATORE_INIZIALE)
        {
            //se il primo giocatore inizia, mostra la sua GIF
            if (eGIOCATORE_INIZIALE == Program.eGIOCATORE_INIZIALE.PrimoGiocatore)
                pbGiocatoreIniziale.Image = Properties.Resources.PrimoGiocatoreInizialeGIF;
            //altrimenti mostra la GIF del secondo giocatore
            else
                pbGiocatoreIniziale.Image = Properties.Resources.SecondoGiocatoreInizialeGIF;
        }

        /// <summary>
        /// procedura che memorizza che entrambi i giocatori abbiano scelto
        /// </summary>
        private void MemorizzaSeEntrambiGiocatoriHannoScelto()
        {
            Program._numeroGiocatori++;//incrementa il numero di giocatori che hanno scelto
        }

        /// <summary>
        /// procedura che salva chi deve iniziare a selelzionare la Star
        /// </summary>
        /// <param name="eGIOCATORE_INIZIALE">enum che indica o il giocatore 1 o il giocatore 2</param>
        private void MemorizzaInizioGiocatore(Program.eGIOCATORE_INIZIALE eGIOCATORE_INIZIALE)
        {
            Program._giocatoreIniziale = eGIOCATORE_INIZIALE;//salva quale giocatore iniiza a scegliere
        }

        /// <summary>
        /// procedura che gestisce il cambio della form modificando la variabile bool
        /// </summary>
        private void GestisciCambioForm()
        {
            //inverte il valore del booleano per il cambio form
            _cambioForm = !_cambioForm;
            //se il booleano è true, procede con il cambio di form
            if (_cambioForm)
                CambiaForm();
        }

        /// <summary>
        /// procedura che permette il cmabio della form
        /// </summary>
        private void CambiaForm()
        {
            //inverte il booleano
            _cambioForm = !_cambioForm;

            //ferma il timer
            tmrSchermataAttiva.Stop();

            //nasconde la PictureBox
            pbGiocatoreIniziale.Visible = false;

            //rimuove l'immagine dalla PictureBox per liberare memoria
            pbGiocatoreIniziale.Image = null;

            //mostro la form per la selezione della star da parte del giocatore che tocca
            FrmSelezionaStar frmSelezionaStar = new FrmSelezionaStar();
            frmSelezionaStar.Show();
            frmSelezionaStar.TopMost = true; //mette la nuova form sempre in primo piano
            this.Close();
        }
        #endregion
        //eventi della form
        #region Eventi
        private void FrmGiocatoreIniziale_Load(object sender, EventArgs e)
        {
            //mette il focus sulla form corrente per poter poi premere i tasti dalla tastiera
            this.Focus();

            //imposta l'intervallo del timer a 2,5 secondi
            tmrSchermataAttiva.Interval = 2500;

            //abilita il timer
            tmrSchermataAttiva.Enabled = true;

            //memorizza quale giocatore inizia
            MemorizzaInizioGiocatore(_giocatoreIniziale);

            //incrementa il contatore dei giocatori che hanno scelto
            MemorizzaSeEntrambiGiocatoriHannoScelto();

            //cambia l'immagine della PictureBox in base al giocatore iniziale
            CambioImmaginePictureBox(_giocatoreIniziale);

            //avvia il timer
            tmrSchermataAttiva.Start();
        }
        private void tmrSchermataAttiva_Tick(object sender, EventArgs e)
        {
            GestisciCambioForm();//richiama la gestione per il cmabio della form
        }
        private void FrmGiocatoreIniziale_KeyDown(object sender, KeyEventArgs e)
        {
            GestisciCambioForm();//richiama la gestione per il cmabio della form
        }

        #endregion
    }
}