using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//librerie che si occupano del font personalizzato per poterlo poi far vedere sui vari dispositivi senza averlo installato effettivamente nel pc
using System.Drawing.Text;
using System.IO;

using System.Media;//libreria per festire effetti sonori

namespace FinalUltimateNotes
{
    public partial class FrmGioco : Form
    {
        //variabile per la form
        #region Strutture dati
        bool _partitaInCorso = true;//Booleano per controllare se la partita è in corso
        int _offsetY = 50;//Offset Y per il movimento delle frecce
        int _comboPuntiPrimoGiocatore = 0;//Combo punti per il primo giocatore
        int _comboPuntiSecondoGiocatore = 0;//Combo punti per il secondo giocatore
        int _maxComboPuntiPrimoGiocatore = 0;//Massima combo raggiunta dal primo giocatore
        int _maxComboPuntiSecondoGiocatore = 0;//Massima combo raggiunta dal secondo giocatore

        PictureBox _frecciaCorrentePrimoGiocatore; //PictureBox della freccia attualmente attiva per il primo giocatore
        int _posizioneFrecciaAsseXPrimoGiocatore;//Posizione X della freccia del primo giocatore
        PictureBox _frecciaCorrenteSecondoGiocatore;//PictureBox della freccia attualmente attiva per il secondo giocatore
        int _posizioneFrecciaAsseXSecondoGiocatore;//Posizione X della freccia del secondo giocatore
        Random rnd = new Random();//Generatore di numeri casuali per controllare che freccia far generale
        System.Media.SoundPlayer _playerMusica = new System.Media.SoundPlayer();//Player per la riproduzione della musica
        int _durataPartita = 120; //Durata della partita in secondi
        bool _mostraFrecceIndicative = true; //booleano per mostrare le frecce indicative all'inizio
        PrivateFontCollection fonts = new PrivateFontCollection();//collezione che si occupa di raccogliere un font personalizzato presente nelle risorse del progetto   
        enum eSTATO_STAR//Enumerazione per definire lo stato emotivo delle stelle
        {
            statoTristeStar,
            statoNormaleStar,
            statoFeliceStar
        }
        #endregion

        public FrmGioco()
        {
            InitializeComponent();
        }

        //funzioni e procedure usate nella form
        #region Metodi
        /// <summary>
        /// Procedura per visualizzare la stella scelta dal giocatore e impostare l'icona corrispondente
        /// </summary>
        /// <param name="personaggioSceltoDalGiocatore">indica quale star viene scelta</param>
        /// <param name="starSceltaMilo">indica se l'utente ha scelto milo</param>
        /// <param name="pbMilo">immagine di milo</param>
        /// <param name="starSceltaLilKodi">indica se l'utente ha scelto lilkodi</param>
        /// <param name="pbLilKodi">immagine di lilkodi</param>
        /// <param name="starSceltaKali">indica se l'utente ha scelto kali</param>
        /// <param name="pbKali">immagine di kali</param>
        /// <param name="starSceltaDuskell">indica se l'utente ha scelto duskell</param>
        /// <param name="pbDuskell">immagine di duskell</param>
        private void VisualizzazioneStarDelGiocatore(object personaggioSceltoDalGiocatore,
                                                    object starSceltaMilo, PictureBox pbMilo,
                                                    object starSceltaLilKodi, PictureBox pbLilKodi,
                                                    object starSceltaKali, PictureBox pbKali,
                                                    object starSceltaDuskell, PictureBox pbDuskell)
        {
            if (personaggioSceltoDalGiocatore.Equals(starSceltaMilo))
            {
                //Mostra Milo e imposta la sua icona
                pbMilo.Visible = true;
                if (personaggioSceltoDalGiocatore.Equals(Program._personaggioSceltoPrimoGiocatore))
                    pbIconaStarPrimoGiocatore.Image = Properties.Resources.milo_emote;
                else
                    pbIconaStarSecondoGiocatore.Image = Properties.Resources.milo_emote;
            }
            else if (personaggioSceltoDalGiocatore.Equals(starSceltaLilKodi))
            {
                //Mostra Lil Kodi e imposta la sua icona
                pbLilKodi.Visible = true;
                if (personaggioSceltoDalGiocatore.Equals(Program._personaggioSceltoPrimoGiocatore))
                    pbIconaStarPrimoGiocatore.Image = Properties.Resources.lil_kodi_emote;
                else
                    pbIconaStarSecondoGiocatore.Image = Properties.Resources.lil_kodi_emote;
            }
            else if (personaggioSceltoDalGiocatore.Equals(starSceltaKali))
            {
                //Mostra Kali e imposta la sua icona
                pbKali.Visible = true;
                if (personaggioSceltoDalGiocatore.Equals(Program._personaggioSceltoPrimoGiocatore))
                    pbIconaStarPrimoGiocatore.Image = Properties.Resources.kali_emote;
                else
                    pbIconaStarSecondoGiocatore.Image = Properties.Resources.kali_emote;
            }
            else if (personaggioSceltoDalGiocatore.Equals(starSceltaDuskell))
            {
                //Mostra Duskell e imposta la sua icona
                pbDuskell.Visible = true;
                if (personaggioSceltoDalGiocatore.Equals(Program._personaggioSceltoPrimoGiocatore))
                    pbIconaStarPrimoGiocatore.Image = Properties.Resources.duskell_emote;
                else
                    pbIconaStarSecondoGiocatore.Image = Properties.Resources.duskell_emote;
            }
        }


