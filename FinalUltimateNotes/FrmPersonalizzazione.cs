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

using System.Media; //libreria per la riproduzione di suoni


namespace FinalUltimateNotes
{
    public partial class FrmPersonalizzazione : Form
    {
        //strutture dati utilizzate per la form
        #region Strutture dati
        PrivateFontCollection fonts = new PrivateFontCollection();//collezione che si occupa di raccogliere un font personalizzato presente nelle risorse del progetto
        Random rnd = new Random();//inizializziamo un random per la scelta casuale della musica e delle scene
        System.Media.SoundPlayer _playerSoundEffectBottoneSelezionato = new System.Media.SoundPlayer(); //riproduttore audio per effetto bottone
        System.Media.SoundPlayer _playerMusica = new System.Media.SoundPlayer(); //riproduttore audio per anteprima musica
        #endregion
        public FrmPersonalizzazione()
        {
            InitializeComponent();
        }
//------------------------------GENERALE--------------------------------------------------
        #region Metodi
        /// <summary>
        /// procedura per riprodurre il suono al click del bottone
        /// </summary>
        private void RiproduciSuonoBottone()
        {
            _playerSoundEffectBottoneSelezionato = new SoundPlayer(Properties.Resources.SoundEffectButton); //caricamento del suono del bottone
            _playerSoundEffectBottoneSelezionato.Play(); //riproduzione del suono
        }

