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
    public class KlijentController
    {
        FrmKreirajKlijent frmKreirajKlijent;
        FrmKlijentIzmeni frmIzmeni;
       

        public List<Grad> PopuniGradove()
        {
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.VratiGradove
            };
            //Komunikacija.Instance.Connect();
            Komunikacija.Instance.Send(z);
            Odgovor o= Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                return JsonSerializer.Deserialize<List<Grad>>(((JsonElement)o.Podaci).GetRawText());
            }else
            {
                MessageBox.Show("Greska prilikom ucitavanja gradova");
                return null;
            }
        }

        public void SacuvajKlijenta(FrmKreirajKlijent frmKreiraj)
        {
            frmKreirajKlijent = frmKreiraj;
            Klijent k = new Klijent()
            {
                ime = frmKreirajKlijent.txtIme.Text,
                prezime = frmKreirajKlijent.txtPrezime.Text,
                email = frmKreirajKlijent.txtEmail.Text,
                telefon = frmKreirajKlijent.txtTelefon.Text,
                Grad=(Grad)frmKreirajKlijent.cmbGrad.SelectedItem
                
            };
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.UbaciKlijenta,
                Podaci = k

            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                MessageBox.Show(o.Poruka);
            }
            else
            {
                MessageBox.Show("Sistem ne moze da zapamti clana");
            }


        }

        public void ucitajKlijente(FrmKlijentIzmeni frmKlijentIzmeni)
        {
            frmIzmeni= frmKlijentIzmeni;
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.UcitajKlijente
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if(o.Flag)
            {
                BindingList<Klijent>klijenti = new BindingList<Klijent>();
                klijenti=JsonSerializer.Deserialize<BindingList<Klijent>>(((JsonElement)o.Podaci).GetRawText());
                frmIzmeni.dgvKlijenti.DataSource =klijenti;
                //frmIzmeni.dgvKlijenti.Dock = DockStyle.Fill;
            }

        }

        public void IzmeniKlijenta(Klijent update)
        {
            Zahtev z = new Zahtev()
            {

                Podaci = update,
                Operacija = Operacija.IzmeniKlijenta
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                MessageBox.Show(o.Poruka);
            }else
            {
                MessageBox.Show("Doslo je do greske prilikom promene!");
            }
        }

        public void IzbrisiKlijenta(Klijent k)
        {
            Zahtev z = new Zahtev()
            {
                Podaci = k,
                Operacija = Operacija.IzbrisiKlijenta
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                MessageBox.Show(o.Poruka);
                return;
            }
            MessageBox.Show(o.Poruka);
        }

        public void filterKlijenti(string uslov)
        {
            Klijent klijent = new Klijent()
            {
                email = uslov,
                Grad= new Grad()
            };
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.PretraziKlijenta,
                Podaci = klijent
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            List<Klijent>lista= JsonSerializer.Deserialize<List<Klijent>>(((JsonElement)o.Podaci).GetRawText());
            if (o.Flag)
            {
                MessageBox.Show(o.Poruka);
                frmIzmeni.dgvKlijenti.DataSource = lista;
            }
            else
            {
                MessageBox.Show(o.Poruka);
            }

        }

        public List<Klijent> ucitajKlijente2()
        {
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.UcitajKlijente
            };
            Komunikacija.Instance.Send(z);
            Odgovor o = Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                List<Klijent> klijenti = new List<Klijent>();
                klijenti = JsonSerializer.Deserialize<List<Klijent>>(((JsonElement)o.Podaci).GetRawText());
                return klijenti;
            }
            return null;
        }
    }
}
