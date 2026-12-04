using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Examen_final
{
    public partial class Colas : Form
    {
        List<string> cola = new List<string>();
        List<string> colaEliminados = new List<string>();
        public Colas()
        {
            InitializeComponent();
        }

        private void btnEnqueue_Click(object sender, EventArgs e)
        {
            string elemento = txtElemento.Text.Trim();

            if (elemento == "")
            {
                MessageBox.Show("Ingrese un elemento");
                return;
            }

            cola.Add(elemento);
            MostrarCola();
            txtElemento.Clear();
            lblEstado.Text = "Elemento agregado: " + elemento;

        }

        private void btnDequeue_Click(object sender, EventArgs e)
        {
            if (cola.Count == 0)
            {
                MessageBox.Show("La cola está vacía");
                return;
            }
            string eliminado = cola[0];
            cola.RemoveAt(0);
            lstEliminados.Items.Add(eliminado);
            MostrarCola();
            lblEstado.Text = "Elemento eliminado: " + eliminado;
        }

        private void btnFront_Click(object sender, EventArgs e)
        {
            if (cola.Count == 0)
            {
                MessageBox.Show("La cola está vacía");
                return;
            }
            string frente = cola[0];
            lblEstado.Text = "Elemento al frente: " + frente;
            MessageBox.Show("Elemento al frente: " + frente);
        }


        private void btnEmpthy_Click(object sender, EventArgs e)
        {
            if (cola.Count == 0)
            {
                MessageBox.Show("La cola está vacía");
                lblEstado.Text = "La cola está vacía";
            }
            else
            {
                MessageBox.Show("La cola no está vacía");
                lblEstado.Text = "La cola tiene " + cola.Count + " elementos";
            }


        }

        private void MostrarCola()
        {
            lstCola.Items.Clear();
            for (int i = 0; i < cola.Count; i++)
            {
                lstCola.Items.Add(cola[i]);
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
