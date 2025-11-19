using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace SistemskeOperacije.GradSO
{
    public class SOUcitajGradove : OpstaSO
    {
        public List<Zajednicki.Domen.Grad> Result { get; private set; }
        protected override void Izvrsi(object obj)
        {
            List<IEntity> gradovi = repo.VratiSve(new Grad());
            Result = gradovi.Cast<Zajednicki.Domen.Grad>().ToList();
        }
    }
}
