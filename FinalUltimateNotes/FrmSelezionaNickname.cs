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

using System.Media;//libreria per gestire gli effetti sonori

namespace FinalUltimateNotes
{
    public partial class FrmSelezionaNickname : Form
    {
        //variabili e strutture dati utilizzate nella form
        #region Strutture dati
        PrivateFontCollection fonts = new PrivateFontCollection();  //collezione che si occupa di raccogliere un font personalizzato presente nelle risorse del progetto

        System.Media.SoundPlayer _playerSoundEffect = new System.Media.SoundPlayer();  //oggetto per riprodurre effetti sonori
        #endregion
        public FrmSelezionaNickname()
        {
            InitializeComponent();
        }
        //Funzioni e procedure utilizzate nella form
        #region Metodi
        /// <summary>
        /// procedura che serve per riprodurre uil suono del bottone
        /// </summary>
        private void RiproduciSuonoBottone()
        {
            _playerSoundEffect = new SoundPlayer(Properties.Resources.SoundEffectButton);  //carica il suono del bottone
            _playerSoundEffect.Play();  //riproduce il suono
        }

        /// <summary>
        /// Procedura che fa scrivere all'utente nella textbox
        /// </summary>
        /// <param name="testo">indica la textbox del giocatore</param>
        /// <param name="coloreBlu">booleano che indica se la textbox è del primo giocatore e colora il testo di blu</param>
        private void InserisciTesto(TextBox testo, bool coloreBlu)
        {
            if (testo.ForeColor == System.Drawing.Color.LightGray) //se il colore del testo è grigio allora vuol dire che il testo è ancora con la scritta di default "Nickname..."
                testo.Text = String.Empty;//allora elimino il testo per poter far scrivere all'utente

            if (coloreBlu) //se il colore blu è vero
                testo.ForeColor = System.Drawing.Color.LightBlue;//allora è il primo giocatore e quindi coloro il suo testo di blu per renderlo più caratteristico
            else
                testo.ForeColor = System.Drawing.Color.Pink;//altrimenti è il secondo giocatore e quindi coloro il suo testo di rosa per renderlo più caratteristico

            testo.Font = new Font(fonts.Families[0], 40, FontStyle.Regular); //modifico il font della textbox con quello personalizzato
        }
        /// <summary>
        /// funzione che serve per rendere visibile un bottone
        /// </summary>
        /// <param name="btn"></param>
        /// <returns></returns>
        private bool RendiVisibileBottone(Button btn)
        {
            btn.Visible = true; //attivo la visibilità del bottone
            return btn.Visible; //restituisco la sua visibilità
        }

