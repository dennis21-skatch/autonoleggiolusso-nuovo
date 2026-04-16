using System;

namespace Lecis_AUTONOLEGGIOLUSSO
{
    public abstract class Veicolo // abstract cosi non pu essere istanziata direttamente, ma solo tramite classi figlie come AutoSportiva
    {
        public string Marca { get; set; }
        public string Modello { get; set; } 
        public decimal PrezzoGiornaliero { get; set; }
        public string ImmaginePath { get; set; }

        public Veicolo(string marca, string modello, decimal prezzo, string path) 
        {
            Marca = marca;
            Modello = modello;
            PrezzoGiornaliero = prezzo;
            ImmaginePath = path;
        }

        // Metodo virtuale: può essere sovrascritto dalle classi figlie
        public virtual decimal CalcolaPrezzo(int giorni)
        {
            return PrezzoGiornaliero * giorni;
        }
    }
}