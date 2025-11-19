using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.UgovorSO
{
    
    public class SOUbaciUgovor : OpstaSO
    {
        public int Rez { get; private set; }
        protected override void Izvrsi(object obj)
        {
            Ugovor u = (Ugovor)obj;
            
            int id = repo.Sacuvaj(u);
            Rez = id;
            u.idUgovor = id;

            foreach(var stavka in u.StavkeUgovora)
            {
                stavka.Ugovor = u;
                repo.Sacuvaj(stavka);
            }
        }
    }
}