using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.UgovorSO
{
    public class SOIzmeniUgovor : OpstaSO
    {
        public int Rez { get; private set; }
        protected override void Izvrsi(object obj)
        {
            Ugovor u = (Ugovor)obj;
            
            foreach (var stavkaBrisanje in u.StavkeUgovoraZaBrisanje)
            {
                if (stavkaBrisanje.Ugovor.idUgovor != 0)
                {
                    repo.Izbrisi(stavkaBrisanje);
                }
            }
            int id = repo.Izmeni(u);
            Rez = id;
            foreach (var stavka in u.StavkeUgovora)
            {

                if (stavka.Ugovor.idUgovor == 0)
                {
                stavka.Ugovor = u;
                repo.Sacuvaj(stavka);
        
                }
                if(stavka.Ugovor.idUgovor != 0)
                {
                    stavka.noviRb = stavka.rb;
                    stavka.rb = stavka.stariRb;
                    repo.Izmeni(stavka);
                }
                
            }
        }
    }
}
