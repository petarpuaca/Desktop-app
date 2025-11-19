using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.UgovorSO
{
    public class SOPretraziUgovor : OpstaSO
    {
        public List<Ugovor> Result { get; private set; }
        protected override void Izvrsi(object obj)
        {
            Ugovor u= (Ugovor)obj;
            Result = repo.Pretraga(u,u.Klijent.ime).Cast<Ugovor>().ToList();
        }
    }
}
