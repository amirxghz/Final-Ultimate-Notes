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

using System.Media;//libreria per gestire gli audio

namespace FinalUltimateNotes
{
    public partial class FrmRiepilogoPartita : Form
    {
        #region Strutture dati
        PrivateFontCollection fonts = new PrivateFontCollection();  //collezione che si occupa di raccogliere un font personalizzato presente nelle risorse del progetto

        System.Media.SoundPlayer player = new System.Media.SoundPlayer(); //player SoundPlayer per riprodurre il suono della vincita
        System.Media.SoundPlayer _playerSoundEffectBottoneSelezionato = new System.Media.SoundPlayer(); //player per suono del bottone

        int comboVincente; //Variabile per la combo massima del vincitore
        int comboPerdente; //Variabile per la combo massima del perdente
        bool pareggio = false;  //Indica se la partita è finita in pareggio
        #endregion
        public FrmRiepilogoPartita()
        {
            InitializeComponent(); 
        }
        //Funzioni e procedure utilizzate nella form
        #region Metodi
        private void RiproduciSuonoBottone()
        {
            _playerSoundEffectBottoneSelezionato = new SoundPlayer(Properties.Resources.SoundEffectButton); //Carica suono bottone
            _playerSoundEffectBottoneSelezionato.Play(); //Riproduce suono bottone
        }
        /// <summary>
        /// procedura per controllare se i giocatori sono nuovi o già presenti nella classifica
        /// </summary>
        /// <param name="nomeGiocatore">indica il nome del giocatore</param>
        /// <param name="haVinto">indica se ha vinto o no</param>
        private void GesticiPresenzaSeNuovoGiocatore(string nomeGiocatore, bool haVinto)
        {
            int posizioneNome = RicercaSequenzialeConSentinella(nomeGiocatore, ref Program._statisticheGiocatori); //Cerca giocatore tramite la ricerca sequenziale con sentinella

            if (posizioneNome == -1) //Se non trovato
            {
                Array.Resize(ref Program._statisticheGiocatori, Program._statisticheGiocatori.Length + 1); //Aggiunge spazio all'array
                int nuovoIndice = Program._statisticheGiocatori.Length - 1; //Nuovo indice

                Program._statisticheGiocatori[nuovoIndice].nicknameGiocatore = nomeGiocatore; //Imposta nome
                Program._statisticheGiocatori[nuovoIndice].partiteGiocate = 1; //1 partita giocata dato che è l'unica finora fatta

                if (haVinto) // Se ha vinto
                {
                    Program._statisticheGiocatori[nuovoIndice].vittorie = 1; //1 vittoria
                    Program._statisticheGiocatori[nuovoIndice].tassoVittorie = 100f; //100% vittorie
                }
                else // Se ha perso
                {
                    Program._statisticheGiocatori[nuovoIndice].vittorie = 0; //0 vittorie
                    Program._statisticheGiocatori[nuovoIndice].tassoVittorie = 0f; //0% vittorie
                }
            }
            else // Se già esiste
            {
                Program._statisticheGiocatori[posizioneNome].partiteGiocate++; // Incrementa partite
                if (haVinto)
                    Program._statisticheGiocatori[posizioneNome].vittorie++; // Incrementa vittorie

                Program._statisticheGiocatori[posizioneNome].tassoVittorie = (Program._statisticheGiocatori[posizioneNome].vittorie * 100f) / Program._statisticheGiocatori[posizioneNome].partiteGiocate; // Calcola percentuale vittorie
            }

            SalvaClassifica(); //Salva dati su file
        }
        /// <summary>
        /// procedura che salva il file della classifica
        /// </summary>
        private void SalvaClassifica()
        {
            try
            {
                if (Program._statisticheGiocatori.Length > 0) //Se ci sono statistiche
                {
                    string directory = Path.GetDirectoryName(Program._percorsoFile); // Prende cartella
                    if (!Directory.Exists(directory) && directory != string.Empty)
                        Directory.CreateDirectory(directory); // Crea cartella se non esiste

                    using (StreamWriter sw = new StreamWriter(Program._percorsoFile)) // Scrive file
                    {
                        int i = 0;
                        while (i < Program._statisticheGiocatori.Length) // Scrive tutte le righe
                        {
                            sw.WriteLine(StatisticheCSV(Program._statisticheGiocatori[i])); //Scrive la riga corrente
                            i++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante il salvataggio della classifica: " + ex.Message, "Errore Salvataggio", MessageBoxButtons.OK, MessageBoxIcon.Error); // Mostra errore
            }
        }
        /// <summary>
        /// funzione che date le stastiche di un giocatore le trasformo in formato csv
        /// </summary>
        /// <param name="statistiche"></param>
        /// <returns></returns>
        private string StatisticheCSV(Program.sSTATISTICHE_GIOCATORE statistiche)
        {
            string nicknameAggiornato = $"\"{statistiche.nicknameGiocatore.Replace("\"", "\"\"")}\""; // Gestisce virgolette nel nome
            return $"{nicknameAggiornato},{statistiche.partiteGiocate},{statistiche.vittorie},{statistiche.tassoVittorie}"; // Restituisce stringa CSV
        }
        /// <summary>
        /// funzione che dato il nome da cercare e l'array di giocatori lo cerca in esso, se lo trova restituisce l'indice, sennò -1
        /// </summary>
        /// <param name="nomeDaCercare">indica il nome del giocatore da cercare</param>
        /// <param name="nomiGiocatori">indica l'array dei giocatori</param>
        /// <returns></returns>
        public int RicercaSequenzialeConSentinella(string nomeDaCercare, ref Program.sSTATISTICHE_GIOCATORE[] nomiGiocatori)
        {
            int lunghezzaOriginale = nomiGiocatori.Length; // Lunghezza iniziale
            Array.Resize(ref nomiGiocatori, nomiGiocatori.Length + 1); // Aggiunge spazio
            nomiGiocatori[nomiGiocatori.Length - 1].nicknameGiocatore = nomeDaCercare; // Sentinella

            int i = 0;
            while (nomiGiocatori[i].nicknameGiocatore != nomeDaCercare) // Ricerca
                i++;//incrementa la posizione

            Array.Resize(ref nomiGiocatori, lunghezzaOriginale); // Ripristina lunghezza

            if (i < lunghezzaOriginale)
                return i; //restituisce la posizione se trovato
            else
                return -1; //restituisce -1 se non trovato
        }
        /// <summary>
        /// procedura che gestitsce lo stato delle star, in base all'esito della partita
        /// </summary>
        private void GesticiStatoStarGiocatori()
        {
            if (pareggio) //Se è pareggio
            {
                //assegno le combo massime di entrambi i giocatori
                comboVincente = Program._comboMaxPrimoGiocatore;
                comboPerdente = Program._comboMaxSecondoGiocatore;

                // Immagine pareggio
                ImpostaImmaginePareggioPersonaggio(Program._personaggioSceltoPrimoGiocatore, pbStarVincente);
                ImpostaImmaginePareggioPersonaggio(Program._personaggioSceltoSecondoGiocatore, pbStarPerdente);
            }
            else if (Program._nomeGiocatoreVincente == Program._nomePrimoGiocatore) // Se ha vinto il primo giocatore
            {
                //assegno le combo massime di entrambi i giocatori
                comboVincente = Program._comboMaxPrimoGiocatore;
                comboPerdente = Program._comboMaxSecondoGiocatore;

                AssegnaImmagineFelice(Program._personaggioSceltoPrimoGiocatore, pbStarVincente); //prima star felice
                AssegnaImmagineTriste(Program._personaggioSceltoSecondoGiocatore, pbStarPerdente); //seconda star triste
            }
            else //Ha vinto il secondo giocatore
            {
                //assegno le combo massime di entrambi i giocatori
                comboVincente = Program._comboMaxSecondoGiocatore;
                comboPerdente = Program._comboMaxPrimoGiocatore;

                AssegnaImmagineFelice(Program._personaggioSceltoSecondoGiocatore, pbStarVincente);//seconda star felice
                AssegnaImmagineTriste(Program._personaggioSceltoPrimoGiocatore, pbStarPerdente);//prima star triste
            }
        }
        /// <summary>
        /// procedura che in base al personaggio assegna l'immagine della vittoria
        /// </summary>
        /// <param name="personaggio">indica la star</param>
        /// <param name="pbStar">indica la picture box </param>
        private void AssegnaImmagineFelice(object personaggio, PictureBox pb)
        {
            // Controlla se il nome del personaggio contiene "Milo"
            if (personaggio.ToString().Contains("Milo"))
                pb.Image = Properties.Resources.milo_felice; // Assegna l'immagine felice di Milo

            else if (personaggio.ToString().Contains("Duskell"))
                pb.Image = Properties.Resources.duskell_felice; // Assegna l'immagine felice di Duskell

            else if (personaggio.ToString().Contains("LilKodi"))
                pb.Image = Properties.Resources.lil_kodi_felice; // Assegna l'immagine felice di LilKodi

            else
                pb.Image = Properties.Resources.kali_felice; // Altrimenti assegna l'immagine felice di Kali
        }
        /// <summary>
        /// procedura che in base al personaggio assegna l'immagine della sconfitta
        /// </summary>
        /// <param name="personaggio">indica la star</param>
        /// <param name="pbStar">indica la picture box </param>
        private void AssegnaImmagineTriste(object personaggio, PictureBox pb)
        {
            // Controlla che non sia pareggio prima di assegnare l'immagine triste
            if (!pareggio)
            {
                if (personaggio.ToString().Contains("Milo"))
                    pb.Image = Properties.Resources.milo_triste; // Assegna immagine triste di Milo

                else if (personaggio.ToString().Contains("Duskell"))
                    pb.Image = Properties.Resources.duskell_triste; // Assegna immagine triste di Duskell

                else if (personaggio.ToString().Contains("LilKodi"))
                    pb.Image = Properties.Resources.lil_kodi_triste; // Assegna immagine triste di LilKodi

                else
                    pb.Image = Properties.Resources.kali_triste; // Altrimenti immagine triste di Kali
            }
        }
        /// <summary>
        /// procedura che in base al personaggio assegna l'immagine del pareggio
        /// </summary>
        /// <param name="personaggio">indica la star</param>
        /// <param name="pbStar">indica la picture box </param>
        private void ImpostaImmaginePareggioPersonaggio(object personaggio, PictureBox pbStar)
        {
            // Controlla il nome del personaggio per assegnare l'immagine corretta in caso di pareggio
            if (personaggio.ToString().Contains("Milo"))
                pbStar.Image = Properties.Resources.MiloPrimoGiocatore; // Assegna immagine pareggio per Milo

            else if (personaggio.ToString().Contains("Duskell"))
                pbStar.Image = Properties.Resources.DuskellPrimoSecondoGiocatore; // Assegna immagine pareggio per Duskell

            else if (personaggio.ToString().Contains("LilKodi"))
                pbStar.Image = Properties.Resources.LilKodiPrimoGiocatore; // Assegna immagine pareggio per LilKodi

            else
                pbStar.Image = Properties.Resources.KaliPrimoGiocatore; // Altrimenti immagine pareggio per Kali
        }

        /// <summary>
        /// procedura per andare alla form di classifica
        /// </summary>
        private void VaiFormClassifica()
        {
            this.TopMost = false; // Disabilita la modalità TopMost della finestra corrente

            //cambio form
            FrmClassifica frmClassifica = new FrmClassifica();
            frmClassifica.ShowDialog();
            frmClassifica.TopMost = true; // Rende la finestra Classifica sempre in primo piano
        }

        /// <summary>
        /// procedura per chiudere tutto il gioco
        /// </summary>
        private void ChiudiSW()
        {
            //Mostra una finestra di dialogo per chiedere conferma di chiusura dell'applicazione
            DialogResult dr = MessageBox.Show("Stai per chiudere Final Ultimate Notes, Procedere?", "Chiudi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
                Application.Exit(); // Se si conferma, chiude l'applicazione
        }
        /// <summary>
        /// Procedura per giocare un altra partita
        /// </summary>
        private void GiocaAncora()
        {
            FrmGioco frmGioco = new FrmGioco(); // Crea una nuova istanza del form di gioco
            frmGioco.Show(); // Mostra il form di gioco
            frmGioco.TopMost = true; // Rende il form di gioco sempre in primo piano
            this.Close(); // Chiude il form corrente (fine partita)
        }

        /// <summary>
        /// procedura per uscire dal gioco
        /// </summary>
        private void EsciDalGioco()
        {
            RiproduciSuonoBottone(); //Riproduce il suono al click sull'etichetta Esci
            ChiudiSW(); //Avvia la procedura di chiusura applicazione
        }

        /// <summary>
        /// procedura per gestire una nuova partita con le stesse impostazioni di gioco
        /// </summary>
        private void GesticiNuovaPartita()
        {
            RiproduciSuonoBottone(); // Riproduce il suono al click sull'etichetta Gioca
            GiocaAncora(); // Avvia una nuova partita
        }
        /// <summary>
        /// procedura per il reset della scelta primo giocatore e secondo
        /// </summary>
        private void ResetScelteStarDaiGiocatori()
        {
            Program._personaggioSceltoPrimoGiocatore = Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.NessunoPrimoGiocatore; // Reset primo giocatore a nessuno
            Program._personaggioSceltoSecondoGiocatore = Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.NessunoSecondoGiocatore; // Reset secondo giocatore a nessuno
        }
        /// <summary>
        /// procedura per il reset delle combo giocatore
        /// </summary>
        private void ResetComboMax()
        {
            Program._comboMaxPrimoGiocatore = 0; // Reset combo massima primo giocatore a zero
            Program._comboMaxSecondoGiocatore = 0; // Reset combo massima secondo giocatore a zero
        }
        /// <summary>
        /// procedura per il rest della personalizzazione
        /// </summary>
        private void ResetPersonalizzazione()
        {
            Program._backgroundScelta = Program.eBACKGROUND.Palcoscenico; // Imposta sfondo predefinito
            Program._musicaScelta = Program.eMUSICA.AggressiveVibes; // Imposta musica predefinita
            Program._timerScelto = Program.eDURATA_PARTITA.Blitz; // Imposta durata partita predefinita
        }
        /// <summary>
        /// procedura per rendere visibile la possibilità di scelta della star
        /// </summary>
        private void RendiVisibiliScelteStar()
        {
            Program._visibilitàSceltaMilo = true; // Rendi visibile la scelta di Milo
            Program._visibilitàSceltaLilKodi = true; // Rendi visibile la scelta di LilKodi
            Program._visibilitàSceltaKali = true; // Rendi visibile la scelta di Kali
            Program._visibilitàSceltaDuskell = true; // Rendi visibile la scelta di Duskell
        }
        /// <summary>
        /// procedura per il reset del nickname
        /// </summary>
        private void ResetNickname()
        {
            Program._nomePrimoGiocatore = String.Empty; // Reset nickname primo giocatore
            Program._nomeSecondoGiocatore = String.Empty; // Reset nickname secondo giocatore

            Program._nomeGiocatoreVincente = String.Empty; // Reset nome vincente
            Program._nomeGiocatorePerdente = String.Empty; // Reset nome perdente
        }
        #endregion
        //Eventi scatenati nella form
        #region Eventi
        private void FrmRiepilogoPartita_Load(object sender, EventArgs e)
        {
            player = new SoundPlayer(Properties.Resources.SoundEffectRiepilogoPartita); // Carica il suono del riepilogo
            player.Play(); // Riproduce il suono

            string fontPath = Path.Combine(Application.StartupPath, "Resources", "SpecialGothicExpandedOne-Regular.ttf"); // Percorso del font personalizzato
            fonts.AddFontFile(fontPath); // Aggiunge il font ai font disponibili

            //Cambio font alle label e carico i dati dei giocatori
            lblGioca.Font = new Font(fonts.Families[0], 30, FontStyle.Bold); 
            lblEsci.Font = new Font(fonts.Families[0], 18, FontStyle.Bold);

            lblGiocatoreVincente.Text = Program._nomeGiocatoreVincente.ToUpper(); 
            lblGiocatoreVincente.Font = new Font(fonts.Families[0], 20, FontStyle.Bold); 

            lblPunteggio1st.Text += Program._punteggioGiocatoreVincente.ToString();
            lblPunteggio1st.Font = new Font(fonts.Families[0], 20, FontStyle.Regular); 

            lblGiocatorePerdente.Text = Program._nomeGiocatorePerdente.ToUpper(); 
            lblGiocatorePerdente.Font = new Font(fonts.Families[0], 24, FontStyle.Bold); 

            lblPunteggio2nd.Text += Program._punteggioGiocatorePerdente.ToString();
            lblPunteggio2nd.Font = new Font(fonts.Families[0], 20, FontStyle.Regular);

            if (Program._punteggioGiocatorePerdente == Program._punteggioGiocatoreVincente) //Se la partita è finita in pareggio
            {
                pareggio = true; //Imposta pareggio a true
                this.BackgroundImage = Properties.Resources.SchermataPareggio; //Cambia immagine di sfondo con quella di pareggio

                //gestione posizione delle label per allinearle con lo sfondo
                lblGiocatoreVincente.Location = new Point(273, 830);
                lblPunteggio1st.Location = new Point(196, 890); 
                lblComboLunghezza1st.Location = new Point(196, 937); 
                pbStarVincente.Location = new Point(148, 301); 
            }

            GesticiStatoStarGiocatori(); //Aggiorna le immagini dei personaggi in base all'esito

            lblComboLunghezza2nd.Text += comboPerdente.ToString(); //Mostra combo perdente
            lblComboLunghezza2nd.Font = new Font(fonts.Families[0], 20, FontStyle.Regular); 

            lblComboLunghezza1st.Text += comboVincente.ToString(); //Mostra combo vincente
            lblComboLunghezza1st.Font = new Font(fonts.Families[0], 20, FontStyle.Regular); 

            if (!pareggio) //Se non è pareggio
            {
                GesticiPresenzaSeNuovoGiocatore(Program._nomeGiocatoreVincente, true); //Gestisce dati vincitore
                GesticiPresenzaSeNuovoGiocatore(Program._nomeGiocatorePerdente, false); //Gestisce dati perdente
            }
            else // In caso di pareggio
            {
                GesticiPresenzaSeNuovoGiocatore(Program._nomeGiocatoreVincente, false); //Considera entrambi come non vincenti
                GesticiPresenzaSeNuovoGiocatore(Program._nomeGiocatorePerdente, false);
            }
        }
        private void pbClassifica_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone(); // Riproduce il suono del bottone premuto
            VaiFormClassifica(); // Apre la form Classifica
        }
        private void pbEsci_Click(object sender, EventArgs e)
        {
            EsciDalGioco();
        }
        private void lblEsci_Click(object sender, EventArgs e)
        {
            EsciDalGioco();
        }
        private void pbGioca_Click(object sender, EventArgs e)
        {
            GesticiNuovaPartita();
        }
        private void lblGioca_Click(object sender, EventArgs e)
        {
            GesticiNuovaPartita();
        }
        private void pbHome_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone(); // Riproduce il suono al click sul bottone Home
            ResetScelteStarDaiGiocatori(); // Resetta le scelte dei personaggi dei giocatori
            ResetComboMax(); // Resetta le combo massime dei giocatori
            ResetPersonalizzazione(); // Resetta le scelte di personalizzazione (sfondo, musica, timer)
            RendiVisibiliScelteStar(); // Rende visibili tutte le scelte dei personaggi
            ResetNickname(); // Resetta i nickname dei giocatori

            this.Close(); // Chiude il form corrente
        }
        #endregion
    }
}