        /// <summary>
        /// Proceduera per selezionare casualmente le frecce per entrambi i giocatori
        /// </summary>
        private void SelezionaFrecciaRandom()
        {
            //Incrementa l'offset Y per aumentare gradualmente la velocità
            _offsetY += 1;

            //Genera numeri casuali per le frecce di entrambi i giocatori
            int _numeroFrecciaPrimoGiocatore = rnd.Next(1, 5);
            int _numeroFrecciaSecondoGiocatore = rnd.Next(1, 5);

            //Aggiorna le frecce per il primo giocatore
            AggiornaFreccia(_numeroFrecciaPrimoGiocatore,
                             ref _frecciaCorrentePrimoGiocatore,
                             ref _posizioneFrecciaAsseXPrimoGiocatore,
                             pbFrecciaSxPrimoGiocatore,
                             pbFrecciaGiuPrimoGiocatore,
                             pbFrecciaSuPrimoGiocatore,
                             pbFrecciaDxPrimoGiocatore,
                             74, 284, 492, 704);

            //Aggiorna le frecce per il secondo giocatore
            AggiornaFreccia(_numeroFrecciaSecondoGiocatore,
                            ref _frecciaCorrenteSecondoGiocatore,
                            ref _posizioneFrecciaAsseXSecondoGiocatore,
                            pbFrecciaSxSecondoGiocatore,
                            pbFrecciaGiuSecondoGiocatore,
                            pbFrecciaSuSecondoGiocatore,
                            pbFrecciaDxSecondoGiocatore,
                            1049, 1258, 1466, 1678);

            //Posiziona e mostra le frecce nella parte bassa dello schermo
            _frecciaCorrentePrimoGiocatore.Location = new Point(_posizioneFrecciaAsseXPrimoGiocatore, 1050);
            _frecciaCorrentePrimoGiocatore.Visible = true;

            _frecciaCorrenteSecondoGiocatore.Location = new Point(_posizioneFrecciaAsseXSecondoGiocatore, 1050);
            _frecciaCorrenteSecondoGiocatore.Visible = true;
        }
        /// <summary>
        /// procedura per assegnare 
        /// </summary>
        private void DefinisciTagFrecce()
        {
            pbFrecciaSxPrimoGiocatore.Tag = "SX";
            pbFrecciaGiuPrimoGiocatore.Tag = "GIU";
            pbFrecciaSuPrimoGiocatore.Tag = "SU";
            pbFrecciaDxPrimoGiocatore.Tag = "DX";

            pbFrecciaSxSecondoGiocatore.Tag = "SX";
            pbFrecciaGiuSecondoGiocatore.Tag = "GIU";
            pbFrecciaSuSecondoGiocatore.Tag = "SU";
            pbFrecciaDxSecondoGiocatore.Tag = "DX";
        }

        /// <summary>
        /// Procedura per aggiornare la freccia attiva e la sua posizione X in base al numero casuale
        /// </summary>
        /// <param name="numeroFreccia">indica il numero della freccia, ogni numero rispecchia la posizione</param>
        /// <param name="frecciaCorrente">immagine della freccia che sta scorrendo</param>
        /// <param name="posizioneFrecciaAsseX">posizione nell'asse x, orizzontale</param>
        /// <param name="pbFrecciaSx">immagine della freccia  che punta a sinistra</param>
        /// <param name="pbFrecciaGiu">immagine della freccia  che punta in basso</param>
        /// <param name="pbFrecciaSu">immagine della freccia  che punta in alto</param>
        /// <param name="pbFrecciaDx">immagine della freccia  che punta a destra</param>
        /// <param name="posizioneSx">posizione della freccia di riferimento</param>
        /// <param name="posizioneGiu">posizione della freccia di riferimento</param>
        /// <param name="posizioneSu">posizione della freccia di riferimento</param>
        /// <param name="posizioneDx">posizione della freccia di riferimento</param>
        private void AggiornaFreccia(int numeroFreccia, ref PictureBox frecciaCorrente, ref int posizioneFrecciaAsseX, PictureBox pbFrecciaSx, PictureBox pbFrecciaGiu, PictureBox pbFrecciaSu, PictureBox pbFrecciaDx, int posizioneSx, int posizioneGiu, int posizioneSu, int posizioneDx)
        {
            switch (numeroFreccia)
            {
                case 1:
                    //Freccia sinistra
                    frecciaCorrente = pbFrecciaSx;
                    posizioneFrecciaAsseX = posizioneSx;
                    break;
                case 2:
                    //Freccia giù
                    frecciaCorrente = pbFrecciaGiu;
                    posizioneFrecciaAsseX = posizioneGiu;
                    break;
                case 3:
                    //Freccia su
                    frecciaCorrente = pbFrecciaSu;
                    posizioneFrecciaAsseX = posizioneSu;
                    break;
                case 4:
                    //Freccia destra
                    frecciaCorrente = pbFrecciaDx;
                    posizioneFrecciaAsseX = posizioneDx;
                    break;
            }
        }

