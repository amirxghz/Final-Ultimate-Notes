using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Media;//libreria per i suoni

namespace FinalUltimateNotes
{
    public partial class FrmGiocoInPausa : Form
    {
        System.Media.SoundPlayer _playerSoundEffectBottoneSelezionato = new System.Media.SoundPlayer(); //Player per riprodurre il suono quando si clicca sui pulsanti
        public FrmGiocoInPausa()
        {
            InitializeComponent();
        }
        //Funzioni e procedure utilizzate nella from
        #region Metodi
        /// <summary>
        /// resetta le scelte dei personaggi di entrambi i giocatori
        /// li riporta allo stato "nessuno selezionato"
        /// </summary>
        private void ResetScelteStarDaiGiocatori()
        {
            //azzero la selezione dei personaggi per entrambi i giocatori
            Program._personaggioSceltoPrimoGiocatore = Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.NessunoPrimoGiocatore;
            Program._personaggioSceltoSecondoGiocatore = Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.NessunoSecondoGiocatore;
        }

        /// <summary>
        /// resetta i punteggi combo massimi raggiunti dai giocatori
        /// li riporta a zero
        /// </summary>
        private void ResetComboMax()
        {
            Program._comboMaxPrimoGiocatore = 0;
            Program._comboMaxSecondoGiocatore = 0;
        }

        /// <summary>
        /// resetta tutte le personalizzazioni di gioco ai valori di default
        /// include background, musica e durata partita
        /// </summary>
        private void ResetPersonalizzazione()
        {
            //riporto alle impostazioni di default
            Program._backgroundScelta = Program.eBACKGROUND.Palcoscenico;      //sfondo default
            Program._musicaScelta = Program.eMUSICA.AggressiveVibes;           //musica default
            Program._timerScelto = Program.eDURATA_PARTITA.Blitz;              //durata default
        }

        /// <summary>
        /// rende nuovamente visibili/selezionabili tutti i personaggi
        /// utile se alcuni erano stati bloccati durante il gioco
        /// </summary>
        private void RendiVisibiliScelteStar()
        {
            //rendo tutti i personaggi nuovamente selezionabili
            Program._visibilitàSceltaMilo = true;
            Program._visibilitàSceltaLilKodi = true;
            Program._visibilitàSceltaKali = true;
            Program._visibilitàSceltaDuskell = true;
        }

        /// <summary>
        /// cancella tutti i nomi dei giocatori e le informazioni sulla partita
        /// include nomi giocatori e risultati della partita precedente
        /// </summary>
        private void ResetNickname()
        {
            //cancello i nomi dei giocatori
            Program._nomePrimoGiocatore = String.Empty;
            Program._nomeSecondoGiocatore = String.Empty;

            //cancello anche i risultati della partita precedente
            Program._nomeGiocatoreVincente = String.Empty;
            Program._nomeGiocatorePerdente = String.Empty;
        }

        /// <summary>
        /// gestisce il click sull'icona del volume
        /// attiva/disattiva la musica di sottofondo
        /// </summary>
        private void pbVolumeAttivato_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone(); //suono del click
            AttivaDisattivaVolume(); //cambio lo stato del volume
        }

        /// <summary>
        /// metodo che gestisce l'attivazione/disattivazione della musica
        /// cambia sia l'icona che lo stato interno del gioco
        /// </summary>
        private void AttivaDisattivaVolume()
        {
            //controllo lo stato attuale e cambio di conseguenza
            if (Program._musicaAttivata) //se la musica è attivata
                pbVolumeAttivato.Image = Properties.Resources.MusicaOFF; //la disattivo visivamente
            else
                pbVolumeAttivato.Image = Properties.Resources.MusicaON;  //la attivo visivamente

            //inverto il booleano per cambiare effettivamente lo stato della musica
            Program._musicaAttivata = !Program._musicaAttivata;
        }

        /// <summary>
        /// gestisce la pressione di tasti sulla form
        /// permette di riprendere il gioco con Space, Escape o Enter
        /// </summary>
        private void FrmGiocoInPausa_KeyDown(object sender, KeyEventArgs e)
        {
            //controllo se è stato premuto uno dei tasti per riprendere il gioco
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Escape || e.KeyCode == Keys.Enter)
            {
                Program._giocoInPausa = false; //tolgo la pausa
                this.Close(); //chiudo la form per tornare al gioco
            }
        }
        /// <summary>
        /// imposta l'icona del volume in base allo stato attuale della musica
        /// </summary>
        private void FrmGiocoInPausa_Load(object sender, EventArgs e)
        {
            //controllo se la musica è attivata e imposto l'icona di conseguenza
            if (Program._musicaAttivata)
                pbVolumeAttivato.Image = Properties.Resources.MusicaON;  //icona volume acceso
            else
                pbVolumeAttivato.Image = Properties.Resources.MusicaOFF; //icona volume spento
        }

        /// <summary>
        /// metodo che riproduce il suono quando si clicca su un pulsante
        /// fornisce feedback audio all'utente per migliorare l'esperienza
        /// </summary>
        private void RiproduciSuonoBottone()
        {
            //carico il file audio dalle risorse e lo riproduco
            _playerSoundEffectBottoneSelezionato = new SoundPlayer(Properties.Resources.SoundEffectButton);
            _playerSoundEffectBottoneSelezionato.Play();
        }

        /// <summary>
        /// gestisce il click sul pulsante "Abbandona Partita"
        /// chiede conferma all'utente prima di chiudere completamente il gioco
        /// </summary>
        private void pbAbbandonaPartita_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone(); //riproduco il suono del click
            EsciDalGioco();//esce dal gioco
        }
        /// <summary>
        /// procdura per uscire dal gicoo
        /// </summary>
        private void EsciDalGioco()
        {
            //mostro un messaggio di conferma prima di chiudere tutto
            DialogResult dr = MessageBox.Show("Stai per abbandonare la partita e chiudere Final Ultimate Notes, Procedere?", "Chiudi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
                Application.Exit(); //chiudo completamente l'applicazione
        }
        #endregion
        //eventi scatenati nella form
        #region Eventi
        private void pbRiprendiPartita_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone(); //feedback audio
            Program._giocoInPausa = false; //rendo il booleano del gioco in pausa falso perchè si è tornati a giocare 
            this.Close(); //chiudo la form di pausa per tornare al gioco
        }

        private void pbFinalità_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone(); //suono del click

            //apro la form con le finalità del gioco
            FrmFinalità frmFinalità = new FrmFinalità();
            frmFinalità.ShowDialog();
            frmFinalità.TopMost = true; //la tengo sempre in primo piano
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone(); //feedback audio

            //chiedo conferma prima di tornare alla lobby 
            DialogResult dr = MessageBox.Show("Stai tornando alla lobby, Procedere?", "Ritorno alla Lobby", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Program._tornaAllaHome = true; //imposto il booleano a true per tornare alla home

                //eseguo tutti i reset necessari per pulire lo stato di gioco
                ResetScelteStarDaiGiocatori(); //reset personaggi scelti
                ResetComboMax();               //reset punteggi combo
                ResetPersonalizzazione();      //reset impostazioni grafiche/audio
                RendiVisibiliScelteStar();     //rendo di nuovo visibili tutti i personaggi
                ResetNickname();               //cancello i nomi dei giocatori

                //riattivo la musica per default
                Program._musicaAttivata = true;
                pbVolumeAttivato.Image = Properties.Resources.MusicaON;

                this.Close(); //chiudo la form di pausa
            }
        }
        #endregion
    }
}