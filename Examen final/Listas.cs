using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Examen_final
{
    public partial class Listas : Form
    {
        Nodo inicio = null;
        public Listas()
        {
            InitializeComponent();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            int numero;
            if (!int.TryParse(txtElemento.Text.Trim(), out numero))
            {
                MessageBox.Show("Ingrese un número válido");
                return;
            }

            Nodo nuevo = new Nodo();
            nuevo.dato = numero;
            nuevo.siguiente = null;

            if (inicio == null)
            {
                inicio = nuevo;
            }
            else
            {
                Nodo actual = inicio;
                while (actual.siguiente != null)
                {
                    actual = actual.siguiente;
                }
                actual.siguiente = nuevo;
            }

            MostrarLista();
            txtElemento.Clear();
            lblEstado.Text = "Elemento agregado: " + numero;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int numero;
            if (!int.TryParse(txtElemento.Text, out numero))
            {
                MessageBox.Show("Ingrese un número válido");
                return;
            }
            if (inicio == null)
            {
                MessageBox.Show("La lista está vacía");
                return;
            }
            if (inicio.dato == numero)
            {
                inicio = inicio.siguiente;
                MostrarLista();
                lblEstado.Text = "Elemento eliminado: " + numero;
                txtElemento.Clear();
                return;
            }

            Nodo actual = inicio;
            while (actual.siguiente != null && actual.siguiente.dato != numero)
            {
                actual = actual.siguiente;
            }
            if (actual.siguiente == null)
            {
                MessageBox.Show("Elemento no existe");
                return;
            }

            actual.siguiente = actual.siguiente.siguiente;
            MostrarLista();
            lblEstado.Text = "Elemento eliminado: " + numero;
            txtElemento.Clear();
        }



        private void MostrarLista()
        {
            lstLista.Items.Clear();
            if (inicio == null)
            {
                lstLista.Items.Add("La lista está vacía");
                return;
            }

            Nodo actual = inicio;
            while (actual != null)
            {
                if (actual.siguiente != null)
                {
                    lstLista.Items.Add(actual.dato + " -> " + actual.siguiente.dato);
                }
                else
                {
                    lstLista.Items.Add(actual.dato + " -> fin");
                }

                actual = actual.siguiente;
            }

        }

        public class Nodo
        {
            public int dato;
            public Nodo siguiente;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Hide();
        }
    }
}
