using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using KorisnickiInterfejs.Komunikacija_sa_serverom;
using Zajednicki.Coms;
using Zajednicki.Domen;

namespace KorisnickiInterfejs.GUI_KONTROLERI
{
    public class VoziloKontroler
    {
        public List<Vozilo> UcitajVozila()
        {
            List < Vozilo > vozila = new List<Vozilo>();
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.UcitajVozila
            };
            Komunikacija.Instance.Send(z);
            Odgovor o=Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                vozila=JsonSerializer.Deserialize<List<Vozilo>>(((JsonElement)o.Podaci).GetRawText());
            }
            return vozila;
        }
    }
}