        /// <summary>
        /// Procedura per controllare se una freccia è uscita dallo schermo e gestire la perdita della combo
        /// </summary>
        /// <param name="freccia">immagine della freccia</param>
        /// <param name="posizioneFrecciaAsseX">posizione della freccia nell'asse x</param>
        private void ControlloFreccia(PictureBox freccia, int posizioneFrecciaAsseX)
        {
            if (freccia != null && freccia.Visible)
            {
                //Se la freccia è uscita dalla parte superiore dello schermo
                if (freccia.Location.Y <= 0)
                {
                    freccia.Visible = false;

                    if (freccia == _frecciaCorrentePrimoGiocatore)
                    {
                        //Reset combo primo giocatore
                        _comboPuntiPrimoGiocatore = 0;
                        lblComboPrimoGiocatore.Visible = false;
                        ImpostaStatoStar(Program.eGIOCATORE_INIZIALE.PrimoGiocatore, _comboPuntiPrimoGiocatore);
                    }
                    else if (freccia == _frecciaCorrenteSecondoGiocatore)
                    {
                        //Reset combo secondo giocatore
                        _comboPuntiSecondoGiocatore = 0;
                        lblComboSecondoGiocatore.Visible = false;
                        ImpostaStatoStar(Program.eGIOCATORE_INIZIALE.SecondoGiocatore, _comboPuntiSecondoGiocatore);
                    }
                }
            }
        }

        /// <summary>
        /// Proceduera per impostare lo stato emotivo delle Star in base ai punti combo
        /// </summary>
        /// <param name="giocatore">indica quale giocatore</param>
        /// <param name="comboPunti">indica il numero di combo</param>
        private void ImpostaStatoStar(Program.eGIOCATORE_INIZIALE giocatore, int comboPunti)
        {
            eSTATO_STAR statoStar;
            switch (comboPunti)
            {
                case 0:
                    //Nessuna combo - Star triste
                    statoStar = eSTATO_STAR.statoTristeStar;
                    break;
                case 1:
                case 2:
                    //Combo bassa - Star normale
                    statoStar = eSTATO_STAR.statoNormaleStar;
                    break;
                default:
                    //Combo alta - Star felice
                    statoStar = eSTATO_STAR.statoFeliceStar;
                    break;
            }

            StatoStar(giocatore, statoStar);
        }

