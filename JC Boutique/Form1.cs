using FontAwesome.Sharp;
using System.Drawing;
namespace JC_Boutique
{
    public partial class Loggin : Form
    {
        public Loggin()
        {
            InitializeComponent();
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Loggin_Load(object sender, EventArgs e)
        {
            IconButton btnVer = new IconButton();
            btnVer.Text = "Ver";
            btnVer.IconChar = IconChar.Eye;
            btnVer.IconColor = Color.Black;
            btnVer.IconSize = 20;
            btnVer.Size = new Size(100, 40);
            btnVer.Location = new Point(50, 50);

            this.Controls.Add(btnVer);
        }



        private void btnver_Click(object sender, EventArgs e)
        {

        }

        private void btnsalida_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Splash splash = new Splash();
            splash.Show();

            this.Hide();
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
