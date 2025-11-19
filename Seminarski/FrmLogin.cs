using System.Diagnostics.Metrics;
using System.Drawing;
using System;
using KorisnickiInterfejs.GUI_KONTROLERI;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Seminarski
{
    public partial class FrmLogin : Form
    {
        ZaposleniLoginController loginController;
        public FrmLogin()
        {
            InitializeComponent();
            loginController= new ZaposleniLoginController(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            loginController.Login();
        }
    }
}
