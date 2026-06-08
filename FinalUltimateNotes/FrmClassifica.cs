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

using System.Media;//libreria che si occupa di gestire gli effetti sonori


namespace FinalUltimateNotes
{
    public partial class FrmClassifica : Form
    {
        //variabili per la form
        #region Strutture dati  
        PrivateFontCollection fonts = new PrivateFontCollection(); //raccoglie font personalizzati dalle risorse

        System.Media.SoundPlayer _playerSoundEffectBottoneSelezionato = new System.Media.SoundPlayer(); //player per effetti sonori dei pulsanti

        Program.sSTATISTICHE_GIOCATORE[] _statisticheGiocatoriCercato = null;  //array per memorizzare risultati di ricerca 

        bool _modalitàRicerca = false;  //indica se siamo in modalità ricerca o visualizzazione completa
        public enum eORDINA_PER
        {
            Nickname, //ordinamento per nome giocatore
            Partite, //ordinamento per partite giocate
            Vittorie, //ordinamento per vittorie
            WinRate, //ordinamento per percentuale vittorie
        }
        bool _tipoOrdinamentoDecrescente = true;  //controlla direzione dell'ordinamento (crescente o decrescente)

        #endregion 
        public FrmClassifica()
        {
            InitializeComponent(); 
        }

        //funzioni e procedure
        #region Metodi
        /// <summary>
        /// procedura per riprodurre il suono di quando si clicca su un bottone 
        /// </summary>
        private void RiproduciSuonoBottone()
        {
            _playerSoundEffectBottoneSelezionato = new SoundPlayer(Properties.Resources.SoundEffectButton); //carica effetto sonoro
            _playerSoundEffectBottoneSelezionato.Play(); //riproduce il suono
        }
        /// <summary>
        /// proceudra per popolare la combo box per scegliere per cosa ordinare la list view
        /// </summary>
        private void CaricaComboBoxOrdinamento()
        {
            for (int i = 0; i < 4; i++)
                cbOrdinaPer.Items.Add(eORDINA_PER.Nickname + i); //popola combobox con opzioni di ordinamento
        }
        /// <summary>
        /// procedura che carica i dati della classifica dato il percorso del file
        /// </summary>
        private void CaricaClassifica()
        {
            try
            {
                if (File.Exists(Program._percorsoFile)) //controlla se il file esiste
                {
                    Program._statisticheGiocatori = new Program.sSTATISTICHE_GIOCATORE[0]; //inizializza array vuoto
                    using (StreamReader sr = new StreamReader(Program._percorsoFile)) //apre file in lettura
                    {
                        int contaLinee = 0; //contatore righe lette
                        while (!sr.EndOfStream) //finché ci sono righe da leggere
                        {
                            string riga = sr.ReadLine(); //legge una riga
                            contaLinee++; //incrementa contatore

                            if (!string.IsNullOrWhiteSpace(riga)) //verifica che la riga non sia vuota
                            {
                                Program.sSTATISTICHE_GIOCATORE statistiche = StatisticheDaCSV(riga); //converte riga in oggetto statistiche
                                if (!string.IsNullOrEmpty(statistiche.nicknameGiocatore)) //verifica nickname valido
                                {
                                    Array.Resize(ref Program._statisticheGiocatori, Program._statisticheGiocatori.Length + 1); //aumenta dimensione array
                                    Program._statisticheGiocatori[Program._statisticheGiocatori.Length - 1] = statistiche; //aggiunge statistiche all'array
                                }
                            }
                        }
                    }
                }
                else
                    Program._statisticheGiocatori = new Program.sSTATISTICHE_GIOCATORE[0]; //inizializza array vuoto se file non esiste
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante il caricamento della classifica: " + ex.Message, "Errore Classifica", MessageBoxButtons.OK, MessageBoxIcon.Error); //mostra errore
                Program._statisticheGiocatori = new Program.sSTATISTICHE_GIOCATORE[0]; //inizializza array vuoto in caso di errore
            }
        }

