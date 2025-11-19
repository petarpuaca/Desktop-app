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
using Zajednicki.Domen;

namespace KorisnickiInterfejs
{
    public partial class FrmKreirajKlijent : Form
    {
        KlijentController controller;
        GradController gradController;
        public FrmKreirajKlijent()
        {
            InitializeComponent();
            controller = new KlijentController();
            gradController = new GradController();
            //izbacio sam formu iz kontrolera i prosledio je metodi, sacuvaj clana
            UcitajGradove();
        }

        public void UcitajGradove()
        {
            List<Grad> gradovi = gradController.UcitajGradove();
            cmbGrad.DataSource = gradovi;
            cmbGrad.SelectedIndex = -1;
            cmbGrad.DisplayMember = "naziv";
            cmbGrad.SelectedIndex = -1;

        }

        public bool Validacija()
        {
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtIme.Text))
            {
                txtIme.BackColor = Color.Salmon;
                ok = false;
            }
            else txtIme.BackColor = Color.White;

            if (string.IsNullOrWhiteSpace(txtPrezime.Text))
            {
                txtPrezime.BackColor = Color.Salmon;
                ok = false;
            }
            else txtPrezime.BackColor = Color.White;

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@")) 
            {
                txtEmail.BackColor = Color.Salmon;
                ok = false;
            }
            else txtEmail.BackColor = Color.White;

            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                txtTelefon.BackColor = Color.Salmon;
                ok = false;
            }
            else txtTelefon.BackColor = Color.White;

            if (cmbGrad.SelectedIndex < 0)
            {
                cmbGrad.BackColor = Color.Salmon;
                ok = false;
            }
            else cmbGrad.BackColor = Color.White;

            return ok;
        }

        private void btnZapamti_Click(object sender, EventArgs e)
        {
            if (Validacija())
            {
                if(!proveraVrednosti()) return;
                controller.SacuvajKlijenta(this);
            }
            else
            {
                MessageBox.Show("Proveri da li su sva polja uneta");
            }
        }

        private void btnNazad_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public bool proveraVrednosti()
        {

            if (!txtIme.Text.All(char.IsLetter))
            {
                txtIme.BackColor = Color.Salmon;
                MessageBox.Show("Molimo vas da u imenu ne unosite brojeve");
                return false;
            }
            if (!(txtPrezime.Text).All(char.IsLetter))
            {
                MessageBox.Show("Molimo vas da u prezimenu ne unosite brojeve");
                return false;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                txtEmail.BackColor = Color.Salmon;
                MessageBox.Show("Molimo Vas da unesete ispravan email : example@gmail.com");
                return false;
            }
            if (!int.TryParse(txtTelefon.Text, out var broj))
            {
                txtTelefon.BackColor = Color.Salmon;
                MessageBox.Show("Molimo vas da u polje telefon unesete samo brojeve");
                return false;
            }
            return true;
        }
    }
}