        /// <summary>
        /// Imposta le selezioni in base ai valori già salvati nel Program
        /// </summary>
        private void ImpostaSelezioniSalvate()
        {
            // Imposta la posizione dell'indicatore di selezione musica
            switch (Program._musicaScelta)
            {
                case Program.eMUSICA.AggressiveVibes:
                    pbSelezioneMusica.Location = new Point(pbSelezioneMusica.Location.X, 397);
                    break;
                case Program.eMUSICA.GoodVibes:
                    pbSelezioneMusica.Location = new Point(pbSelezioneMusica.Location.X, 652);
                    break;
                case Program.eMUSICA.BoomBaby:
                    pbSelezioneMusica.Location = new Point(pbSelezioneMusica.Location.X, 900);
                    break;
            }

            // Imposta la posizione dell'indicatore di selezione background
            switch (Program._backgroundScelta)
            {
                case Program.eBACKGROUND.Palcoscenico:
                    pbSelezioneBackground.Location = new Point(pbSelezioneBackground.Location.X, 397);
                    break;
                case Program.eBACKGROUND.Tetto:
                    pbSelezioneBackground.Location = new Point(pbSelezioneBackground.Location.X, 652);
                    break;
                case Program.eBACKGROUND.StreetZone:
                    pbSelezioneBackground.Location = new Point(pbSelezioneBackground.Location.X, 900);
                    break;
            }

            // Imposta la posizione dell'indicatore di selezione timer
            switch (Program._timerScelto)
            {
                case Program.eDURATA_PARTITA.Blitz:
                    pbSelezioneTimer.Location = new Point(pbSelezioneTimer.Location.X, 383);
                    break;
                case Program.eDURATA_PARTITA.Chill:
                    pbSelezioneTimer.Location = new Point(pbSelezioneTimer.Location.X, 669);
                    break;
                case Program.eDURATA_PARTITA.Eterno:
                    pbSelezioneTimer.Location = new Point(pbSelezioneTimer.Location.X, 954);
                    break;
            }

            // Imposta l'immagine del pulsante del volume in base allo stato attuale della musica
            if (Program._musicaAttivata)
                pbVolumeAttivato.Image = Properties.Resources.MusicaON;
            else
                pbVolumeAttivato.Image = Properties.Resources.MusicaOFF;
        }
        #endregion
        //Eventi scatenati nella form
        #region Eventi
        private void FrmImpostazioni_Load(object sender, EventArgs e)//caricamento della form impostazioni
        {
            string fontPath = Path.Combine(Application.StartupPath, "Resources", "SpecialGothicExpandedOne-Regular.ttf");//definizione del percorso al file del font personalizzato 
            fonts.AddFontFile(fontPath);//registrazione del font nel sistema di gestione font dell'applicazione

            //Modifico il font per ogni label presente con il font personalizzato
            lblPartitaBlitz.Font = new Font(fonts.Families[0], 26, FontStyle.Bold);
            lblPartitaChill.Font = new Font(fonts.Families[0], 26, FontStyle.Bold);
            lblPartitaEterno.Font = new Font(fonts.Families[0], 26, FontStyle.Bold);

            ImpostaSelezioniSalvate();
        }
        private void pbTornaIndietro_Click(object sender, EventArgs e)//pictureBox che permette di tornare alla schermata precedente
        {
            RiproduciSuonoBottone();
            Close();//chiusura della form
        }
        private void pbFinalità_Click(object sender, EventArgs e)//pictureBox che apre la form con le finalità
        {
            RiproduciSuonoBottone();
            //apre la form finalità
            FrmFinalità frmFinalità = new FrmFinalità();
            frmFinalità.ShowDialog();
        }
        #endregion
//------------------------------SPECIFICO-------------------------------------------------
        //metodi ed eventi utilizzati per la gestione della musica
        #region Musica
        //Procedure e funzioni usate per la gestione dellla musica
        #region Metodi
        /// <summary>
        /// procedura permette di scegliere la musica
        /// </summary>
        /// <param name="musica">enumeratore contenente la canzone scelta</param>
        /// <param name="nomeMusica">nome della canzone scelta</param>
        private void ScegliMusica(Program.eMUSICA musica, string nomeMusica, int posizioneY)
        {
            Program._musicaScelta = musica;//assegna la musica scelta dall'utente alla variabile di tipo e.MUSICA
            pbSelezioneMusica.Location = new Point(pbSelezioneMusica.Location.X, posizioneY);
        }
        /// <summary>
        /// Procedura che serve per l'attivazione o disattivazione della musica
        /// </summary>
        private void AttivaDisattivaVolume()
        {
            if (Program._musicaAttivata) //se la musica è attivata
                pbVolumeAttivato.Image = Properties.Resources.MusicaOFF; //la disattivo cambiando visivamente la pb
            else
                pbVolumeAttivato.Image = Properties.Resources.MusicaON; //la attivo cambiando visivamente la pb

            Program._musicaAttivata = !Program._musicaAttivata; //inverto il booleano per attivare o disattivare la musica all'interno del gioco
        }
        #endregion
        //Eventi scatenati per la gestione della musica
        #region Eventi
        //--------------------------------------scelta dell'utente-----------------------------------------
        private void pbMusicaRandom_Click(object sender, EventArgs e)//sceglie la musica in modo casuale
        {
            RiproduciSuonoBottone();
            int _numeroMusica = rnd.Next(0, 3);//variabile a cui viene assegnato il valore random
            switch (_numeroMusica)//switch che per ogni case imposta la canzone scelta randomicamente
            {
                case 0:
                    ScegliMusica(Program.eMUSICA.AggressiveVibes, "AggressiveVibes", 397);//richiamo alla funzione
                    break;
                case 1:
                    ScegliMusica(Program.eMUSICA.GoodVibes, "GoodVibes", 652);//richiamo alla funzione
                    break;
                case 2:
                    ScegliMusica(Program.eMUSICA.BoomBaby, "BoomBaby", 900);//richiamo alla funzione
                    break;
            }
        }
        private void pbMusica1_Click(object sender, EventArgs e)//pictureBox che permette la scelta della prima canzone
        {
            RiproduciSuonoBottone();
            ScegliMusica(Program.eMUSICA.AggressiveVibes, "AggressiveVibes", 397);//richiamo alla funzione
        }
        private void pbMusica2_Click(object sender, EventArgs e)//pictureBox che permette la scelta della seconda canzone
        {
            RiproduciSuonoBottone();
            ScegliMusica(Program.eMUSICA.GoodVibes, "GoodVibes", 652);//richiamo alla funzione
        }
        private void pbMusica3_Click(object sender, EventArgs e)//pictureBox che permette la scelta della terza canzone
        {
            RiproduciSuonoBottone();
            ScegliMusica(Program.eMUSICA.BoomBaby, "BoomBaby", 900);//richiamo alla funzione
        }
        private void pbVolumeAttivato_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            AttivaDisattivaVolume(); //richiamo alla procedura che gestisce l'attivazione o disabilitazione della musica all'interno della partita
        }
        //anteprima canzoni (se l'utente rimane per un po' di tempo sopra all'immagine della canzone essa viene riprodotta come anteprima, e si ferma una volta che si toglie il mouse dall'immagine o si seleziona
        #region anteprime canzoni
        private void pbMusica1_MouseHover(object sender, EventArgs e)
        {
            _playerMusica = new SoundPlayer(Properties.Resources.AggressiveVibes);
            _playerMusica.Play();
        }

        private void pbMusica1_MouseLeave(object sender, EventArgs e)
        {
            _playerMusica.Stop();
        }

        private void pbMusica2_MouseHover(object sender, EventArgs e)
        {
            _playerMusica = new SoundPlayer(Properties.Resources.GoodVibes);
            _playerMusica.Play();
        }

