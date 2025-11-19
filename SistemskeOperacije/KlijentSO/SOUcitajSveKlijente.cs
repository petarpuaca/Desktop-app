using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.KlijentSO
{
    public class SOUcitajSveKlijente : OpstaSO
    {
        public List<Klijent> Result { get; private set; }
        protected override void Izvrsi(object obj)
        {
            List<IEntity> klijenti = repo.VratiSve(new Klijent());
            Result=klijenti.Cast<Klijent>().ToList();
        }
    }
}
