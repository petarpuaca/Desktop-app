using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.UgovorSO
{
    public class SOObrisiUgovor : OpstaSO
    {
        public int Rez { get; private set; }
        protected override void Izvrsi(object obj)
        {
           Rez= repo.Izbrisi((Ugovor)obj);
        }
    }
}
