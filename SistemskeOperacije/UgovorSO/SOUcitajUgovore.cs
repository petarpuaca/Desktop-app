using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.UgovorSO
{
    public class SOUcitajUgovore : OpstaSO
    {
        public List<Ugovor> Rez { get; set; }
        protected override void Izvrsi(object obj)
        {
            List<Ugovor> ugovori = repo.VratiSve(new Ugovor()).Cast<Ugovor>().ToList();
            for (int i = 0; i < ugovori.Count; i++)
            {
                StavkaUgovora s = new StavkaUgovora()
                {
                    Ugovor = ugovori[i]
                };
                List<StavkaUgovora> stavke = repo.VratiSveZaNekog(s).Cast<StavkaUgovora>().ToList();
                BindingList<StavkaUgovora> stavkeZaUgovor = new BindingList<StavkaUgovora>(stavke);
                ugovori[i].StavkeUgovora = stavkeZaUgovor;

            }
            Rez = ugovori;
        }
    }
}
