using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Lecis_AUTONOLEGGIOLUSSO
{
    // Classe di supporto per memorizzare le prenotazioni in memoria
    public class DatiPrenotazione
    {
        public string Modello { get; set; }
        public DateTime Inizio { get; set; }
        public DateTime Fine { get; set; }
        public string Riepilogo { get; set; }

        public DatiPrenotazione(string modello, DateTime inizio, DateTime fine, decimal totale)
        {
            Modello = modello;
            Inizio = inizio;
            Fine = fine;
            Riepilogo = $"{modello} | Dal {inizio.ToShortDateString()} al {fine.ToShortDateString()} | Totale: {totale:C}";
        }
    }

    public partial class MainWindow : Window //parzial perché è associata a un file XAML che definisce l'interfaccia grafica
    {
        public List<Veicolo> Catalogo { get; set; }
        public List<DatiPrenotazione> Registro { get; set; } = new List<DatiPrenotazione>();

        public MainWindow()
        {
            InitializeComponent();
            Catalogo = new List<Veicolo>();

            // --- BLOCCO DATE PASSATE ---
            // Impedisce di selezionare date precedenti a oggi nel calendario
            dtInizio.DisplayDateStart = DateTime.Today;
            dtFine.DisplayDateStart = DateTime.Today;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory; //restituisce il percorso della cartella in cui è in esecuzione l'applicazione, utile per costruire percorsi relativi alle immagini
            

            Catalogo.Add(new AutoSportiva("Ferrari", "SF90 Stradale", 1200m, Path.Combine(baseDir, "Images", "ferrari.png"), 1000));
            Catalogo.Add(new AutoSportiva("Lamborghini", "Aventador SVJ", 1500m, Path.Combine(baseDir, "Images", "lamborghini.png"), 770));
            Catalogo.Add(new AutoSportiva("Porsche", "911 GT3 RS", 950m, Path.Combine(baseDir, "Images", "porsche.png"), 525));
            Catalogo.Add(new AutoSportiva("Bugatti", "Chiron Pur Sport", 5000m, Path.Combine(baseDir, "Images", "bugatti.png"), 1500));
            Catalogo.Add(new AutoSportiva("McLaren", "720S", 1100m, Path.Combine(baseDir, "Images", "mclaren.png"), 720));

            this.DataContext = this; // fa si che le proprietà del MainWindow (come Catalogo) siano accessibili per il data binding nell'interfaccia XAML

        }

        private void btnAvvia_Click(object sender, RoutedEventArgs e)
        {
            stackIniziale.Visibility = Visibility.Collapsed;
            gridCatalogo.Visibility = Visibility.Visible;
        }

        private void lbAuto_SelectionChanged(object sender, SelectionChangedEventArgs e) //attiva il pannelo di prenotaione  SOLO se l'auto è selezionata.
        {
            if (lbAuto.SelectedItem != null)
            {
                panelPrenotazione.Visibility = Visibility.Visible;
            }
        }
        //TASTO CONFERMA
        private void btnConferma_Click(object sender, RoutedEventArgs e)
        {
            var autoScelta = lbAuto.SelectedItem as AutoSportiva; //permette di accedere alle proprietà specifiche di AutoSportiva (calcolaprezzo)


            if (autoScelta != null && dtInizio.SelectedDate != null && dtFine.SelectedDate != null)
            {
                DateTime inizio = dtInizio.SelectedDate.Value; //fa riferimento alla data  di inizio selezionata, Value perche vuole un valore concreto di DateTime.
                DateTime fine = dtFine.SelectedDate.Value;

                // Controllo di sicurezza ulteriore: data inizio non può essere nel passato
                if (inizio < DateTime.Today)
                {
                    MessageBox.Show("Non puoi viaggiare nel tempo! Seleziona una data valida.", "Errore Data");
                    return;
                }

                // --- CONTROLLO DISPONIBILITÀ (Sovrapposizione) ---
                bool occupata = false;
                foreach (var p in Registro) // p è prenotazione Gia esistente.
                {
                    if (p.Modello == autoScelta.Modello) //se è la stessa auto
                    {
                        if (inizio <= p.Fine && fine >= p.Inizio) //se le date si sovrappongono ( si sovrappongono quando due veicoli hanno date che si intesecano) 

                        { 
                            occupata = true;
                            break;
                        }
                    }
                }

                if (occupata)
                {
                    MessageBox.Show($"La {autoScelta.Modello} è già occupata in queste date!", "Veicolo Non Disponibile", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int giorni = (fine - inizio).Days; //somma dei giorni 

                if (giorni > 0)
                {
                    decimal totale = autoScelta.CalcolaPrezzo(giorni); //chiama il metodo di AutoSportiva per calcolare il prezzo totale in base ai giorni di noleggio

                    var nuovaPrenotazione = new DatiPrenotazione(autoScelta.Modello, inizio, fine, totale); //crea un nuovo oggetto DatiPrenotazione con le informazioni della prenotazione appena effettuata
                    Registro.Add(nuovaPrenotazione);
                    lbArchivio.Items.Add(nuovaPrenotazione.Riepilogo);

                    MessageBox.Show($"PRENOTAZIONE CONFERMATA!\n\n" +
                                    $"Veicolo: {autoScelta.Marca} {autoScelta.Modello}\n" +
                                    $"Prezzo Totale: {totale:C}", "Luxury Rental", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("La data di fine deve essere successiva a quella di inizio!");
                }
            }
            else
            {
                MessageBox.Show("Seleziona un'auto e le date!");
            }
        }

        private void btnApriArchivio_Click(object sender, RoutedEventArgs e)
        {
            gridArchivio.Visibility = Visibility.Visible;
        }

        private void btnChiudiArchivio_Click(object sender, RoutedEventArgs e)
        {
            gridArchivio.Visibility = Visibility.Collapsed;
        }
    }
}