        /// <summary>
        /// Procedura che gestisce lo stato delle star per entrambi i giocatori
        /// </summary>
        /// <param name="giocatore">indica quale giocatore (primo o secondo)</param>
        /// <param name="statoStar">indica in che stato è la star (felice, triste o normale)</param>
        private void StatoStar(Program.eGIOCATORE_INIZIALE giocatore, eSTATO_STAR statoStar)
        {
            switch (giocatore)
            {
                case Program.eGIOCATORE_INIZIALE.PrimoGiocatore:
                    // Gestione primo giocatore
                    switch (Program._personaggioSceltoPrimoGiocatore)
                    {
                        case Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.MiloPrimoGiocatore:
                            switch (statoStar)
                            {
                                case eSTATO_STAR.statoFeliceStar:
                                    pbMiloPrimoGiocatore.Image = Properties.Resources.milo_felice;
                                    break;
                                case eSTATO_STAR.statoTristeStar:
                                    pbMiloPrimoGiocatore.Image = Properties.Resources.milo_triste;
                                    break;
                                case eSTATO_STAR.statoNormaleStar:
                                    pbMiloPrimoGiocatore.Image = Properties.Resources.MiloPrimoGiocatore;
                                    break;
                            }
                            break;

                        case Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.DuskellPrimoGiocatore:
                            switch (statoStar)
                            {
                                case eSTATO_STAR.statoFeliceStar:
                                    pbDuskellPrimoGiocatore.Image = Properties.Resources.duskell_felice;
                                    break;
                                case eSTATO_STAR.statoTristeStar:
                                    pbDuskellPrimoGiocatore.Image = Properties.Resources.duskell_triste;
                                    break;
                                case eSTATO_STAR.statoNormaleStar:
                                    pbDuskellPrimoGiocatore.Image = Properties.Resources.DuskellPrimoSecondoGiocatore;
                                    break;
                            }
                            break;

                        case Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.LilKodiPrimoGiocatore:
                            switch (statoStar)
                            {
                                case eSTATO_STAR.statoFeliceStar:
                                    pbLilKodiPrimoGiocatore.Image = Properties.Resources.lil_kodi_felice;
                                    break;
                                case eSTATO_STAR.statoTristeStar:
                                    pbLilKodiPrimoGiocatore.Image = Properties.Resources.lil_kodi_triste;
                                    break;
                                case eSTATO_STAR.statoNormaleStar:
                                    pbLilKodiPrimoGiocatore.Image = Properties.Resources.LilKodiPrimoGiocatore;
                                    break;
                            }
                            break;

                        default:
                            //Caso Kali primo giocatore
                            switch (statoStar)
                            {
                                case eSTATO_STAR.statoFeliceStar:
                                    pbKaliPrimoGiocatore.Image = Properties.Resources.kali_felice;
                                    break;
                                case eSTATO_STAR.statoTristeStar:
                                    pbKaliPrimoGiocatore.Image = Properties.Resources.kali_triste;
                                    break;
                                case eSTATO_STAR.statoNormaleStar:
                                    pbKaliPrimoGiocatore.Image = Properties.Resources.KaliPrimoGiocatore;
                                    break;
                            }
                            break;
                    }
                    break;

                default:
                    // Gestione secondo giocatore
                    switch (Program._personaggioSceltoSecondoGiocatore)
                    {
                        case Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.MiloSecondoGiocatore:
                            switch (statoStar)
                            {
                                case eSTATO_STAR.statoFeliceStar:
                                    pbMiloSecondoGiocatore.Image = Properties.Resources.milo_felice;
                                    break;
                                case eSTATO_STAR.statoTristeStar:
                                    pbMiloSecondoGiocatore.Image = Properties.Resources.milo_triste;
                                    break;
                                case eSTATO_STAR.statoNormaleStar:
                                    pbMiloSecondoGiocatore.Image = Properties.Resources.MiloSecondoGiocatore;
                                    break;
                            }
                            break;

                        case Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.DuskellSecondoGiocatore:
                            switch (statoStar)
                            {
                                case eSTATO_STAR.statoFeliceStar:
                                    pbDuskellSecondoGiocatore.Image = Properties.Resources.duskell_felice;
                                    break;
                                case eSTATO_STAR.statoTristeStar:
                                    pbDuskellSecondoGiocatore.Image = Properties.Resources.duskell_triste;
                                    break;
                                case eSTATO_STAR.statoNormaleStar:
                                    pbDuskellSecondoGiocatore.Image = Properties.Resources.DuskellPrimoSecondoGiocatore;
                                    break;
                            }
                            break;

                        case Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.LilKodiSecondoGiocatore:
                            switch (statoStar)
                            {
                                case eSTATO_STAR.statoFeliceStar:
                                    pbLilKodiSecondoGiocatore.Image = Properties.Resources.lil_kodi_felice;
                                    break;
                                case eSTATO_STAR.statoTristeStar:
                                    pbLilKodiSecondoGiocatore.Image = Properties.Resources.lil_kodi_triste;
                                    break;
                                case eSTATO_STAR.statoNormaleStar:
                                    pbLilKodiSecondoGiocatore.Image = Properties.Resources.LilKodiSecondoGiocatore;
                                    break;
                            }
                            break;

                        default:
                            //Caso Kali secondo giocatore
                            switch (statoStar)
                            {
                                case eSTATO_STAR.statoFeliceStar:
                                    pbKaliSecondoGiocatore.Image = Properties.Resources.kali_felice;
                                    break;
                                case eSTATO_STAR.statoTristeStar:
                                    pbKaliSecondoGiocatore.Image = Properties.Resources.kali_triste;
                                    break;
                                case eSTATO_STAR.statoNormaleStar:
                                    pbKaliSecondoGiocatore.Image = Properties.Resources.KaliSecondoGiocatore;
                                    break;
                            }
                            break;
                    }
                    break;
            }
        }
        /// <summary>
        /// Procedura per gestire la pressione di un tasto specifico per un giocatore 
        /// </summary>
        /// <param name="frecciaSu">tasto dalla tastiera che indica la freccia, sia W che ⬆️</param>
        /// <param name="frecciaSx">tasto dalla tastiera che indica la freccia, sia A che ⬅️</param>
        /// <param name="frecciaGiu">tasto dalla tastiera che indica la freccia, sia S che ⬇️</param>
        /// <param name="frecciaDx">tasto dalla tastiera che indica la freccia, sia D che ➡️</param>
        /// <param name="pbFrecciaSu">immagine della freccia</param>
        /// <param name="pbFrecciaSx">immagine della freccia</param>
        /// <param name="pbFrecciaGiu">immagine della freccia</param>
        /// <param name="pbFrecciaDx">immagine della freccia</param>
        /// <param name="frecciaCorrente">immagine della freccia corrente</param>
        /// <param name="giocatore">enum che indica il giocatore selezionato</param>
        /// <param name="e"></param>
        private void TastoPremuto(Keys frecciaSu, Keys frecciaSx, Keys frecciaGiu, Keys frecciaDx,
                                 PictureBox pbFrecciaSu, PictureBox pbFrecciaSx, PictureBox pbFrecciaGiu, PictureBox pbFrecciaDx,
                                 PictureBox frecciaCorrente, Program.eGIOCATORE_INIZIALE giocatore, KeyEventArgs e)
        {
            if (e.KeyCode == frecciaSu)
                GestisciPunteggio(pbFrecciaSu, frecciaCorrente, 20, 110, giocatore);
            else if (e.KeyCode == frecciaSx)
                GestisciPunteggio(pbFrecciaSx, frecciaCorrente, 20, 110, giocatore);
            else if (e.KeyCode == frecciaGiu)
                GestisciPunteggio(pbFrecciaGiu, frecciaCorrente, 20, 110, giocatore);
            else if (e.KeyCode == frecciaDx)
                GestisciPunteggio(pbFrecciaDx, frecciaCorrente, 20, 110, giocatore);
        }

