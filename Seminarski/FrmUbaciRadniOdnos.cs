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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace KorisnickiInterfejs
{
    public partial class FrmUbaciRadniOdnos : Form
    {
        RadniOdnosController controller;
        List<int> meseci;
        List<String> zaposlenje;
        public FrmUbaciRadniOdnos()
        {
            InitializeComponent();
            meseci = new List<int> { 6, 9, 12, 18 };
            zaposlenje = new List<String> { "praksa", "probniRad", "zaStalno" };
            cmbMeseci.DataSource = meseci;
            cmbMeseci.SelectedIndex = -1;
            cmbVrsta.DataSource = zaposlenje;
            cmbVrsta.SelectedIndex = -1;
            controller = new RadniOdnosController(this);


        }

        public bool Validacija()
        {
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtPlata.Text))
            {
                txtPlata.BackColor = Color.Salmon;
                ok = false;
            }

            if (cmbMeseci.SelectedIndex < 0)
            {
                cmbMeseci.BackColor = Color.Salmon;
                ok = false;
            }
            else cmbMeseci.BackColor = Color.White;
            if (cmbVrsta.SelectedIndex < 0)
            {
                cmbVrsta.BackColor = Color.Salmon;
                ok = false;
            }
            else cmbVrsta.BackColor = Color.White;

            return ok;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (!Validacija())
            {
                MessageBox.Show("Popunite sve polja!");
                return;
            }
            if(!decimal.TryParse(txtPlata.Text,out var broj))
            {
                MessageBox.Show("U polje za unos plate su dozvoljeni samo brojevi!");
                return;
            }
            

            controller.UbaciRadniOdnos(this);
        }

        private void btnNazad_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