        /// <summary>
        /// funzione che data una riga del file csv, le converte in sSTATISTICHE_GIOCATORE
        /// </summary>
        /// <param name="riga">indica la riga del file csv con le statistiche</param>
        /// <returns></returns>
        private Program.sSTATISTICHE_GIOCATORE StatisticheDaCSV(string riga)
        {
            Program.sSTATISTICHE_GIOCATORE statistiche = new Program.sSTATISTICHE_GIOCATORE(); //crea nuovo sSTATISTICHE_GIOCATORE del giocatore
            string[] parti = DividiCSV(riga); //divide la riga CSV in colonne

            if (parti.Length == 4) //verifica numero corretto di campi
            {
                statistiche.nicknameGiocatore = parti[0]; //assegna nickname
                statistiche.partiteGiocate = Convert.ToInt32(parti[1]); //converte e assegna partite
                statistiche.vittorie = Convert.ToInt32(parti[2]); //converte e assegna vittorie
                statistiche.tassoVittorie = Convert.ToSingle(parti[3]); //converte e assegna tasso vittorie
            }

            return statistiche; //restituisce le statistiche complete del giocatore
        }
        /// <summary>
        /// funzione che data una riga csv, restituisce un'array con i vari campi delle statistiche
        /// </summary>
        /// <param name="riga">indica il csv con le varie statistiche divise con la virgola</param>
        /// <returns></returns>
        private string[] DividiCSV(string riga)
        {
            string[] risultato = new string[4]; //array per risultati
            int indiceRisultato = 0; //indice corrente nell'array
            bool dentroVirgolette = false; //booleano per gestire virgolette
            string campo = ""; //campo corrente

            for (int i = 0; i < riga.Length; i++) //scorre ogni carattere
            {
                char c = riga[i]; //carattere corrente
                if (c == '"')
                    dentroVirgolette = !dentroVirgolette; //inverte stato virgolette
                else if (c == ',' && !dentroVirgolette) //virgola fuori da virgolette
                {
                    if (indiceRisultato < risultato.Length) //verifica indice valido
                    {
                        risultato[indiceRisultato] = campo; //salva campo corrente
                        indiceRisultato++; //passa al campo successivo
                        campo = ""; //reset campo
                    }
                }
                else
                    campo += c; //aggiunge carattere al campo
            }
            if (indiceRisultato < risultato.Length)
                risultato[indiceRisultato] = campo; //salva ultimo campo
            return risultato; //restituisce array di campi
        }

