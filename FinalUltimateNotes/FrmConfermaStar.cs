using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace FinalUltimateNotes
{
    public partial class FrmConfermaStar : Form
    {
        //variabile per la form
        #region Strutture Dati
        Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE _personaggioPrimoGiocatore; //variabile di tipo ePERSONAGGIOSCELTOPRIMOGIOCATORE per la scelta della star scelta dal primo giocatore
        Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE _personaggioSecondoGiocatore; //variabile di tipo ePERSONAGGIOSCELTOSECONDOGIOCATORE per la scelta della star scelta dal secondo giocatore
        Program.ePERSONAGGIO _personaggio; //variabile di tipo ePERSONAGGIO per le star
        System.Media.SoundPlayer _playerSoundEffectBottoneSelezionato = new System.Media.SoundPlayer();

        #endregion
        //funzioni e procedure usate nella form
        #region Metodi
        /// <summary>
        /// Inizializzazione dei compononenti per la form
        /// </summary>
        /// <param name="personaggioPrimoGiocatore">parametro che contiene il personaggio scelto dal primo giocatore di tipo ePERSONAGGIOSCELTOPRIMOGIOCATORE</param>
        /// <param name="personaggioSecondoGiocatore">parametro che contiene il personaggio scelto dal secondo giocatore di tipo ePERSONAGGIOSCELTOSECONDOGIOCATORE</param>
        /// <param name="personaggio">parametro che contiene il personaggio scelto dal giocatore attuale</param>
        public FrmConfermaStar(Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE personaggioPrimoGiocatore, Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE personaggioSecondoGiocatore, Program.ePERSONAGGIO personaggio)
        {
            InitializeComponent();
            _personaggioPrimoGiocatore = personaggioPrimoGiocatore; //assegno alla variabile il personaggio scelto dal primo giocatore
            _personaggioSecondoGiocatore = personaggioSecondoGiocatore; //assegno alla variabile il personaggio scelto dal secondo giocatore
            _personaggio = personaggio; //assegno alla variabile il personaggio scelto dal giocatore attuale che ha scelto il personaggio
        }

        private void RiproduciSuonoBottone()
        {
            _playerSoundEffectBottoneSelezionato = new SoundPlayer(Properties.Resources.SoundEffectButton);//riproduce il suono del bottone
            _playerSoundEffectBottoneSelezionato.Play();
        }
        /// <summary>
        /// Procedura per rendere visibile la picture box della star
        /// </summary>
        /// <param name="èVisibile">parametro di tipo booleano che indica se è visibile o no la picture box</param>
        private void MostraPictureBoxCorrispondente(bool èVisibile)
        {
            //switch per controllare con una singola variabile quale picture box della star va resa visibile o no
            switch (_personaggio)//indica la star scelta dal giocatore attuale
            {
                case Program.ePERSONAGGIO.Milo: //se il giocatore attuale ha scelto come star Milo
                    pbConfermaMilo.Visible = èVisibile; //manipolo la visibilità della picture box della star Milo
                    break;//interruzione forzata per uscire dallo switch

                case Program.ePERSONAGGIO.LilKodi://se il giocatore attuale ha scelto come star LilKodi
                    pbConfermaLilKodi.Visible = èVisibile;//manipolo la visibilità della picture box della star LilKodi
                    break;//interruzione forzata per uscire dallo switch

                case Program.ePERSONAGGIO.Kali://se il giocatore attuale ha scelto come star Kali
                    pbConfermaKali.Visible = èVisibile;//manipolo la visibilità della picture box della star Kali
                    break;//interruzione forzata per uscire dallo switch

                case Program.ePERSONAGGIO.Duskell://se il giocatore attuale ha scelto come star Duskell
                    pbConfermaDuskell.Visible = èVisibile;//manipolo la visibilità della picture box della star Duskell
                    break;//interruzione forzata per uscire dallo switch
            }
        }

        /// <summary>
        /// procedura per disibilitare la scelta al prossimo giocatore della star scelta dal giocatore attuale
        /// </summary>
        private void DisabilitaScelta()
        {
            //switch per controllare con una singola variabile quale star va disabilitata nella form di selezione star
            switch (_personaggio)//indica la star da disabilitare
            {
                case Program.ePERSONAGGIO.Milo://se il giocatore attuale ha scelto come star Milo
                    Program._visibilitàSceltaMilo = false; //disabilito la visabilità della scelta della star Milo
                    break;//interruzione forzata per uscire dallo switch

                case Program.ePERSONAGGIO.LilKodi://se il giocatore attuale ha scelto come star LilKodi
                    Program._visibilitàSceltaLilKodi = false;//disabilito la visabilità della scelta della star LilKodi
                    break;//interruzione forzata per uscire dallo switch

                case Program.ePERSONAGGIO.Kali://se il giocatore attuale ha scelto come star Kali
                    Program._visibilitàSceltaKali = false;//disabilito la visabilità della scelta della star Kali
                    break;//interruzione forzata per uscire dallo switch

                case Program.ePERSONAGGIO.Duskell://se il giocatore attuale ha scelto come star Duskell
                    Program._visibilitàSceltaDuskell = false;//disabilito la visabilità della scelta della star Duskell
                    break;//interruzione forzata per uscire dallo switch
            }
        }

        /// <summary>
        /// procedura per memorizzare la scelta del giocatore attuale
        /// </summary>
        private void MemorizzaScelta()
        {
            //controllo quale dei due giocatori è quello attuale che ha confermato la scelta della star
            if (Program._giocatoreIniziale == Program.eGIOCATORE_INIZIALE.PrimoGiocatore) //se il giocatore ad aver iniziato la scelta è il primo
                Program._personaggioSceltoPrimoGiocatore = _personaggioPrimoGiocatore; //allora assegno al personaggio scelto dal primo giocatore la star confermata
            else //altrimenti se il giocatore ad aver iniziato la scelta è il secondo
                Program._personaggioSceltoSecondoGiocatore = _personaggioSecondoGiocatore;//allora assegno al personaggio scelto dal secondo giocatore la star confermata
        }

        private void Continua()
        {
            //controllo se entrambi i giocatori hanno scelto la rispettiva star
            if (Program._numeroGiocatori < 2) //se il numero di giocatori che hanno scelto sono minori di due 
            {
                if (Program._giocatoreIniziale == Program.eGIOCATORE_INIZIALE.PrimoGiocatore) //Se il giocatore che ha iniziato a scegliere la star è il primo
                {
                    //vado alla form dove mostro a chi tocca scegliere
                    FrmGiocatoreIniziale frmGiocatoreIniziale = new FrmGiocatoreIniziale(Program.eGIOCATORE_INIZIALE.SecondoGiocatore);//passo come parametro il secondo giocatore poichè tocca a lui scegliere
                    frmGiocatoreIniziale.Show();

                    MostraPictureBoxCorrispondente(false); //chiamata alla procedura per disabilitare la visabilità della picture box della star così da alleggerire il processo

                    this.Close();//chiudo la seguente form
                }
                else//altrimenti se il giocatore che ha iniziato a scegliere la star è il secondo
                {
                    //vado alla form dove mostro a chi tocca scegliere
                    FrmGiocatoreIniziale frmGiocatoreIniziale = new FrmGiocatoreIniziale(Program.eGIOCATORE_INIZIALE.PrimoGiocatore);//passo come parametro il primo giocatore poichè tocca a lui scegliere
                    frmGiocatoreIniziale.Show();

                    MostraPictureBoxCorrispondente(false); //chiamata alla procedura per disabilitare la visabilità della picture box della star così da alleggerire il processo

                    this.Close();//chiudo la seguente form
                }
            }
            else //entrambi i giocatori hanno scelto la rispettiva star
            {
                //va alla form del gioco effettivo
                FrmGioco frmGioco = new FrmGioco();
                frmGioco.Show();

                MostraPictureBoxCorrispondente(false); //chiamata alla procedura per disabilitare la visabilità della picture box della star così da alleggerire il processo

                this.Close();//chiudo la seguente form
            }
        }

        #endregion
        //eventi scatenati nella form
        #region Eventi

        private void FrmConfermaStar_Load(object sender, EventArgs e)
        {
            MostraPictureBoxCorrispondente(true); //chiamata per rendere visibile la picture box della star scelta per una maggior usabilità visiva
        }
        

        private void pbConferma_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            MemorizzaScelta();  //chiamata per memorizzare la scelta dell'utente attuale per dopo
            DisabilitaScelta(); //chiamata per disabilitare al prossimo utente la star scelta dall'utente attuale 
            Continua();  //chiamata per continuare con il gioco
        }

       
        private void pbTornaIndietro_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone();
            //vado alla form di selezione star
            FrmSelezionaStar frmSelezionaStar = new FrmSelezionaStar();
            frmSelezionaStar.Show();

            MostraPictureBoxCorrispondente(false); //chiamata alla procedura per disabilitare la visabilità della picture box della star così da alleggerire il processo

            this.Close();//chiudo la seguente form
        }
        #endregion
    }
}