        private void pbMusica2_MouseLeave(object sender, EventArgs e)
        {
            _playerMusica.Stop();
        }

        private void pbMusica3_MouseHover(object sender, EventArgs e)
        {
            _playerMusica = new SoundPlayer(Properties.Resources.BoomBaby);
            _playerMusica.Play();
        }

        private void pbMusica3_MouseLeave(object sender, EventArgs e)
        {
            _playerMusica.Stop();
        }
        #endregion
        #endregion
        #endregion
        //metodi ed eventi utilizzati per la gestione del background
        #region Background
        /// <summary>
        /// funzione che permette la scelta del background di gioco
        /// </summary>
        /// <param name="background">enumeratore che contiene il background scelto</param>
        /// <param name="nomeBackground">stringa che contiene il nome del background scelto</param>
        private void ScegliBackground(Program.eBACKGROUND background, string nomeBackground, int posizioneY)
        {
            Program._backgroundScelta = background;//assegna il background scelto dall'utente alla variabile di tipo e.BACKGROUND
            pbSelezioneBackground.Location = new Point(pbSelezioneBackground.Location.X, posizioneY);
        }
        //--------------------------------------scelta dell'utente-----------------------------------------
        private void pbBackgroundRandom_Click(object sender, EventArgs e)//pictureBox che permette la scelta casuale del background
        {
            RiproduciSuonoBottone();
            int _numeroBackground = rnd.Next(0, 3);//variabile che assume il valore random
            switch (_numeroBackground)//switch che imposta il background in base al valore random
            {
                case 0:
                    ScegliBackground(Program.eBACKGROUND.Palcoscenico, "Palcoscenico",397);//richiamo alla funzione
                    break;
                case 1:
                    ScegliBackground(Program.eBACKGROUND.Tetto, "Tetto",652);//richiamo alla funzione
                    break;
                case 2:
                    ScegliBackground(Program.eBACKGROUND.StreetZone, "StreetZone",900);//richiamo alla funzione
                    break;
            }
        }
        private void pbBackground1_Click(object sender, EventArgs e)//pictureBox per la scelta del primo sfondo
        {
            RiproduciSuonoBottone();
            ScegliBackground(Program.eBACKGROUND.Palcoscenico, "Palcoscenico",397);//richiamo alla funzione
        }
        private void pbBackground2_Click(object sender, EventArgs e)//pictureBox per la scelta del secondo sfondo
        {
            RiproduciSuonoBottone();
            ScegliBackground(Program.eBACKGROUND.Tetto, "Tetto",652);//richiamo alla funzione
        }
        private void pbBackground3_Click(object sender, EventArgs e)//pictureBox per la scelta del terzo sfondo
        {
            RiproduciSuonoBottone();
            ScegliBackground(Program.eBACKGROUND.StreetZone, "StreetZone",900);//richiamo alla funzione
        }
        #endregion
        //metodi ed eventi utilizzati per la gestione del timer
        #region Timer
        /// <summary>
        /// funzione che permette la scelta della durata della partita
        /// </summary>
        /// <param name="timer">enumeratore che contiene la durata della partita scelta dall'utente</param>
        /// <param name="nomeTimer">stringa che contiene il nome del timer</param>
        private void ScegliTimer(Program.eDURATA_PARTITA timer, string nomeTimer,int posizioneY)
        {
            Program._timerScelto = timer;//assegna il timer scelto dall'utente alla variabile di tipo e.BACKGROUND
            pbSelezioneTimer.Location = new Point(pbSelezioneTimer.Location.X, posizioneY);
        }
        //--------------------------------------scelta dell'utente-----------------------------------------
        private void pbTimerBlitz_Click(object sender, EventArgs e)//PictureBox che permette la scelta del primo timer
        {
            RiproduciSuonoBottone();
            ScegliTimer(Program.eDURATA_PARTITA.Blitz, "Blitz",383);//richiamo alla funzione
        }
        private void pbTimerChill_Click(object sender, EventArgs e)//PictureBox che permette la scelta del secondo timer
        {
            RiproduciSuonoBottone();
            ScegliTimer(Program.eDURATA_PARTITA.Chill, "Chill",669);//richiamo alla funzione
        }
        private void pbTimerEterno_Click(object sender, EventArgs e)//PictureBox che permette la scelta del terzo timer
        {
            RiproduciSuonoBottone();
            ScegliTimer(Program.eDURATA_PARTITA.Eterno, "Eterno",954);//richiamo alla funzione
        }
        #endregion
    }
}