        /// <summary>
        /// procedura che data la list view e un'array, popola la list view con uqell'array
        /// </summary>
        /// <param name="classifica">indica la list view</param>
        /// <param name="statisticheGiocatori">indica l'array da far popolare</param>
        private void PopolaListView(ListView classifica, ref Program.sSTATISTICHE_GIOCATORE[] statisticheGiocatori)
        {
            try
            {
                classifica.Items.Clear(); //cancella elementi esistenti
                bool rigaBianca = false; //booleano per alternare colori per una lettura facilitata della listview
                for (int i = 0; i < statisticheGiocatori.Length; i++) //scorre tutte le statistiche
                {
                    ListViewItem lvi = new ListViewItem(statisticheGiocatori[i].nicknameGiocatore); //crea elemento con nickname
                    lvi.SubItems.Add(statisticheGiocatori[i].partiteGiocate.ToString()); //aggiunge partite
                    lvi.SubItems.Add(statisticheGiocatori[i].vittorie.ToString()); //aggiunge vittorie
                    lvi.SubItems.Add((statisticheGiocatori[i].tassoVittorie.ToString("F0")) + "%"); //aggiunge percentuale vittorie

                    if (rigaBianca)
                        lvi.BackColor = System.Drawing.Color.White; //imposta sfondo bianco
                    else
                        lvi.BackColor = System.Drawing.Color.LightGray; //imposta sfondo grigio

                    rigaBianca = !rigaBianca; //alterna booleano per il colore

                    classifica.Items.Add(lvi); //aggiunge elemento alla list view
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante la visualizzazione della classifica: " + ex.Message, "Errore Visualizzazione", MessageBoxButtons.OK, MessageBoxIcon.Error); //mostra errore
            }
        }

        /// <summary>
        /// funzione che data la larghezza di una colonna e la larghezza della listview, al ridimensionamento della form essa restituisce la larghezza della colonna in  proporzione alla dimensione della form
        /// </summary>
        /// <param name="larghezzaColonna">indica la larghezza della colonna della listview</param>
        /// <param name="larghezzaListView">indica l'intera larghezza della lsitviw</param>
        /// <returns></returns>
        private int RidimensionaLarghezzaColonna(int larghezzaColonna, int larghezzaListView)
        {
            larghezzaColonna = larghezzaListView / 4; //distribuisce equamente lo spazio
            return larghezzaColonna; //restituisce larghezza calcolata
        }

        /// <summary>
        /// procedura che ordina i dati in modo crescente o decrescente in base a cosa seleziona l'utente
        /// </summary>
        private void OrdinamentoDecresenteCrescente()
        {
            if (_tipoOrdinamentoDecrescente == true)
                pbTipoOrdinamento.Image = Properties.Resources.OrdinamentoDecrescenteIcon; //imposta icona crescente
            else
                pbTipoOrdinamento.Image = Properties.Resources.OrdinamentoCrescenteIcon; //imposta icona decrescente

            _tipoOrdinamentoDecrescente = !_tipoOrdinamentoDecrescente; //inverte l'ordinamento
        }

        /// <summary>
        /// procedura che in base all'ordinamneto scelto richiama il merge sort iterativo, di defualt è ordinato per nickname
        /// </summary>
        /// <param name="statisticheGiocatori">indica l'array delle statistiche</param>
        private void ApplicaOrdinamentoCorrente(ref Program.sSTATISTICHE_GIOCATORE[] statisticheGiocatori)
        {
            switch (cbOrdinaPer.SelectedIndex) //verifica selezione combobox
            {
                case 1:
                    MergeSortIterativo(ref statisticheGiocatori, statisticheGiocatori.Length, false, eORDINA_PER.Partite); //ordina per partite
                    break;
                case 2:
                    MergeSortIterativo(ref statisticheGiocatori, statisticheGiocatori.Length, false, eORDINA_PER.Vittorie); //ordina per vittorie
                    break;
                case 3:
                    MergeSortIterativo(ref statisticheGiocatori, statisticheGiocatori.Length, false, eORDINA_PER.WinRate); //ordina per tasso vittorie
                    break;
                default:
                    MergeSortIterativo(ref statisticheGiocatori, statisticheGiocatori.Length, true); //ordina per nickname
                    break;
            }
        }

        /// <summary>
        /// procedura che reimposta la modalità per scrivere nella barra di reicerca
        /// </summary>
        private void ReimpostaRicerca()
        {
            tbCerca.ForeColor = System.Drawing.Color.LightGray; //imposta colore placeholder
            tbCerca.Text = "Giocatore..."; //imposta testo placeholder
            _modalitàRicerca = false; //disattiva modalità ricerca
            _statisticheGiocatoriCercato = null; //cancella risultati ricerca
        }

        /// <summary>
        /// funzione che controlla che la barra di ricerca non sia vuoto o che non abbia la scritta "Giocatore..." di default
        /// </summary>
        /// <returns></returns>
        private bool CampoRicercaVuoto()
        {
            bool campoVuoto = string.IsNullOrWhiteSpace(tbCerca.Text); // verifica se il campo è vuoto o contiene solo spazi
            bool campoConTestoPredefinito = (tbCerca.Text == "Giocatore..."); // verifica se è il testo predefinito

            if (campoVuoto)
                return true; // il campo è vuoto
            else if (campoConTestoPredefinito)
                return true; //il campo contiene il testo predefinito "Giocatore..."
            else
                return false; // il campo è pieno e diverso da "Giocatore..."
        }

        /// <summary>
        /// procedura che filtri i giocatori per la ricerca effettuata dall'utente
        /// </summary>
        /// <param name="testoRicerca"></param>
        private void FiltraGiocatori(string testoRicerca)
        {
            string ricerca = testoRicerca.Trim().ToLower(); //imposta il minuscolo il testo ricerca
            _statisticheGiocatoriCercato = new Program.sSTATISTICHE_GIOCATORE[0]; //inizializza array vuoto

            for (int i = 0; i < Program._statisticheGiocatori.Length; i++) //scorre tutti i giocatori
            {
                if (Program._statisticheGiocatori[i].nicknameGiocatore.ToLower().Contains(ricerca)) //verifica corrispondenza
                {
                    Array.Resize(ref _statisticheGiocatoriCercato, _statisticheGiocatoriCercato.Length + 1); //aumenta dimensione array
                    _statisticheGiocatoriCercato[_statisticheGiocatoriCercato.Length - 1] = Program._statisticheGiocatori[i]; //aggiunge giocatore trovato
                }
            }

            if (_statisticheGiocatoriCercato.Length > 0) //verifica risultati trovati
            {
                _modalitàRicerca = true; //attiva modalità ricerca
                PopolaListView(lvClassifica, ref _statisticheGiocatoriCercato); //mostra risultati
            }
            else
                lvClassifica.Items.Clear(); //svuota lista se nessun risultato
        }

        /// <summary>
        /// procedura che serve per l'ordinamento dell'array
        /// </summary>
        /// <param name="statisticheGiocatori">array contente le statistiche del giocatore</param>
        /// <param name="_iLunghezzaArray">lunghezza totale dell'array</param>
        /// <param name="stringhe">bool che serve per capire si si sta ordinando stringhe</param>
        /// <param name="tipologiaOrdinamento">enum per capire quale tipologia di ordinamento di numeri (partite, partite vinte o winrate) si deve effettuare in base alla selezione dell'utente, è opzionale e di default è per partita</param>
        public void MergeSortIterativo(ref Program.sSTATISTICHE_GIOCATORE[] statisticheGiocatori, int _iLunghezzaArray, bool stringhe, eORDINA_PER tipologiaOrdinamento = eORDINA_PER.Partite)
        {
            if (_iLunghezzaArray <= 1) return; //array già ordinato se ha 1 o 0 elementi

            int _iLunghezzaArrayDivisi; //dimensione sottovettori da fondere

            int _iIndiceSinistro; //indice iniziale sottovettore sinistro

            for (_iLunghezzaArrayDivisi = 1; _iLunghezzaArrayDivisi < _iLunghezzaArray; _iLunghezzaArrayDivisi = 2 * _iLunghezzaArrayDivisi) //aumenta dimensione sottovettori
            {
                for (_iIndiceSinistro = 0; _iIndiceSinistro < _iLunghezzaArray - _iLunghezzaArrayDivisi; _iIndiceSinistro += 2 * _iLunghezzaArrayDivisi) //scorre sottovettori
                {
                    int _iCentro = _iIndiceSinistro + _iLunghezzaArrayDivisi - 1; //calcola indice centrale

                    int _iFineIndiceDestro = Math.Min(_iIndiceSinistro + 2 * _iLunghezzaArrayDivisi - 1, _iLunghezzaArray - 1); //calcola indice finale

                    if (stringhe)
                        MergeInternoAlVettoreStringhe(ref statisticheGiocatori, _iIndiceSinistro, _iCentro, _iFineIndiceDestro); //fonde sottovettori stringhe
                    else
                        MergeInternoAlVettoreNumeri(ref statisticheGiocatori, _iIndiceSinistro, _iCentro, _iFineIndiceDestro, tipologiaOrdinamento); //fonde sottovettori numerici
                }
            }
        }

        /// <summary>
        /// Procedura contenente le fasi per il macro-ordinamento del vettore dato (serie di cicli for scomponenti il vettore in sottovettori) (ORDINAMENTO PER UNIONE ITERATIVO)
        /// </summary>
        /// <param name="vetA">indica il vettore di interi</param>
        /// <param name="Left">Indice d'inizio del sottovettore sinistro</param>
        /// <param name="center">Indice finale del sottovettore sinistro </param>
        /// <param name="Right">Indice finale del sottovettore destro</param>
        /// <param name="tipologiaOrdinamento">indica la tipologia di ordinamento</param>
        private void MergeInternoAlVettoreNumeri(ref Program.sSTATISTICHE_GIOCATORE[] vetA, int Left, int center, int Right, eORDINA_PER tipologiaOrdinamento)
        {
            int i, j, k; //contatori
            Program.sSTATISTICHE_GIOCATORE[] vetB = new Program.sSTATISTICHE_GIOCATORE[Right - Left + 1]; //vettore temporaneo
            i = Left; //inizializza contatore parte sinistra
            j = center + 1; //inizializza contatore parte destra
            k = 0; //inizializza contatore generale

            while (i <= center && j <= Right) //finché entrambi i sottovettori hanno elementi
            {
                bool ordinaDecrescente = _tipoOrdinamentoDecrescente; //ottiene tipo ordinamento
                bool confronto = false; //risultato confronto

                switch (tipologiaOrdinamento) //sceglie tipo confronto
                {
                    case eORDINA_PER.Partite:
                        if (ordinaDecrescente)
                            confronto = vetA[i].partiteGiocate >= vetA[j].partiteGiocate; //confronta partite decrescente
                        else
                            confronto = vetA[i].partiteGiocate <= vetA[j].partiteGiocate; //confronta partite crescente
                        break;
                    case eORDINA_PER.Vittorie:
                        if (ordinaDecrescente)
                            confronto = vetA[i].vittorie >= vetA[j].vittorie; //confronta vittorie decrescente
                        else
                            confronto = vetA[i].vittorie <= vetA[j].vittorie; //confronta vittorie crescente
                        break;
                    case eORDINA_PER.WinRate:
                        if (ordinaDecrescente)
                            confronto = vetA[i].tassoVittorie >= vetA[j].tassoVittorie; //confronta tasso decrescente
                        else
                            confronto = vetA[i].tassoVittorie <= vetA[j].tassoVittorie; //confronta tasso crescente
                        break;
                    default:
                        if (ordinaDecrescente)
                            confronto = vetA[i].partiteGiocate >= vetA[j].partiteGiocate; //default partite decrescente
                        else
                            confronto = vetA[i].partiteGiocate <= vetA[j].partiteGiocate; //default partite crescente
                        break;
                }

                if (confronto)
                {
                    vetB[k] = vetA[i]; //inserisce elemento sinistro
                    i = i + 1; //avanza indice sinistro
                }
                else
                {
                    vetB[k] = vetA[j]; //inserisce elemento destro
                    j = j + 1; //avanza indice destro
                }
                k = k + 1; //avanza indice risultato
            }

            while (i <= center) //inserisce elementi rimanenti sinistra
            {
                vetB[k] = vetA[i]; //copia elemento
                i = i + 1; //avanza indice
                k = k + 1; //avanza indice risultato
            }

            while (j <= Right) //inserisce elementi rimanenti destra
            {
                vetB[k] = vetA[j]; //copia elemento
                j = j + 1; //avanza indice
                k = k + 1; //avanza indice risultato
            }

            for (k = 0; k < vetB.Length; k++) //copia risultato in vettore originale
                vetA[Left + k] = vetB[k]; //sovrascrive elemento
        }

        /// <summary>
        /// Procedura contenente le fasi per il macro-ordinamento del vettore dato (serie di cicli for scomponenti il vettore in sottovettori) (ORDINAMENTO PER UNIONE ITERATIVO)
        /// </summary>
        /// <param name="vetA">indica il vettore di stringhe</param>
        /// <param name="Left">Indice d'inizio del sottovettore sinistro</param>
        /// <param name="center">Indice finale del sottovettore sinistro </param>
        /// <param name="Right">Indice finale del sottovettore destro</param>
        private void MergeInternoAlVettoreStringhe(ref Program.sSTATISTICHE_GIOCATORE[] vetA, int Left, int center, int Right)
        {
            int i, j, k; //contatori per i vari sottovettori, k per il vettore finale ordinato
            Program.sSTATISTICHE_GIOCATORE[] vetB = new Program.sSTATISTICHE_GIOCATORE[Right - Left + 1]; //vettore temporaneo
            i = Left; //inizializza indice sinistro
            j = center + 1; //inizializza indice destro
            k = 0; //inizializza indice risultato

            while (i <= center && j <= Right) //finché entrambi i sottovettori hanno elementi
            {
                int confronto = string.Compare(vetA[i].nicknameGiocatore, vetA[j].nicknameGiocatore); //confronta stringhe
                bool ordina;
                if (_tipoOrdinamentoDecrescente)
                    ordina = confronto >= 0;
                else
                    ordina = confronto <= 0;

                if (ordina)
                {
                    vetB[k] = vetA[i]; //inserisce elemento sinistro
                    i++; //avanza indice sinistro
                }
                else
                {
                    vetB[k] = vetA[j]; //inserisce elemento destro
                    j++; //avanza indice destro
                }
                k++; //avanza indice risultato
            }

            while (i <= center) //inserisce elementi rimanenti sinistra
            {
                vetB[k] = vetA[i]; //copia elemento
                i++; //avanza indice
                k++; //avanza indice risultato
            }

            while (j <= Right) //inserisce elementi rimanenti destra
            {
                vetB[k] = vetA[j]; //copia elemento
                j++; //avanza indice
                k++; //avanza indice risultato
            }

            for (k = 0; k < vetB.Length; k++)
                vetA[Left + k] = vetB[k]; //sovrascrive elemento originale
        }
        #endregion
        //eventi della form
        #region Eventi
        private void FrmClassifica_Load(object sender, EventArgs e)
        {
            string fontPath = Path.Combine(Application.StartupPath, "Resources", "SpecialGothicExpandedOne-Regular.ttf"); //percorso font
            fonts.AddFontFile(fontPath); //carica font personalizzato
            lblTitolo.Font = new Font(fonts.Families[0], 24, FontStyle.Regular); //applica font al titolo
            lvClassifica.Font = new Font(fonts.Families[0], 16, FontStyle.Regular); //applica font alla list view
            CaricaClassifica(); //carica dati classifica da file
            CaricaComboBoxOrdinamento(); //popola combo box ordinamento
            cbOrdinaPer.SelectedIndex = 0; //seleziona primo elemento
            MergeSortIterativo(ref Program._statisticheGiocatori, Program._statisticheGiocatori.Length, true); //ordina dati
            PopolaListView(lvClassifica, ref Program._statisticheGiocatori); //popola lista con dati ordinati
        }
        private void lvClassifica_Resize(object sender, EventArgs e)
        {
            chGiocatore.Width = RidimensionaLarghezzaColonna(chGiocatore.Width, lvClassifica.Width); //ridimensiona colonna giocatore
            chPartiteGiocate.Width = RidimensionaLarghezzaColonna(chPartiteGiocate.Width, lvClassifica.Width); //ridimensiona colonna partite
            chVittorie.Width = RidimensionaLarghezzaColonna(chVittorie.Width, lvClassifica.Width); //ridimensiona colonna vittorie
            chVittoriePercentuale.Width = RidimensionaLarghezzaColonna(chVittoriePercentuale.Width, lvClassifica.Width); //ridimensiona colonna percentuale
        }     
        private void pbTipoOrdinamento_Click(object sender, EventArgs e)
        {
            OrdinamentoDecresenteCrescente(); //cambia tipo ordinamento

            if (_modalitàRicerca && _statisticheGiocatoriCercato != null) //verifica modalità ricerca
            {
                ApplicaOrdinamentoCorrente(ref _statisticheGiocatoriCercato); //riordina risultati ricerca
                PopolaListView(lvClassifica, ref _statisticheGiocatoriCercato); //aggiorna visualizzazione
            }
            else
            {
                ApplicaOrdinamentoCorrente(ref Program._statisticheGiocatori); //riordina tutti i dati
                PopolaListView(lvClassifica, ref Program._statisticheGiocatori); //aggiorna visualizzazione
            }
        }      
        private void pbEliminaRicerca_Click(object sender, EventArgs e)
        {
            ReimpostaRicerca(); //resetta campo ricerca
            PopolaListView(lvClassifica, ref Program._statisticheGiocatori); //mostra tutti i giocatori
        }
        private void tbCerca_TextChanged(object sender, EventArgs e)
        {
            if (!CampoRicercaVuoto()) //verifica campo non vuoto
                FiltraGiocatori(tbCerca.Text); //filtra giocatori
            else
            {
                _modalitàRicerca = false; //disattiva modalità ricerca
                _statisticheGiocatoriCercato = null; //cancella risultati ricerca
                PopolaListView(lvClassifica, ref Program._statisticheGiocatori); //mostra tutti i giocatori
            }
        }
        private void pbCercaGiocatore_Click(object sender, EventArgs e)
        {
            if (!CampoRicercaVuoto()) //verifica campo non vuoto
                FiltraGiocatori(tbCerca.Text); //filtra giocatori
            else
                MessageBox.Show("Inserisci un giocatore da cercare.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); //mostra messaggio
        }
        private void tbCerca_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (tbCerca.ForeColor == System.Drawing.Color.LightGray) //verifica se testo è quello predefinito
            {
                tbCerca.ForeColor = System.Drawing.Color.Black; //cambia colore testo
                tbCerca.Text = string.Empty; //svuota campo
            }
        }
        private void cbOrdinaPer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_modalitàRicerca && _statisticheGiocatoriCercato != null) //verifica modalità ricerca
            {
                ApplicaOrdinamentoCorrente(ref _statisticheGiocatoriCercato); //riordina risultati ricerca
                PopolaListView(lvClassifica, ref _statisticheGiocatoriCercato); //aggiorna visualizzazione
            }
            else
            {
                ApplicaOrdinamentoCorrente(ref Program._statisticheGiocatori); //riordina tutti i dati
                PopolaListView(lvClassifica, ref Program._statisticheGiocatori); //aggiorna visualizzazione
            }
        }
        private void pbLogoFUN_Click(object sender, EventArgs e)
        {
            RiproduciSuonoBottone(); //riproduce effetto sonoro
            this.Close(); //chiude la form
        }
        private void FrmClassifica_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close(); //chiude la form con tasto ESC
        }
        #endregion
    }
}
