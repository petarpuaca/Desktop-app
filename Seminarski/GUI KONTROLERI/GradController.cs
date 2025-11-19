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
    public class GradController
    {
        public List<Grad> UcitajGradove()
        {
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.VratiGradove
            };
            //Komunikacija.Instance.Connect();
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                return JsonSerializer.Deserialize<List<Grad>>(((JsonElement)o.Podaci).GetRawText());
            }
            else
            {
                MessageBox.Show("Greska prilikom ucitavanja gradova");
                return null;
            }
        }
    }
}
