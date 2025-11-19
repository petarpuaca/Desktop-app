using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.KlijentSO
{
    public class SOIzmeniKlijenta : OpstaSO
    {
        public int Rez { get; private set; }
        protected override void Izvrsi(object obj)
        {
            var klijent = (Klijent)obj;

            //da proverimo da li postoji jos neki clan sa datim email-om
            var sviKlijenti = repo.VratiSve(new Klijent()).Cast<Klijent>().ToList();
            if (sviKlijenti.Any(c => c.idKlijent != klijent.idKlijent &&
                         c.email.Equals(klijent.email, StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }
            Rez=repo.Izmeni(klijent);
        }
    }
}
