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
    public partial class FrmSelezionaStar : Form
    {
        public FrmSelezionaStar()
        {
            InitializeComponent(); 
        }

        private void FrmSelezionaStar_Load(object sender, EventArgs e)
        {
            //Disabilita o abilita le star in base alla visibilità salvata nel programma  
            DisabilitaStar(Program._visibilitàSceltaMilo, ptSceltaMilo, pbMiloDisattivata);
            DisabilitaStar(Program._visibilitàSceltaDuskell, ptSceltaDuskell, pbDuskellDisattivata);
            DisabilitaStar(Program._visibilitàSceltaKali, ptSceltaKali, pbKaliDisattivata);
            DisabilitaStar(Program._visibilitàSceltaLilKodi, ptSceltaLilKodi, pbLilKodiDisattivata);
        }

        private void DisabilitaStar(bool visibilitàSceltaStar, PictureBox sceltaStar, PictureBox sceltaStarDisattivata)
        {
            //Se la star non è visibile, disabilita la PictureBox della scelta e mostra l'immagine disattivata con il filtro di grigi 
            if (!visibilitàSceltaStar)
            {
                sceltaStar.Enabled = false;  //Disabilita l'interazione con la PictureBox  
                sceltaStarDisattivata.Visible = true;  //Mostra l'immagine della star disattivata  
            }
        }
        #region Scelte Star del giocatore
        private void ptSceltaMilo_Click(object sender, EventArgs e)
        {
            //Quando si clicca su Milo, apre la form di conferma passandogli i valori relativi a Milo  
            FrmConfermaStar frmConfermaStar = new FrmConfermaStar(Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.MiloPrimoGiocatore, Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.MiloSecondoGiocatore, Program.ePERSONAGGIO.Milo);
            frmConfermaStar.Show(); 
            this.Close();  //Chiude la form corrente  
        }

        private void ptSceltaDuskell_Click(object sender, EventArgs e)
        {
            //Quando si clicca su Duskell, apre la form di conferma con i dati di Duskell  
            FrmConfermaStar frmConfermaStar = new FrmConfermaStar(Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.DuskellPrimoGiocatore, Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.DuskellSecondoGiocatore, Program.ePERSONAGGIO.Duskell);
            frmConfermaStar.Show();
            this.Close(); //Chiude la form corrente  
        }

        private void ptSceltaLilKodi_Click(object sender, EventArgs e)
        {
            //Quando si clicca su LilKodi, apre la form di conferma con i dati di LilKodi  
            FrmConfermaStar frmConfermaStar = new FrmConfermaStar(Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.LilKodiPrimoGiocatore, Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.LilKodiSecondoGiocatore, Program.ePERSONAGGIO.LilKodi);
            frmConfermaStar.Show();
            this.Close(); //Chiude la form corrente  
        }

        private void ptSceltaKali_Click(object sender, EventArgs e)
        {
            //Quando si clicca su Kali, apre la form di conferma con i dati di Kali  
            FrmConfermaStar frmConfermaStar = new FrmConfermaStar(Program.ePERSONAGGIOSCELTOPRIMOGIOCATORE.KaliPrimoGiocatore, Program.ePERSONAGGIOSCELTOSECONDOGIOCATORE.KaliSecondoGiocatore, Program.ePERSONAGGIO.Kali);
            frmConfermaStar.Show();
            this.Close(); //Chiude la form corrente  
        }
        #endregion
    }
}
