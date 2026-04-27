using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JC_Boutique
{
    public partial class FormPuntodeventa : Form
    {
        public FormPuntodeventa()
        {
            InitializeComponent();
        }
        void SeleccionarMetodo(IconButton btnSeleccionado)
        {
            IconButton[] botones = {
            BtnMetodoefectivo,
            BtnMetodotarjeta,
            BtnMetodotranferencia
        };

            foreach (var btn in botones)
            {
                btn.BackColor = Color.FromArgb(40, 40, 40);
                btn.ForeColor = Color.White;
                btn.IconColor = Color.White;
            }

            btnSeleccionado.BackColor = Color.Gold;
            btnSeleccionado.ForeColor = Color.Black;
            btnSeleccionado.IconColor = Color.Black;
        }


        private void cmbMetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMetodoPago.SelectedItem == null)
                return;

            bool esApartado = cmbMetodoPago.SelectedItem.ToString().Contains("Apartado");

            // 🔓 Activa o bloquea
            cmbPlazo.Enabled = esApartado;
        }


        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtnMetodoefectivo_Click(object sender, EventArgs e)
        {
            SeleccionarMetodo(BtnMetodoefectivo);
        }

        private void FormPuntodeventa_Load(object sender, EventArgs e)
        {
            // Combo método
            cmbMetodoPago.Items.Clear();
            cmbMetodoPago.Items.Add("Contado");
            cmbMetodoPago.Items.Add("Apartado");
            cmbMetodoPago.SelectedIndex = 0;

            // Combo plazo
            cmbPlazo.Items.Clear();
            cmbPlazo.Items.Add("15 días");
            cmbPlazo.Items.Add("20 días");
            cmbPlazo.Items.Add("30 días");
            cmbPlazo.SelectedIndex = 0;

            // 🔒 Desactivado al inicio
            cmbPlazo.Enabled = false;

        }





        private void BtnMetodotarjeta_Click(object sender, EventArgs e)
        {
            SeleccionarMetodo(BtnMetodotarjeta);
        }

        private void BtnMetodotranferencia_Click(object sender, EventArgs e)
        {
            SeleccionarMetodo(BtnMetodotranferencia);
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnpago_Click(object sender, EventArgs e)
        {
            string metodo = cmbMetodoPago.SelectedItem.ToString();
            string plazo = cmbPlazo.Enabled ? cmbPlazo.SelectedItem.ToString() : "";

            // Validación
            if (metodo == "Apartado" && string.IsNullOrEmpty(plazo))
            {
                MessageBox.Show("Selecciona un plazo");
                return;
            }

            MessageBox.Show("Método: " + metodo + "\nPlazo: " + plazo);
        }
    }
}
