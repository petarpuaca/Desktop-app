namespace Server
{
    public partial class FrmServer : Form
    {
        Server server;
        public FrmServer()
        {
            InitializeComponent();
            server = new Server();
            btnZaustavi.Enabled = false;

        }

        private void btnPokreni_Click(object sender, EventArgs e)
        {
            server.Listen();
            Thread nit = new Thread(server.Start);
            nit.IsBackground = true;
            nit.Start();
            btnPokreni.Enabled = false;
            btnZaustavi.Enabled = true;
        }

        private void btnZaustavi_Click(object sender, EventArgs e)
        {
            server.Stop();

            btnZaustavi.Enabled = false;
            btnPokreni.Enabled = true;
        }
    }
}
