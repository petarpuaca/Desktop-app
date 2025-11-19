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
    public partial class FrmPrikaziUgovor : Form
    {
        UgovorController controller;
        BindingList<Ugovor> ugovori;
        FrmIzmeniUgovor frmIzmeni;
        public FrmPrikaziUgovor()
        {
            InitializeComponent();
            controller = new UgovorController();
            ugovori = new BindingList<Ugovor>();
            ugovori = UcitajUgovore();
            dataGridView1.DataSource = ugovori;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        public BindingList<Ugovor> UcitajUgovore()
        {
            return controller.UcitajUgovore();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Molim vas odaberite Ugovor za brisanje");
                return;
            }
            Ugovor u = dataGridView1.SelectedRows[0].DataBoundItem as Ugovor;
            controller.ObrisiUgovor(u);
            dataGridView1.DataSource = UcitajUgovore();
        }

        private void btnNazad_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Molim vas odaberite Ugovor za izmenu");
                return;
            }
            Ugovor u = dataGridView1.SelectedRows[0].DataBoundItem as Ugovor;

            this.Hide();
            frmIzmeni = new FrmIzmeniUgovor(u);
            frmIzmeni.ShowDialog();
            ugovori = UcitajUgovore();
            dataGridView1.DataSource = ugovori;
            this.Show();
        }

        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPretrazi.Text))
            {
                dataGridView1.DataSource = controller.PretraziUgovor(txtPretrazi.Text.Trim());
            }
        }

        private void Ponisti_Click(object sender, EventArgs e)
        {
            ugovori = UcitajUgovore();
            dataGridView1.DataSource = ugovori;
            txtPretrazi.Text = "";
        }
    }
}
