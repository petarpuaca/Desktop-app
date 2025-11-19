using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.VoziloSO
{
    public class SOUcitajVozila : OpstaSO
    {
        public List<Vozilo> Rez { get; set; }
        protected override void Izvrsi(object obj)
        {
            List<IEntity> vozila = repo.VratiSve(new Vozilo());
            Rez=vozila.Cast<Vozilo>().ToList();
        }
    }
}