        /// <summary>
        /// procedura che controlla se entrambi i giocatori hanno completato i dati e fatto click su pronto
        /// </summary>
        private void ControllaEntrambiPronti()
        {
            if ((!btnPronto1.Visible && !btnPronto2.Visible) && (tbNickname1.Text != String.Empty && tbNickname2.Text != String.Empty) && (tbNickname1.ForeColor != System.Drawing.Color.LightGray && tbNickname2.ForeColor != System.Drawing.Color.LightGray))//controllo se entrambi i giocatori hanno inserito pronto, se hanno scritto il proprio nome e che non c'è scritto ancora "Nickname..." controllando che il colore del testo non sia grigio
            {
                Program._nomePrimoGiocatore = tbNickname1.Text.ToUpper().Trim(); //salvo nella variabile super globale del nome del primo giocatore il testo da lui scritto rendendelo in maiuscolo e scartando gli spazi iniziali e finali del testo
                Program._nomeSecondoGiocatore = tbNickname2.Text.ToUpper().Trim();//salvo nella variabile super globale del nome del secondo giocatore il testo da lui scritto rendendelo in maiuscolo e scartando gli spazi iniziali e finali del testo

                Random rnd = new Random(); //random che decide quale tra i due giocatori inizia per primo a scegliere la star
                int _risultato = rnd.Next(0, 2); //salvo il random che parte da 0 compreso a 2 in una variabile risultato
                if (_risultato == 0) //controllo se è uguale a zero allora tocca al primo giocatore a scegliere la star
                {
                    //passo alla form che mostra il lancio della moneta passando come parametro il primo giocatore, così da mostrare l'animazione apposta 
                    FrmGiocatoreIniziale frmGiocatoreIniziale = new FrmGiocatoreIniziale(Program.eGIOCATORE_INIZIALE.PrimoGiocatore);
                    frmGiocatoreIniziale.Show();  //mostra la form
                    frmGiocatoreIniziale.TopMost = true;  //porta la form in primo piano
                }
                else //altrimenti tocca al secondo giocatore
                {
                    //passo alla form che mostra il lancio della moneta passando come parametro il secondo giocatore, così da mostrare l'animazione apposta 
                    FrmGiocatoreIniziale frmGiocatoreIniziale = new FrmGiocatoreIniziale(Program.eGIOCATORE_INIZIALE.SecondoGiocatore);
                    frmGiocatoreIniziale.Show();  //mostra la form
                    frmGiocatoreIniziale.TopMost = true;  //porta la form in primo piano
                }
                Program._numeroGiocatori = 1; //indica il numero di giocatori che hanno scelto la star, parte da uno
                this.Close(); //chiudo la form
            }
        }
        /// <summary>
        /// procedura che controlla la validità del nickname del giocatore
        /// </summary>
        /// <param name="tbNickname">indica il nome del giocatore</param>
        /// <param name="btnPronto">indifca il bottone pronto di quel giocatore</param>
        private void GiocatorePronto(TextBox tbNickname, Button btnPronto)
        {
            string nickname = tbNickname.Text.Trim();//rimuovo eventuali spazi
            bool nomeValido = true;
            string msgErrore = "";

            if (nickname == String.Empty)
            {
                nomeValido = false;
                msgErrore = "Inserire un nickname prima di mettere pronto";
            }

            if (nomeValido && tbNickname1.Text.ToUpper() == tbNickname2.Text.Trim().ToUpper()) //verifica che i nickname siano diversi
            {
                nomeValido = false;
                msgErrore = "I due giocatori non possono avere lo stesso nickname, un po' di originalità!";
            }

            if (nomeValido)
            {
                //controllo se l'utente è già presente nell'array dei giocatori
                int posizioneGiocatore = RicercaSequenzialeConSentinella(nickname, ref Program._statisticheGiocatori);

                if (posizioneGiocatore != -1)//se è presente allora chiedo all'utente se vuole accedere a quel profilo
                {
                    _playerSoundEffect = new SoundPlayer(Properties.Resources.SoundEffectAlert);
                    _playerSoundEffect.Play();
                    DialogResult result = MessageBox.Show("Profilo di " + nickname + " è già registrato. Accedere al profilo?", "Accedi al Profilo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.No)
                    {
                        tbNickname.Text = string.Empty;
                        nomeValido = false;
                    }
                    else
                    {
                        _playerSoundEffect = new SoundPlayer(Properties.Resources.SoundEffectAlert);
                        _playerSoundEffect.Play();
                        MessageBox.Show("Sei accesso al profilo di " + nickname + " con successo.", "Accesso Effettuato", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }

                if (nomeValido)
                {
                    tbNickname.Text = nickname;
                    tbNickname.ReadOnly = true; //rendo il campo non modificabile
                    btnPronto.Visible = false; //nascondo il bottone pronto

                    ControllaEntrambiPronti(); //verifico se si può procedere
                }
            }
            else
            {
                _playerSoundEffect = new SoundPlayer(Properties.Resources.SoundEffectAlert);
                _playerSoundEffect.Play();
                MessageBox.Show(msgErrore, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// funzione che effettua una ricerca con sentinella del nickname nel vettore dei giocatori registrati
        /// </summary>
        /// <param name="nomeDaCercare">giocatore da cercare</param>
        /// <param name="nomiGiocatori">array con tutti i giocatori </param>
        /// <returns></returns>
        public int RicercaSequenzialeConSentinella(string nomeDaCercare, ref Program.sSTATISTICHE_GIOCATORE[] nomiGiocatori)
        {
            if (nomiGiocatori == null || nomiGiocatori.Length == 0)
                return -1;//restituisco -1 se l'array dei giocatori è di dimensione 0 oppure se è nullo

            Program.sSTATISTICHE_GIOCATORE[] tempArray = new Program.sSTATISTICHE_GIOCATORE[nomiGiocatori.Length + 1];
            for (int i = 0; i < nomiGiocatori.Length; i++)
                tempArray[i] = nomiGiocatori[i];

            tempArray[tempArray.Length - 1].nicknameGiocatore = nomeDaCercare;

            int j = 0;
            while (j < tempArray.Length && tempArray[j].nicknameGiocatore.ToLower() != nomeDaCercare.ToLower())
                j++;

            if (j < nomiGiocatori.Length)
                return j;//restituisco la posizione in cui è stato trovato il giocatore
            return -1;//restituisco -1 se non trovato
        }
        #endregion
        //Eventi scatenati nella form
        #region Eventi
        private void FrmSelezionaNickname_Load(object sender, EventArgs e)
        {
            string fontPath = Path.Combine(Application.StartupPath, "Resources", "SpecialGothicExpandedOne-Regular.ttf");//definizione del percorso al file del font personalizzato 
            fonts.AddFontFile(fontPath);//registrazione del font nel sistema di gestione font dell'applicazione

            //Modifico il font per ogni label presente con il font personalizzato
            lblNickname1.Font = new Font(fonts.Families[0], 60, FontStyle.Bold);
            lblNickname2.Font = new Font(fonts.Families[0], 60, FontStyle.Bold);

            lblPrimoGiocatore.Font = new Font(fonts.Families[0], 30, FontStyle.Regular);
            lblSecondoGiocatore.Font = new Font(fonts.Families[0], 30, FontStyle.Regular);

            tbNickname1.Font = new Font(fonts.Families[0], 30, FontStyle.Italic);
            tbNickname2.Font = new Font(fonts.Families[0], 30, FontStyle.Italic);

            btnPronto1.Font = new Font(fonts.Families[0], 40, FontStyle.Italic);
            btnPronto2.Font = new Font(fonts.Families[0], 40, FontStyle.Italic);
        }
       

        private void btPronto1_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();  //riproduce suono
            GiocatorePronto(tbNickname1, btnPronto1);  //gestisce il click del bottone pronto per il primo giocatore
        }

        private void btPronto2_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();  //riproduce suono
            GiocatorePronto(tbNickname2, btnPronto2);  //gestisce il click del bottone pronto per il secondo giocatore
        }
        

        private void tbNickname1_KeyPress(object sender, KeyPressEventArgs e)
        {
            InserisciTesto(tbNickname1, true); //chiamata alla procedura per immettere il testo, come parametro passo la textbox del primo giocatore e indico che il colore blu è vero
            if (tbNickname1.ForeColor != System.Drawing.Color.LightGray || tbNickname1.Text != "")
                btnPronto1.Visible = RendiVisibileBottone(btnPronto1);  //mostra il bottone pronto
        }

        private void tbNickname2_KeyPress(object sender, KeyPressEventArgs e)
        {
            InserisciTesto(tbNickname2, false);//chiamata alla procedura per immettere il testo, come parametro passo la textbox del secondo giocatore e indico che il colore blu è falso perchè deve essere rosa
            if (tbNickname2.ForeColor != System.Drawing.Color.LightGray || tbNickname2.Text != "")//controllo se il colore della
                btnPronto2.Visible = RendiVisibileBottone(btnPronto2);  //mostra il bottone pronto
        }

        private void pbTornaIndietro_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();  //riproduce suono bottone
            DialogResult dr = MessageBox.Show("Stai per tornare al menù, Procedere?", "Chiudi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
                this.Close();  //chiude la form se confermato
        }

        private void pbFinalità_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();  //riproduce suono bottone
            FrmFinalità frmFinalità = new FrmFinalità();  //apre la form delle finalità
            frmFinalità.ShowDialog();  //mostra la form in modalità dialogo
        }
        #endregion
    }
}
