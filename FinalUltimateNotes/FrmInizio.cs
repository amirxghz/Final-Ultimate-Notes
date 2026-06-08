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
    public partial class FrmInizio : Form
    {
        PrivateFontCollection fonts = new PrivateFontCollection();  //collezione che si occupa di raccogliere un font personalizzato presente nelle risorse del progetto

        System.Media.SoundPlayer _playerSoundEffectBottoneSelezionato = new System.Media.SoundPlayer(); //player per gli effetti sonori dei pulsanti

        public FrmInizio()
        {
            InitializeComponent();
        }

        //Funzioni e procedure utilizzate nella form
        #region Metodi
        /// <summary>
        /// Salva la classifica su file CSV
        /// </summary>
        private void SalvaClassifica()
        {
            try
            {
                //verifica se ci sono statistiche da salvare
                if (Program._statisticheGiocatori.Length > 0)
                {
                    //crea la directory se non esiste
                    string directory = Path.GetDirectoryName(Program._percorsoFile);
                    if (!Directory.Exists(directory) && directory != string.Empty)
                        Directory.CreateDirectory(directory);

                    //scrive tutte le statistiche nel file CSV
                    using (StreamWriter sw = new StreamWriter(Program._percorsoFile))
                    {
                        int i = 0;
                        while (i < Program._statisticheGiocatori.Length)
                        {
                            sw.WriteLine(StatisticheCSV(Program._statisticheGiocatori[i]));
                            i++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //mostra messaggio di errore se il salvataggio fallisce
                MessageBox.Show("Errore durante il salvataggio della classifica: " + ex.Message, "Errore Salvataggio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carica la classifica da file CSV
        /// </summary>
        private void CaricaClassifica()
        {
            try
            {
                //verifica se il file esiste
                if (File.Exists(Program._percorsoFile))
                {
                    //inizializza l'array delle statistiche
                    Program._statisticheGiocatori = new Program.sSTATISTICHE_GIOCATORE[0];

                    //legge tutte le righe dal file
                    using (StreamReader sr = new StreamReader(Program._percorsoFile))
                    {
                        while (!sr.EndOfStream)
                        {
                            string riga = sr.ReadLine();
                            //processa solo righe non vuote
                            if (!string.IsNullOrWhiteSpace(riga))
                            {
                                Program.sSTATISTICHE_GIOCATORE statistiche = StatisticheDaCSV(riga);
                                //aggiunge solo statistiche valide con nickname
                                if (!string.IsNullOrEmpty(statistiche.nicknameGiocatore))
                                {
                                    Array.Resize(ref Program._statisticheGiocatori, Program._statisticheGiocatori.Length + 1);
                                    Program._statisticheGiocatori[Program._statisticheGiocatori.Length - 1] = statistiche;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //mostra messaggio di errore e inizializza array vuoto
                MessageBox.Show("Errore durante il caricamento della classifica: " + ex.Message, "Errore Caricamento", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Program._statisticheGiocatori = new Program.sSTATISTICHE_GIOCATORE[0];
            }
        }

        /// <summary>
        /// Converte una struttura sSTATISTICHE_GIOCATORE in una riga CSV
        /// </summary>
        private string StatisticheCSV(Program.sSTATISTICHE_GIOCATORE statistiche)
        {
            //gestisce le virgolette nel nickname per il formato CSV
            string nicknameAggiornato = $"\"{statistiche.nicknameGiocatore.Replace("\"", "\"\"")}\"";
            return $"{nicknameAggiornato},{statistiche.partiteGiocate},{statistiche.vittorie},{statistiche.tassoVittorie}";
        }

        /// <summary>
        /// Converte una riga CSV in una struttura sSTATISTICHE_GIOCATORE
        /// </summary>
        private Program.sSTATISTICHE_GIOCATORE StatisticheDaCSV(string riga)
        {
            Program.sSTATISTICHE_GIOCATORE statistiche = new Program.sSTATISTICHE_GIOCATORE();
            string[] parti = DividiCSV(riga);

            //verifica che ci siano tutti i 4 campi necessari
            if (parti.Length == 4)
            {
                statistiche.nicknameGiocatore = parti[0];
                statistiche.partiteGiocate = Convert.ToInt32(parti[1]);
                statistiche.vittorie = Convert.ToInt32(parti[2]);
                statistiche.tassoVittorie = Convert.ToSingle(parti[3]);
            }

            return statistiche;
        }

        /// <summary>
        /// Divide una riga CSV considerando le virgolette
        /// </summary>
        private string[] DividiCSV(string riga)
        {
            string[] risultato = new string[4];
            int indiceRisultato = 0;
            bool dentroVirgolette = false;
            string campo = "";

            //analizza carattere per carattere la riga CSV
            for (int i = 0; i < riga.Length; i++)
            {
                char c = riga[i];
                if (c == '"')
                    //gestisce le virgolette per i campi quotati
                    dentroVirgolette = !dentroVirgolette;
                else if (c == ',' && !dentroVirgolette)
                {
                    //separa i campi solo se la virgola è fuori dalle virgolette
                    if (indiceRisultato < risultato.Length)
                    {
                        risultato[indiceRisultato] = campo;
                        indiceRisultato++;
                        campo = "";
                    }
                }
                else
                    //aggiunge il carattere al campo corrente
                    campo += c;
            }
            //aggiunge l'ultimo campo
            if (indiceRisultato < risultato.Length)
                risultato[indiceRisultato] = campo;
            return risultato;
        }

        /// <summary>
        /// Procedura va alla form di personalizzazione
        /// </summary>
        private void VaiFormPersonalizzazione()
        {
            FrmPersonalizzazione frmPersonalizzazione = new FrmPersonalizzazione();
            frmPersonalizzazione.ShowDialog();
        }

        /// <summary>
        /// Procedura va alla form di selezione nickname
        /// </summary>
        private void VaiFormSelezionaNickname()
        {
            FrmSelezionaNickname frmSelezionaNickname = new FrmSelezionaNickname();
            frmSelezionaNickname.ShowDialog();
        }

        /// <summary>
        /// Procedura va alla form classifica
        /// </summary>
        private void VaiFormClassifica()
        {
            FrmClassifica frmClassifica = new FrmClassifica();
            frmClassifica.ShowDialog();
        }
        /// <summary>
        /// procedura per riprodurre da un player il sound effect dei bottoni
        /// </summary>
        private void RiproduciSuonoBottone()
        {
            _playerSoundEffectBottoneSelezionato = new SoundPlayer(Properties.Resources.SoundEffectButton);
            _playerSoundEffectBottoneSelezionato.Play();
        }
        /// <summary>
        /// procedura per uscire dal gioco
        /// </summary>
        private void ChiudiSW()
        {
            DialogResult dr = MessageBox.Show("Stai per chiudere Final Ultimate Notes, Procedere?", "Chiudi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
                Application.Exit();
        }
        #endregion
        //eventi scatenati nella form
        #region Eventi
        private void FrmInizio_Load(object sender, EventArgs e)
        {
            CaricaClassifica(); //carica le statistiche dei giocatori dal file CSV

            string fontPath = Path.Combine(Application.StartupPath, "Resources", "SpecialGothicExpandedOne-Regular.ttf");//definizione del percorso al file del font personalizzato 
            fonts.AddFontFile(fontPath);//registrazione del font nel sistema di gestione font dell'applicazione
            
            //applica il font personalizzato alle label principali del menu
            lblGioca.Font = new Font(fonts.Families[0], 80, FontStyle.Bold);
            lblPersonalizzazione.Font = new Font(fonts.Families[0], 35, FontStyle.Bold);
            lblClassifica.Font = new Font(fonts.Families[0], 35, FontStyle.Bold);
            lblEsci.Font = new Font(fonts.Families[0], 18, FontStyle.Bold);
        }

        private void FrmInizio_FormClosing(object sender, FormClosingEventArgs e)
        {
            SalvaClassifica();
        }
        private void pbGioca_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            VaiFormSelezionaNickname();
        }

        private void lblGioca_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            VaiFormSelezionaNickname();
        }

        private void pbImpostazioni_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            VaiFormPersonalizzazione();
        }

        private void lblImpostazioni_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            VaiFormPersonalizzazione();
        }

        private void lblClassifica_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            VaiFormClassifica();
        }

        private void pbClassifica_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            VaiFormClassifica();
        }

        private void pbEsci_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            ChiudiSW();
        }

        private void lblEsci_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            ChiudiSW();
        }
        #endregion
    }
}
