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
    public class UgovorController
    {
        public void UbaciUgovor(Ugovor u)
        {
            
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.UbaciUgovor,
                Podaci = u

            };
            Komunikacija.Instance.Send(z);
            Odgovor o= Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                MessageBox.Show(o.Poruka);
            }
            else
            {
                MessageBox.Show(o.Poruka);
            }

        }

        public BindingList<Ugovor> UcitajUgovore()
        {
            BindingList<Ugovor>ugovori = new BindingList<Ugovor>();
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.UcitajUgovore
            };

            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if (o.Podaci!=null)
            {
                ugovori=JsonSerializer.Deserialize<BindingList<Ugovor>>(((JsonElement)o.Podaci).GetRawText());
            }
            return ugovori;
        }

        public void ObrisiUgovor(Ugovor? u)
        {
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.ObrisiUgovor,
            Podaci = u
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                MessageBox.Show("Uspesno obrisan ugovor!");
            }
            else
            {
                MessageBox.Show("Sistem nije uspeo da obrise ugovor");
            }

        }

        public void IzmeniUgovor(Ugovor u)
        {
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.IzmeniUgovor,
                Podaci = u
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                MessageBox.Show(o.Poruka);
            }
            else
            {
                MessageBox.Show(o.Poruka);
            }
        }

        public BindingList<Ugovor> PretraziUgovor(string v)
        {
            BindingList<Ugovor> filterUgovori= new BindingList<Ugovor>();
            Ugovor u = new Ugovor()
            {
                Klijent = new Klijent()
                {
                    ime = v
                }
            };
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.PretraziUgovor,
                Podaci = u
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                MessageBox.Show(o.Poruka);
                filterUgovori = JsonSerializer.Deserialize<BindingList<Ugovor>>(((JsonElement)o.Podaci).GetRawText());
            }else
            {
                MessageBox.Show(o.Poruka);
                filterUgovori = UcitajUgovore();
            }
            BindingList<Ugovor>ugovori= new BindingList<Ugovor>(filterUgovori);
            return ugovori;
        }
    }
}
