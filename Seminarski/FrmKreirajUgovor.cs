using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using KorisnickiInterfejs.GUI_KONTROLERI;
using Zajednicki.Domen;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KorisnickiInterfejs
{

    public partial class FrmKreirajUgovor : Form
    {
        UgovorController controller;
        BindingList<StavkaUgovora> stavke;
        VoziloKontroler controllerVozila;
        KlijentController controllerKlijent;
        public FrmKreirajUgovor()
        {
            List<Zaposleni> trenuti = new List<Zaposleni>();
            trenuti.Add(Session.TrenutnoPrijavljeni);
            InitializeComponent();
            controllerVozila = new VoziloKontroler();
            controllerKlijent = new KlijentController();
            cmbVozilo.DataSource = controllerVozila.UcitajVozila();

            txtDatum.Text = DateTime.Now.ToString("dd-MM-yyyy");
            txtDatum.Enabled = false;
            cmbZaposleni.DataSource = trenuti;
            cmbZaposleni.Enabled = false;
            txtUkupanBrojDana.Enabled = false;
            txtUkupanIznos.Enabled = false;
            cmbKlijent.DataSource = controllerKlijent.ucitajKlijente2();
            cmbKlijent.SelectedIndex = -1;
            cmbVozilo.SelectedIndex = -1;
            txtCenaPoDanu.Enabled = false;
            txtIznosZaVozilo.Enabled = false;
            stavke = new BindingList<StavkaUgovora>();
            dgvStavke.DataSource = stavke;
            controller = new UgovorController();

        }

        private void btnNazad_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbVozilo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCenaPoDanu.Text = "";
            if (cmbVozilo.SelectedIndex != -1)
            {
                txtCenaPoDanu.Text = ((Vozilo)cmbVozilo.SelectedItem).cenaPoDanu.ToString();
                if (!string.IsNullOrEmpty(txtBrojDana.Text))
                {

                    txtIznosZaVozilo.Text = (int.Parse(txtBrojDana.Text) * decimal.Parse(txtCenaPoDanu.Text)).ToString();
                }
            }
        }

        private void txtBrojDana_TextChanged(object sender, EventArgs e)
        {

            if (!int.TryParse(txtBrojDana.Text, out int vozilo))
            {
               
                return;
            }
            if (string.IsNullOrEmpty(txtBrojDana.Text))
            {
                txtIznosZaVozilo.Text = "";

            }
            else
            {
                txtIznosZaVozilo.Text = (int.Parse(txtBrojDana.Text) * decimal.Parse(txtCenaPoDanu.Text)).ToString();
            }
        }

        private void btnUbaciVozilo_Click(object sender, EventArgs e)
        {
            if (cmbVozilo.SelectedIndex < 0)
            {
                MessageBox.Show("Molim vas da odaberete vozilo");
                cmbVozilo.BackColor = Color.Salmon;
                return;
            }
            if (string.IsNullOrEmpty(txtBrojDana.Text))
            {
                MessageBox.Show("Molim vas unesite broj dana");
                txtBrojDana.BackColor=Color.Salmon;
                return;
            }
            if (!int.TryParse(txtBrojDana.Text, out int vozilo))
            {
                MessageBox.Show("Molimo da unesete broj");
                //txtBrojDana.Text = "";
                return;
            }


            Vozilo v = (Vozilo)cmbVozilo.SelectedItem;
            StavkaUgovora stavka = new StavkaUgovora()
            {
                Vozilo = v,
                rb = stavke.Count() + 1,
                iznos = decimal.Parse(txtIznosZaVozilo.Text),
                brojDana = int.Parse(txtBrojDana.Text)
            };
            stavke.Add(stavka);
            osveziUgovor();
        }

        private void btnIzbaci_Click(object sender, EventArgs e)
        {
            if (dgvStavke.SelectedRows.Count > 0)
            {

                StavkaUgovora s = dgvStavke.SelectedRows[0].DataBoundItem as StavkaUgovora;
                stavke.Remove(s);

                for (int i = 0; i < stavke.Count(); i++)
                {
                    stavke[i].rb = i + 1;

                }
                osveziUgovor();
            }
            else
            {
                MessageBox.Show("Molim vas odaberite stavku za brisanje!");
                return;
            }
           
        }

        public void osveziUgovor()
        {
            //iznos mi je decimal 
            //broj dana int
            decimal iznosZaUgovor = 0;
            int daniZaUgovor = 0;
            for (int i = 0; i < stavke.Count(); i++)
            {
                iznosZaUgovor += stavke[i].iznos;
                daniZaUgovor += stavke[i].brojDana;
            }
            txtUkupanBrojDana.Text = daniZaUgovor.ToString();
            txtUkupanIznos.Text = iznosZaUgovor.ToString();
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {

            

            if (stavke.Count() == 0)
            {
                MessageBox.Show("Molim vas da dodate stavke ugovora!");
                return;
            }
            if (cmbKlijent.SelectedIndex < 0)
            {
                MessageBox.Show("Molim vas odaberite klijenta");
                cmbKlijent.BackColor = Color.Salmon;
                return;
            }


            Ugovor u = new Ugovor()
            {
                datumIzdavanja = DateTime.Parse(txtDatum.Text),
                ukupanBrojDana = int.Parse(txtUkupanBrojDana.Text),
                ukupanIznos = decimal.Parse(txtUkupanIznos.Text),
                Zaposleni = (Zaposleni)cmbZaposleni.SelectedItem,
                Klijent = (Klijent)cmbKlijent.SelectedItem,
                StavkeUgovora = stavke
            };

            controller.UbaciUgovor(u);
        }
    }
}
