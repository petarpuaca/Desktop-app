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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace KorisnickiInterfejs
{
    public partial class FrmKlijentIzmeni : Form
    {
        KlijentController controller;
        FrmUpadateKlijent frmUpdate;
        public FrmKlijentIzmeni()
        {
            InitializeComponent();
            controller = new KlijentController();
            UcitajKlijente();

        }

        private void btnNazad_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void UcitajKlijente()
        {
            controller.ucitajKlijente(this);
        }

        private void btnIzaberi_Click(object sender, EventArgs e)
        {
            Zajednicki.Domen.Klijent k = new Zajednicki.Domen.Klijent();
            if (dgvKlijenti.SelectedRows.Count == 1)
            {
                k = (Zajednicki.Domen.Klijent)dgvKlijenti.SelectedRows[0].DataBoundItem;
                frmUpdate = new FrmUpadateKlijent(k);
                this.Hide();
                frmUpdate.ShowDialog();
                this.Show();
                UcitajKlijente();
            }
            else
            {
                MessageBox.Show("Morate izabrati klijenta!");
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            Zajednicki.Domen.Klijent k = new Zajednicki.Domen.Klijent();
            if (dgvKlijenti.SelectedRows.Count == 1)
            {

                var dr = MessageBox.Show(
                            this,
                            "Da li ste sigurni da želite da izbrisete klijenta?",
                            "Potvrda o brisanju",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question,
                            MessageBoxDefaultButton.Button2);

                if (dr != DialogResult.Yes)
                    return;

                k = (Zajednicki.Domen.Klijent)dgvKlijenti.SelectedRows[0].DataBoundItem;
                controller.IzbrisiKlijenta(k);
                UcitajKlijente();
            }
            else
            {
                MessageBox.Show("Morate izabrati klijenta!");
            }
        }

        private void btnPonisti_Click(object sender, EventArgs e)
        {
            txtPretrazi.Text = "";
            UcitajKlijente();
        }

        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPretrazi.Text))
            {
                MessageBox.Show("Molim Vas unesite email za pretragu");
            }
            string uslov =txtPretrazi.Text.Trim();
            controller.filterKlijenti(uslov);

        }
    }
}