        /// <summary>
        /// Procedura per gestire il punteggio quando un giocatore preme un tasto
        /// </summary>
        /// <param name="frecciaInputTipo">indica quale pulsante hai premuto</param>
        /// <param name="frecciaCorrente">freccia selezionata</param>
        /// <param name="rangeMin">quanti più in basso si convalida il punto rispetto alla freccia di riferimento</param>
        /// <param name="rangeMax">quanti più in alto si convalida il punto rispetto alla freccia di riferimento</param>
        /// <param name="giocatore">indica il giocatore selezionato</param>
        private void GestisciPunteggio(PictureBox frecciaInputTipo, PictureBox frecciaCorrente, int rangeMin, int rangeMax, Program.eGIOCATORE_INIZIALE giocatore)
        {
            //Verifica se la freccia premuta corrisponde a quella corrente
            bool frecciaCorretta = frecciaInputTipo.Tag != null && frecciaCorrente.Tag != null && frecciaInputTipo.Tag.ToString() == frecciaCorrente.Tag.ToString();
            //Verifica se la freccia è nella zona corretta per essere premuta
            bool posizioneCorretta = frecciaCorrente.Location.Y > rangeMin && frecciaCorrente.Location.Y < rangeMax;

            if (frecciaCorretta && posizioneCorretta)
                //Input corretto - incrementa combo e punteggio
                GestisciInputCorretto(giocatore, frecciaCorrente);
            else
                //Input errato - resetta combo e penalizza
                GestisciInputErrato(giocatore);

            //Aggiorna le label dei punteggi
            AggiornaLabelPunteggi();

            //Se entrambe le frecce sono invisibili, genera nuove frecce
            if (!_frecciaCorrentePrimoGiocatore.Visible && !_frecciaCorrenteSecondoGiocatore.Visible)
                SelezionaFrecciaRandom();
        }

        /// <summary>
        /// Procedura per gestire un input corretto del giocatore
        /// </summary>
        /// <param name="giocatore">giocatore selezionato</param>
        /// <param name="frecciaCorrente">immagine della freccia corrente</param>
        private void GestisciInputCorretto(Program.eGIOCATORE_INIZIALE giocatore, PictureBox frecciaCorrente)
        {
            if (giocatore == Program.eGIOCATORE_INIZIALE.PrimoGiocatore)
            {
                //Incrementa la combo del primo giocatore
                _comboPuntiPrimoGiocatore++;
                if (_comboPuntiPrimoGiocatore > _maxComboPuntiPrimoGiocatore)
                    _maxComboPuntiPrimoGiocatore = _comboPuntiPrimoGiocatore;

                //Aggiunge punti moltiplicati per la combo corrente
                AggiungiPunteggio(2 * _comboPuntiPrimoGiocatore, Program.eGIOCATORE_INIZIALE.PrimoGiocatore);
                AggiornaLabelCombo(lblComboPrimoGiocatore, _comboPuntiPrimoGiocatore);

                //Aggiorna lo stato emotivo della stella
                ImpostaStatoStar(Program.eGIOCATORE_INIZIALE.PrimoGiocatore, _comboPuntiPrimoGiocatore);
            }
            else
            {
                //Incrementa la combo del secondo giocatore
                _comboPuntiSecondoGiocatore++;
                if (_comboPuntiSecondoGiocatore > _maxComboPuntiSecondoGiocatore)
                    _maxComboPuntiSecondoGiocatore = _comboPuntiSecondoGiocatore;

                //Sottrae punti all'avversario (primo giocatore) moltiplicati per la combo
                SottraiPunteggio(2 * _comboPuntiSecondoGiocatore, Program.eGIOCATORE_INIZIALE.SecondoGiocatore);
                AggiornaLabelCombo(lblComboSecondoGiocatore, _comboPuntiSecondoGiocatore);

                //Aggiorna lo stato emotivo della stella
                ImpostaStatoStar(Program.eGIOCATORE_INIZIALE.SecondoGiocatore, _comboPuntiSecondoGiocatore);
            }

            //Nasconde la freccia che è stata premuta correttamente
            frecciaCorrente.Visible = false;
        }

