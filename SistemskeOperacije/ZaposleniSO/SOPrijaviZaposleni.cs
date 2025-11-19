using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;


namespace SistemskeOperacije.Zaposleni
{
    public class SOPrijaviZaposleni : OpstaSO
    {
        public Zajednicki.Domen.Zaposleni Result { get; private set; }
        protected override void Izvrsi(object obj)
        {
            Zajednicki.Domen.Zaposleni loginZaposleni = (Zajednicki.Domen.Zaposleni)obj;
            List<IEntity> svi = repo.VratiSveZaNekog(loginZaposleni);
            if (svi.Count == 1)
            {
            Result = (Zajednicki.Domen.Zaposleni)svi[0];
            return;
            }
            Result = null;
        }
    }
}
