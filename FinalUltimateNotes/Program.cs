using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace FinalUltimateNotes
{
    public static class Program
    {
        #region ENUM
        public enum eMUSICA//enumeratore per le tre diverse canzoni
        {
            AggressiveVibes,
            GoodVibes,
            BoomBaby
        }

        public enum eBACKGROUND//enumeratore per i tre diversi background
        {
            Palcoscenico,
            Tetto,
            StreetZone
        }
        public enum eDURATA_PARTITA//enumeratore per i tre diversi tempi di durata
        {
            Blitz,
            Chill,
            Eterno
        }

        public enum ePERSONAGGIOSCELTOPRIMOGIOCATORE//enumeratore per la scelta del personaggio del primo giocatore
        {
            NessunoPrimoGiocatore,
            MiloPrimoGiocatore,
            LilKodiPrimoGiocatore,
            KaliPrimoGiocatore,
            DuskellPrimoGiocatore
        }

        public enum ePERSONAGGIOSCELTOSECONDOGIOCATORE//enumeratore per la scelta del personaggio del secondo giocatore
        {
            NessunoSecondoGiocatore,
            MiloSecondoGiocatore,
            LilKodiSecondoGiocatore,
            KaliSecondoGiocatore,
            DuskellSecondoGiocatore
        }
        public enum ePERSONAGGIO//enumeratore dei personaggi
        {
            Milo,
            LilKodi,
            Kali,
            Duskell
        }

        public enum eGIOCATORE_INIZIALE//enumeratore che serve per la scelta del personaggio
        {
            PrimoGiocatore,
            SecondoGiocatore
        }
        #endregion
        #region STRUCT
        public struct sSTATISTICHE_GIOCATORE//struct utilizzata per il giocatore
        {
            public string nicknameGiocatore;
            public int partiteGiocate;
            public int vittorie;
            public float tassoVittorie;
        }
        #endregion
        #region Variabili per la personalizzazione
        public static eMUSICA _musicaScelta;//variabile per assegnare l'enumeratore eMUSICA, di default è aggressiveVibes
        public static bool _musicaAttivata = true;//booleano che serve per attivare o disattivare le canzoni, di default è attiva
        public static eBACKGROUND _backgroundScelta;//variabile per assegnare l'enumeratore eBACKGROUND, di default è palcoscenico
        public static eDURATA_PARTITA _timerScelto;//variabile per assegnare l'enumeratore eDURATA_PARTITA, di default è Blitz(60 secondi)
        public static int _numeroGiocatori = 0;//indica quanti giocatori hanno selezionato la Star, serve per controllare se netrambi i giocatori hanno scelto la star
        public static eGIOCATORE_INIZIALE _giocatoreIniziale;//serve per selezionare quale giocatore sceglie per primo il personaggio
        public static ePERSONAGGIOSCELTOPRIMOGIOCATORE _personaggioSceltoPrimoGiocatore = ePERSONAGGIOSCELTOPRIMOGIOCATORE.NessunoPrimoGiocatore;//viene dichiarata la variabile di tipo ePERSONAGGIOSCELTOPRIMOGIOCATORE per la selezione del personaggio del primo giocatore, viene assegnato subito nessunPersonaggio 
        public static ePERSONAGGIOSCELTOSECONDOGIOCATORE _personaggioSceltoSecondoGiocatore = ePERSONAGGIOSCELTOSECONDOGIOCATORE.NessunoSecondoGiocatore;//viene dichiarata la variabile di tipo ePERSONAGGIOSCELTOSECONDOGIOCATORE per la selezione del personaggio del secondo giocatore, viene assegnato subito nessunPersonaggio
        //variabili bool per far si che quando un personaggio viene già scelto dal primo giocatore, il secondo non lo possa più scegliere(85-88) 
        public static bool _visibilitàSceltaMilo = true;
        public static bool _visibilitàSceltaLilKodi = true;
        public static bool _visibilitàSceltaKali = true;
        public static bool _visibilitàSceltaDuskell = true;
        #endregion
        #region Variabili per le statistiche
        public static sSTATISTICHE_GIOCATORE[] _statisticheGiocatori = new sSTATISTICHE_GIOCATORE[0];//array di sSTATISTICHE_GIOCATORE
        public static string _nomePrimoGiocatore, _nomeSecondoGiocatore;//variabili per salvare i nickname dei giocatori
        public static string _nomeGiocatoreVincente, _nomeGiocatorePerdente;//variabili per salvare i nickname del giocatore perdente e di quello vincente
        public static int _punteggioGiocatoreVincente, _punteggioGiocatorePerdente;////variabili per salvare i punteggi dei giocatori
        public static int _comboMaxPrimoGiocatore, _comboMaxSecondoGiocatore;////variabili per salvare il numero massimo di combo effettuata da un giocatore
        public static string _percorsoFile = Path.Combine(Application.StartupPath, "ClassificaGiocatoriFUN.csv");//stringa che indica il percorso del file per la classifica
        #endregion
        #region Variabili per la pausa
        public static bool _giocoInPausa = false; //indica se l'utente ha messo in pausa il gioco
        public static bool _tornaAllaHome = false; //booleano che indica se l'utente è tornato alla home
        #endregion
        /// <summary>
        /// Punto di ingresso principale dell'applicazione.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmInizio());
        }
    }
}