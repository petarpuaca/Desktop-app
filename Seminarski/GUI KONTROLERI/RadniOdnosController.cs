using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KorisnickiInterfejs.Komunikacija_sa_serverom;
using Zajednicki.Coms;
using Zajednicki.Domen;

namespace KorisnickiInterfejs.GUI_KONTROLERI
{
    public class RadniOdnosController
    {
        FrmUbaciRadniOdnos frmRadniOdnos;
        public RadniOdnosController(FrmUbaciRadniOdnos frmUbaciRadniOdnos)
        {
            frmRadniOdnos = frmUbaciRadniOdnos;
        }

        public void UbaciRadniOdnos(FrmUbaciRadniOdnos frmUbaciRadniOdnos)
        {
            string unos = frmRadniOdnos.txtPlata.Text.Replace(',', '.');
            RadniOdnos r = new RadniOdnos()
            {
                brojMeseci = (int)frmRadniOdnos.cmbMeseci.SelectedItem,
                vrsta=(string)frmRadniOdnos.cmbVrsta.SelectedItem,
                plata = decimal.Parse(unos, CultureInfo.InvariantCulture)
            };
            Zahtev z = new Zahtev()
            {
                Operacija = Operacija.UbaciRadniOdnos,
                Podaci = r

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
    }
}
