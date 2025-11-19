using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using KorisnickiInterfejs.Komunikacija_sa_serverom;
using Seminarski;
using Zajednicki;
using Zajednicki.Coms;
using Zajednicki.Domen;

namespace KorisnickiInterfejs.GUI_KONTROLERI
{
    public class ZaposleniLoginController
    {
        FrmLogin frmLogin;
        FrmMain frmMain;
        public ZaposleniLoginController(FrmLogin forma)
        {
            frmLogin = forma;
        }
    
    public void Login()
        {
            Zaposleni zaposleni = new Zaposleni()
            {
                email = frmLogin.txtEmail.Text,
                sifra = frmLogin.txtSifra.Text
            };

            
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.PrijaviZaposleni,
                Podaci = zaposleni
            };
            Komunikacija.Instance.Connect();
            Komunikacija.Instance.Send(z);
            Odgovor o =Komunikacija.Instance.Receive<Odgovor>();
            if (o.Flag)
            {
                Zaposleni ulogovani= JsonSerializer.Deserialize<Zaposleni>(
                        ((JsonElement)o.Podaci).GetRawText());
                Session.TrenutnoPrijavljeni = ulogovani;
                frmMain= new FrmMain();
                frmLogin.Invoke((new Action(() =>
                {
                    MessageBox.Show("Korisnicki email i sifra su ispravni" + "\n" + "Dobrodošli, " + ulogovani.email);
                    frmLogin.Hide();
                    frmMain.ShowDialog();
                    

                })));
                
            }else
            {
                MessageBox.Show("Korisnicki email i/ili sifra nisu ispravni");
            }

        }
    public bool Validacija(string a, string b)
        {
            if (a == null || b == null) return false;
            return true;
        }
    
    }
}