        //Metodo per gestire un input errato del giocatore
        private void GestisciInputErrato(Program.eGIOCATORE_INIZIALE giocatore)
        {
            if (giocatore == Program.eGIOCATORE_INIZIALE.PrimoGiocatore)
            {
                //Resetta la combo del primo giocatore
                _comboPuntiPrimoGiocatore = 0;
                lblComboPrimoGiocatore.Visible = false;
                //Penalizza dando punti al secondo giocatore
                SottraiPunteggio(2, Program.eGIOCATORE_INIZIALE.SecondoGiocatore);
                ImpostaStatoStar(Program.eGIOCATORE_INIZIALE.PrimoGiocatore, _comboPuntiPrimoGiocatore);
            }
            else
            {
                //Resetta la combo del secondo giocatore
                _comboPuntiSecondoGiocatore = 0;
                lblComboSecondoGiocatore.Visible = false;
                //Penalizza dando punti al primo giocatore
                AggiungiPunteggio(2, Program.eGIOCATORE_INIZIALE.PrimoGiocatore);
                ImpostaStatoStar(Program.eGIOCATORE_INIZIALE.SecondoGiocatore, _comboPuntiSecondoGiocatore);
            }
        }
        /// <summary>
        /// procedura per aggiungere punti alla progress bar del primo giocatore
        /// </summary>
        /// <param name="punti">indica il punteggio del giocatore</param>
        /// <param name="giocatore">indica il giocatore</param>
        private void AggiungiPunteggio(int punti, Program.eGIOCATORE_INIZIALE giocatore)
        {
            if (pbPunteggio.Value + punti <= 300)
                pbPunteggio.Value += punti;
            else
                pbPunteggio.Value = 300; //Limita il punteggio massimo a 300
        }

        /// <summary>
        /// procedura per sottrarre punti dalla progress bar del secondo giocatore
        /// </summary>
        /// <param name="punti">indica il punteggio del giocatore</param>
        /// <param name="giocatore">indica il giocatore</param>
        private void SottraiPunteggio(int punti, Program.eGIOCATORE_INIZIALE giocatore)
        {
            if (pbPunteggio.Value - punti >= 0)
                pbPunteggio.Value -= punti;
            else
                pbPunteggio.Value = 0; //Limita il punteggio minimo a 0
        }

        /// <summary>
        /// procedura per aggiornare la visualizzazione della combo di un giocatore
        /// </summary>
        /// <param name="lbl">indica la label della combo</param>
        /// <param name="valoreComboPunti">indica il valore della combo</param>
        private void AggiornaLabelCombo(Label lbl, int valoreComboPunti)
        {
            lbl.Visible = true;
            lbl.Text = "Combo: " + valoreComboPunti;
        }

        /// <summary>
        /// procedura per aggiornale la visualizzazione del punteggio di entrasmbi i giocatori
        /// </summary>
        private void AggiornaLabelPunteggi()
        {
            lblPunteggioPrimoGiocatore.Text = "Punteggio: " + pbPunteggio.Value; //primo giocatore
            lblPunteggioSecondoGiocatore.Text = "Punteggio: " + (300 - pbPunteggio.Value);  //secondo giocatore
        }

        /// <summary>
        /// procedura per terminare la partita e determinare il vincitore. in caso di pareggio lo gestisco nella form di riepilogo partita
        /// </summary>
        private void TerminaPartita()
        {
            if (_partitaInCorso)
            {
                _partitaInCorso = false;

                //Ferma tutti i timer
                tmrSpostamentoFreccia.Stop();
                tmrDurataPartita.Stop();

                //Calcola i punteggi finali
                int _punteggioPrimoGiocatore = Convert.ToInt32(pbPunteggio.Value);
                int _punteggioSecondoGiocatore = Convert.ToInt32(pbPunteggio.Maximum - _punteggioPrimoGiocatore);

                //Determina il vincitore e il perdente
                if (_punteggioPrimoGiocatore >= _punteggioSecondoGiocatore)
                {
                    Program._nomeGiocatoreVincente = Program._nomePrimoGiocatore;
                    Program._nomeGiocatorePerdente = Program._nomeSecondoGiocatore;

                    Program._punteggioGiocatoreVincente = _punteggioPrimoGiocatore;
                    Program._punteggioGiocatorePerdente = _punteggioSecondoGiocatore;
                }
                else
                {
                    Program._nomeGiocatoreVincente = Program._nomeSecondoGiocatore;
                    Program._nomeGiocatorePerdente = Program._nomePrimoGiocatore;

                    Program._punteggioGiocatoreVincente = _punteggioSecondoGiocatore;
                    Program._punteggioGiocatorePerdente = _punteggioPrimoGiocatore;
                }

                //Salva le combo massime raggiunte
                Program._comboMaxPrimoGiocatore = _maxComboPuntiPrimoGiocatore;
                Program._comboMaxSecondoGiocatore = _maxComboPuntiSecondoGiocatore;

                //Ferma la musica
                _playerMusica.Stop();

                //Mostra la schermata di riepilogo e chiude la form corrente
                FrmRiepilogoPartita frmRiepilogoPartita = new FrmRiepilogoPartita();
                frmRiepilogoPartita.Show();
                frmRiepilogoPartita.TopMost = true;
                this.Close();
            }
        }

