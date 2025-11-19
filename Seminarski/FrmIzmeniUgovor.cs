using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KorisnickiInterfejs.GUI_KONTROLERI;
using Zajednicki.Coms;
using Zajednicki.Domen;

namespace KorisnickiInterfejs
{
    public partial class FrmIzmeniUgovor : Form
    {
        UgovorController controller;
        BindingList<StavkaUgovora> stavke;
        VoziloKontroler controllerVozila;
        KlijentController controllerKlijent;
        StavkaController controllerStavka;
        BindingList<StavkaUgovora> pomocna;
        int stariId;

        public FrmIzmeniUgovor(Ugovor u)
        {
            
            List<Zaposleni> trenuti = new List<Zaposleni>();
            List<Klijent> klijentUgovor = new List<Klijent>();
            trenuti.Add(Session.TrenutnoPrijavljeni);
            klijentUgovor.Add(u.Klijent);
            InitializeComponent();
            stariId = u.idUgovor;
            controllerVozila = new VoziloKontroler();
            controllerKlijent = new KlijentController();
            cmbVozilo.DataSource = controllerVozila.UcitajVozila();
            controllerStavka = new StavkaController();
            pomocna = new BindingList<StavkaUgovora>();

            txtDatum.Text = DateTime.Now.ToString("dd-MM-yyyy");
            txtDatum.Enabled = false;
            cmbZaposleni.DataSource = trenuti;
            cmbZaposleni.Enabled = false;
            txtUkupanBrojDana.Enabled = false;
            txtUkupanIznos.Enabled = false;
            cmbKlijent.DataSource = klijentUgovor;
            cmbKlijent.Enabled = false;
            txtUkupanIznos.Text = u.ukupanIznos.ToString();
            txtUkupanBrojDana.Text = u.ukupanBrojDana.ToString();

            cmbVozilo.SelectedIndex = -1;
            txtCenaPoDanu.Enabled = false;
            txtIznosZaVozilo.Enabled = false;
            stavke = new BindingList<StavkaUgovora>();
            stavke = u.StavkeUgovora;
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
                txtBrojDana.BackColor = Color.Salmon;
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
                pomocna.Add(s);

                for (int i = 0; i < stavke.Count(); i++)
                {
                    stavke[i].stariRb = stavke[i].rb;
                    stavke[i].rb = i + 1;
                    osveziUgovor();
                }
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

            Ugovor zaUpdate = new Ugovor()
            {
                idUgovor = stariId,
                datumIzdavanja = DateTime.Parse(txtDatum.Text),
                ukupanBrojDana = int.Parse(txtUkupanBrojDana.Text),
                ukupanIznos = decimal.Parse(txtUkupanIznos.Text),
                Zaposleni = (Zaposleni)cmbZaposleni.SelectedItem,
                Klijent = (Klijent)cmbKlijent.SelectedItem,
                StavkeUgovora = stavke,
                StavkeUgovoraZaBrisanje = pomocna

            };

            //for(int i = 0; i < pomocna.Count; i++)
            //{
            //    if (pomocna[i].Ugovor.idUgovor!=0)
            //    {
            //        controllerStavka.IzbrisiStavku(pomocna[i]);
            //    }
            //}

            controller.IzmeniUgovor(zaUpdate);

        }

        public BindingList<StavkaUgovora> UcitajStavke(int id)
        {

            return controllerStavka.VratiStavkeOdUgovor(id);





        }


        
    }
}

