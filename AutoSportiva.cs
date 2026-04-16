using System;

namespace Lecis_AUTONOLEGGIOLUSSO
{
    public class AutoSportiva : Veicolo
    {
        public int Cavalli { get; set; }

        public AutoSportiva(string marca, string modello, decimal prezzo, string path, int cavalli)
            : base(marca, modello, prezzo, path)
        {
            Cavalli = cavalli; 
        }

        // Sovrascriviamo il metodo aggiungendo la tassa lusso di 50€
        public override decimal CalcolaPrezzo(int giorni)
        {
            // Il simbolo 'm' serve a specificare che 50 è un decimal
            return (PrezzoGiornaliero + 50m) * giorni;
        }
    }
}