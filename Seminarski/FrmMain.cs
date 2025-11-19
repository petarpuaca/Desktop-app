using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KorisnickiInterfejs
{
    public partial class FrmMain : Form
    {
        FrmKreirajKlijent frmKreirajKlijent;
        FrmKlijentIzmeni frmKlijentIzmeni;
        FrmUbaciRadniOdnos frmRadniOdnos;
        FrmKreirajUgovor frmKreirajUgovor;
        FrmPrikaziUgovor frmPrikaziUgovor;
        public FrmMain()
        {
            InitializeComponent();
            lblPrijavljeni.Text += Session.TrenutnoPrijavljeni.ToString();

        }

        private void kreirajKlijentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKreirajKlijent = new FrmKreirajKlijent();
            this.Hide();
            frmKreirajKlijent.ShowDialog();
            this.Show();
        }

        private void promeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKlijentIzmeni = new FrmKlijentIzmeni();
            this.Hide();
            frmKlijentIzmeni.ShowDialog();
            this.Show();


        }

        private void ubaciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRadniOdnos = new FrmUbaciRadniOdnos();
            this.Hide();
            frmRadniOdnos.ShowDialog();
            this.Show();
        }

        private void kreirajToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmKreirajUgovor = new FrmKreirajUgovor();
            frmKreirajUgovor.ShowDialog();
            this.Show();
        }

        private void pretraziToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmPrikaziUgovor = new FrmPrikaziUgovor();
            frmPrikaziUgovor.ShowDialog();
            this.Show();
        }

        private void ugovorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void promeniToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
    }
}
