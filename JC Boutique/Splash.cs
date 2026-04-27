using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JC_Boutique
{
    public partial class Splash : Form
    {
        public Splash()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private async void Splash_Load(object sender, EventArgs e)
        {
            await Task.Delay(3000); // 3 segundos

            InterfazPrincipal frm = new InterfazPrincipal();
            frm.Show();

            this.Hide();
        }


       


    }
}