        /// <summary>
        /// procedura per gestire la messa in pausa del gioco
        /// </summary>
        private void GestioneGiocoInPausa()
        {
            if (!Program._giocoInPausa)
            {
                //Cambia l'icona del pulsante pausa
                pbPausa.Image = Properties.Resources.MettiInPausaIcon;

                //Ferma tutti i timer
                tmrSpostamentoFreccia.Stop();
                tmrDurataPartita.Stop();

                //Ferma la musica se attiva
                if (Program._musicaAttivata && _playerMusica != null)
                    _playerMusica.Stop();
            }
            else
                pbPausa.Image = Properties.Resources.MettiInPausaIcon;

            //Inverte lo stato di pausa
            Program._giocoInPausa = !Program._giocoInPausa;

            //Mostra la schermata di pausa
            FrmGiocoInPausa frmGiocoInPausa = new FrmGiocoInPausa();
            frmGiocoInPausa.ShowDialog();

            //Se il giocatore sceglie di tornare alla home, chiude la partita
            if (Program._tornaAllaHome == true)
                this.Close();
            //Altrimenti continua la partita
            else if (Program._giocoInPausa == false)
                ContinuaPartita();
        }

        /// <summary>
        /// procedura per continuare la partita dopo la pausa
        /// </summary>
        private void ContinuaPartita()
        {
            //Ripristina l'icona del pulsante pausa
            pbPausa.Image = Properties.Resources.PausaIcon;

            //Se la partita è ancora in corso, riavvia i timer
            if (_partitaInCorso)
            {
                tmrSpostamentoFreccia.Start();
                tmrDurataPartita.Start();

                //Riavvia la musica se attiva
                if (Program._musicaAttivata && _playerMusica != null)
                    _playerMusica.PlayLooping();
            }
        }
        #endregion
        //eventi della form
        #region Eventi
        private void FrmGioco_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;//Abilita la cattura degli eventi della tastiera per la form

            //Carica il font personalizzato dal file
            string fontPath = Path.Combine(Application.StartupPath, "Resources", "SpecialGothicExpandedOne-Regular.ttf");
            fonts.AddFontFile(fontPath);

            //Imposta lo sfondo in base alla scelta dell'utente
            switch (Program._backgroundScelta)
            {
                case Program.eBACKGROUND.Tetto:
                    this.BackgroundImage = Properties.Resources.BackgroundTetto;
                    break;
                case Program.eBACKGROUND.StreetZone:
                    this.BackgroundImage = Properties.Resources.BackgroundStreetZone;
                    break;
                default:
                    this.BackgroundImage = Properties.Resources.BackgroundPalcoscenico;
                    break;
            }

            //Avvia la musica se è stata attivata
            if (Program._musicaAttivata)
            {
                //Imposta la musicain base alla scelta dell'utente
                switch (Program._musicaScelta)
                {
                    case Program.eMUSICA.GoodVibes:
                        _playerMusica = new SoundPlayer(Properties.Resources.GoodVibes);
                        _playerMusica.PlayLooping();
                        break;
                    case Program.eMUSICA.BoomBaby:
                        _playerMusica = new SoundPlayer(Properties.Resources.BoomBaby);
                        _playerMusica.PlayLooping();
                        break;
                    default:
                        _playerMusica = new SoundPlayer(Properties.Resources.AggressiveVibes);
                        _playerMusica.PlayLooping();
                        break;
                }
            }

            //Imposta la durata della partita in base alla scelta dell'utente
            switch (Program._timerScelto)
            {
                case Program.eDURATA_PARTITA.Blitz:
                    _durataPartita = 60;
                    break;
                case Program.eDURATA_PARTITA.Eterno:
                    _durataPartita = 300;
                    break;
                default:
                    break;
            }

            //Inizializza e avvia il timer della partita
            lblDurataPartita.Text = _durataPartita.ToString();
            tmrDurataPartita.Start();

            //Imposta i nomi dei giocatori nelle label
            lblNicknamePrimoGiocatore.Text = Program._nomePrimoGiocatore.ToUpper();
            lblNickameSecondoGiocatore.Text = Program._nomeSecondoGiocatore.ToUpper();

            //Applica il font personalizzato alla label della durata
            lblDurataPartita.Font = new Font(fonts.Families[0], 36, FontStyle.Regular);
            DefinisciTagFrecce();//Define i tag per le frecce direzionali
            //Avvia il timer per le frecce indicative (utili per far capire ai giocatori che frecce premere)
            tmrFrecceIndicative.Start();
            SelezionaFrecciaRandom();//seleziona la prima freccia random
        }
        private void tmrDurataPartita_Tick(object sender, EventArgs e)
        {
            if (_durataPartita > 0)
            {
                //Decrementa il tempo rimanente
                _durataPartita--;
                lblDurataPartita.Text = _durataPartita.ToString();
            }
            else
                //Termina la partita quando il tempo scade
                TerminaPartita();
        }

