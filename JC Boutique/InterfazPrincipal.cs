using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JC_Boutique
{
    public partial class InterfazPrincipal : Form
    {

        Form formActivo = null;
        public InterfazPrincipal()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

        }


        private void AbrirEnPanel2(Form formHijo)
        {
            splitContainer2.Panel2.Controls.Clear();

            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;

            splitContainer2.Panel2.Controls.Add(formHijo);
            formHijo.Show();
        }




        private void InterfazPrincipal_Load(object sender, EventArgs e)
        {
            // boton de minimizar
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.FlatAppearance.BorderSize = 0;
            iconButton1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            iconButton1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            iconButton1.BackColor = Color.Transparent;
            iconButton1.UseVisualStyleBackColor = false;

            // boton de quita pantalla completa
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.FlatAppearance.BorderSize = 0;
            iconButton2.FlatAppearance.MouseOverBackColor = Color.Transparent;
            iconButton2.FlatAppearance.MouseDownBackColor = Color.Transparent;
            iconButton2.BackColor = Color.Transparent;
            iconButton2.UseVisualStyleBackColor = false;

            // boton de salir 
            btnsalir.FlatStyle = FlatStyle.Flat;
            btnsalir.FlatAppearance.BorderSize = 0;
            btnsalir.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnsalir.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnsalir.BackColor = Color.Transparent;
            btnsalir.UseVisualStyleBackColor = false;
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnProducto_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void btnPuntodeventa_Click(object sender, EventArgs e)
        {
            AbrirEnPanel2(new FormPuntodeventa());
        }
    }
}
