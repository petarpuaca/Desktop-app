using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.KlijentSO
{
    public class SOPretraziKlijenta : OpstaSO
    {
        public List<IEntity> filter { get; private set; }
        protected override void Izvrsi(object obj)
        {
            Klijent klijent = (Klijent)obj;
            filter = repo.Pretraga(klijent, klijent.email);
        }
    }
}