        private void tmrFrecceIndicative_Tick(object sender, EventArgs e)
        {
            //Assicura che la form possa catturare gli eventi della tastiera
            this.KeyPreview = true;

            //Disabilita la modalità frecce indicative
            _mostraFrecceIndicative = false;

            //Nasconde le immagini indicative WASD e frecce
            pbWASDindicativo.Visible = false;
            pbWASDindicativo.Enabled = false;
            pbFrecceIndicative.Visible = false;
            pbFrecceIndicative.Enabled = false;

            //Mostra la barra del punteggio
            pbPunteggio.Visible = true;
            pbPunteggio.Value = 150;

            //Mostra i nomi dei giocatori
            lblNicknamePrimoGiocatore.Visible = true;
            lblNickameSecondoGiocatore.Visible = true;

            //Mostra il pulsante pausa
            pbPausa.Visible = true;

            //Avvia il movimento delle frecce e ferma il timer indicativo
            tmrSpostamentoFreccia.Start();
            tmrFrecceIndicative.Stop();

            //Visualizza le star scelte dai giocatori
            VisualizzazioneStarDelGiocatore(Program._personaggioSceltoPrimoGiocatore,
                                            Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.MiloPrimoGiocatore, pbMiloPrimoGiocatore,
                                            Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.LilKodiPrimoGiocatore, pbLilKodiPrimoGiocatore,
                                            Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.KaliPrimoGiocatore, pbKaliPrimoGiocatore,
                                            Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.DuskellPrimoGiocatore, pbDuskellPrimoGiocatore);

            VisualizzazioneStarDelGiocatore(Program._personaggioSceltoSecondoGiocatore,
                                            Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.MiloSecondoGiocatore, pbMiloSecondoGiocatore,
                                            Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.LilKodiSecondoGiocatore, pbLilKodiSecondoGiocatore,
                                            Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.KaliSecondoGiocatore, pbKaliSecondoGiocatore,
                                            Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.DuskellSecondoGiocatore, pbDuskellSecondoGiocatore);
        }
        private void tmrSpostamentoFreccia_Tick(object sender, EventArgs e)
        {
            //Sposta la freccia del primo giocatore verso l'alto secondo l'offset
            if (_frecciaCorrentePrimoGiocatore.Visible)
                _frecciaCorrentePrimoGiocatore.Location = new Point(_frecciaCorrentePrimoGiocatore.Location.X, _frecciaCorrentePrimoGiocatore.Location.Y - _offsetY);

            //Sposta la freccia del secondo giocatore verso l'alto secondo l'offset
            if (_frecciaCorrenteSecondoGiocatore.Visible)
                _frecciaCorrenteSecondoGiocatore.Location = new Point(_frecciaCorrenteSecondoGiocatore.Location.X, _frecciaCorrenteSecondoGiocatore.Location.Y - _offsetY);

            //Controlla se le frecce sono uscite dallo schermo
            ControlloFreccia(_frecciaCorrentePrimoGiocatore, _posizioneFrecciaAsseXPrimoGiocatore);
            ControlloFreccia(_frecciaCorrenteSecondoGiocatore, _posizioneFrecciaAsseXSecondoGiocatore);

            //Se entrambe le frecce sono invisibili, genera nuove frecce
            if (!_frecciaCorrentePrimoGiocatore.Visible && !_frecciaCorrenteSecondoGiocatore.Visible)
                SelezionaFrecciaRandom();
        }

        private void FrmGioco_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_mostraFrecceIndicative)
            {
                //Gestisce i tasti per mettere in pausa il gioco
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Escape || e.KeyCode == Keys.Enter)
                    GestioneGiocoInPausa();

                //Gestisce i tasti WASD per il primo giocatore
                TastoPremuto(Keys.W, Keys.A, Keys.S, Keys.D,
                             pbFrecciaSuPrimoGiocatore, pbFrecciaSxPrimoGiocatore, pbFrecciaGiuPrimoGiocatore, pbFrecciaDxPrimoGiocatore,
                             _frecciaCorrentePrimoGiocatore, Program.eGIOCATORE_INIZIALE.PrimoGiocatore, e);

                //Gestisce le frecce direzionali per il secondo giocatore
                TastoPremuto(Keys.Up, Keys.Left, Keys.Down, Keys.Right,
                             pbFrecciaSuSecondoGiocatore, pbFrecciaSxSecondoGiocatore, pbFrecciaGiuSecondoGiocatore, pbFrecciaDxSecondoGiocatore,
                             _frecciaCorrenteSecondoGiocatore, Program.eGIOCATORE_INIZIALE.SecondoGiocatore, e);

                //Termina la partita se uno dei giocatori raggiunge il punteggio limite
                if (pbPunteggio.Value >= 300 || pbPunteggio.Value <= 0)
                    TerminaPartita();
            }
        }

        private void pbPausa_Click(object sender, EventArgs e)
        {
            GestioneGiocoInPausa();
        }
        private void FrmGioco_FormClosed(object sender, FormClosedEventArgs e)
        {
            _playerMusica.Stop();//se l'utente chiude la form spegno la musica
        }
        #endregion

    }
}