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
    public partial class FrmUpadateKlijent : Form
    {
        KlijentController controller;
        Klijent update;
        public FrmUpadateKlijent(Klijent k)
        {
            InitializeComponent();
            update = k;
            controller = new KlijentController();
            //MessageBox.Show(k.idKlijent.ToString());
            txtIme.Text = k.ime;
            txtPrezime.Text = k.prezime;
            txtTelefon.Text = k.telefon;
            txtEmail.Text = k.email;
            cmbGrad.DataSource = controller.PopuniGradove();
            cmbGrad.DisplayMember = "naziv";
            cmbGrad.ValueMember = "idGrad";
            cmbGrad.SelectedValue = k.Grad.idGrad;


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

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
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

        private void btnNazad_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnZapamti_Click(object sender, EventArgs e)
        {
            if (Validacija())
            {
                if (!proveraVrednosti())
                {
                    return;
                }
                var dr = MessageBox.Show(
                            this,
                            "Da li ste sigurni da želite da sačuvate izmene?",
                            "Potvrda izmene",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question,
                            MessageBoxDefaultButton.Button2);

                if (dr != DialogResult.Yes)
                    return;

                update.email = txtEmail.Text;
                update.ime=txtIme.Text;
                update.prezime=txtPrezime.Text;
                update.telefon=txtTelefon.Text;
                update.Grad = (Grad)cmbGrad.SelectedItem;

                controller.IzmeniKlijenta(update);

            }
            else
            {
                MessageBox.Show("Molimo vas da popunite sva polja");
            }
             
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
            if (!int.TryParse(txtTelefon.Text,out var broj))
            {
                txtTelefon.BackColor = Color.Salmon;
                MessageBox.Show("Molimo vas da u polje telefon unesete samo brojeve");
                return false;
            }
            return true;
        }
    }
}
