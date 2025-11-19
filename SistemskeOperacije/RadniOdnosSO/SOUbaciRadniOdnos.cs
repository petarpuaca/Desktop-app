using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.RadniOdnosSO
{
    public class SOUbaciRadniOdnos : OpstaSO
    {
        public int idRadniOdnos { get; private set; }
        protected override void Izvrsi(object obj)
        {
            var radniOdnos=(RadniOdnos)obj;
            idRadniOdnos=repo.Sacuvaj(radniOdnos);
        }
    }
}
