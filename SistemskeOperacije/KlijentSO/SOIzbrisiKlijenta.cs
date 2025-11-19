using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.KlijentSO
{
    public class SOIzbrisiKlijenta : OpstaSO
    {
        public int idKlijenta { get; private set; }
        protected override void Izvrsi(object obj)
        {
            List<Ugovor> ugovori= repo.VratiSve(new Ugovor()).Cast<Ugovor>().ToList();
            for(int i = 0; i < ugovori.Count; i++)
            {
                if (ugovori[i].Klijent.idKlijent == ((Klijent)obj).idKlijent)
                {
                    idKlijenta = 0;
                    return;
                }
            }

            var klijent = (Zajednicki.Domen.Klijent)obj;
            idKlijenta=repo.Izbrisi(klijent);
        }
    }
}
