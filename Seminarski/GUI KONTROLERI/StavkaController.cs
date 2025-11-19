using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using KorisnickiInterfejs.Komunikacija_sa_serverom;
using Zajednicki.Coms;
using Zajednicki.Domen;

namespace KorisnickiInterfejs.GUI_KONTROLERI
{
    public class StavkaController
    {
        public BindingList<StavkaUgovora> VratiStavkeOdUgovor(int id)
        {
            StavkaUgovora stavka = new StavkaUgovora()
            {
                Ugovor = new Ugovor()
                {
                    idUgovor = id
                }
            };
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.VratiStavke,
                Podaci = stavka,
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            BindingList<StavkaUgovora> ucitaneStavke = 
                JsonSerializer.Deserialize<BindingList<StavkaUgovora>>(((JsonElement)o.Podaci).GetRawText());
            return ucitaneStavke;
        }

        public void IzbrisiStavku(StavkaUgovora stavkaUgovora)
        {
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.IzbrisiStavku,
                Podaci = stavkaUgovora,
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
        }
    }
}
