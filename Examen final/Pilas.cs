using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Examen_final
{
    public partial class btnPush : Form
    {
        List<string> pila = new List<string>();
        public btnPush()
        {
            InitializeComponent();
        }

        private void btnPilas_Click(object sender, EventArgs e)
        {
            string color = txtColor.Text.Trim();
            if (color == "")
            {
                MessageBox.Show("Ingrese un color válido");
                return;
            }
            pila.Add(color);
            MostrarPila();
            txtColor.Clear();
            lblEstado.Text = "Color agregado: " + color;
        }
        private void btnPop_Click(object sender, EventArgs e)
        {
            if (pila.Count == 0)
            {
                MessageBox.Show("La pila está vacía");
                return;
            }
            int posicion = pila.Count - 1;
            string eliminado = pila[posicion];
            pila.RemoveAt(posicion);
            MostrarPila();
            lblEstado.Text = "Color eliminado: " + eliminado;
            MessageBox.Show("Color eliminado: " + eliminado);

        }

        private void btnTope_Click(object sender, EventArgs e)
        {
            if (pila.Count == 0)
            {
                MessageBox.Show("La pila está vacía");
                return;
            }
            int posicion = pila.Count - 1;
            string tope = pila[posicion];
            lblEstado.Text = "El tope es: " + tope;
            MessageBox.Show("El tope es: " + tope);
        }

        private void MostrarPila()
        {
            lstPila.Items.Clear();
            for (int i = pila.Count - 1; i >= 0; i--)
            {
                lstPila.Items.Add(pila[i]);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Hide();
        }
    }
}
