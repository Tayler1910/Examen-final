using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Examen_final
{
    public partial class Busqueda : Form
    {
        int[] arreglo = new int[0];
        public Busqueda()
        {
            InitializeComponent();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            int numero;

            if (!int.TryParse(txtNumero.Text, out numero))

            {

                MessageBox.Show("Ingrese un número válido.");

                return;

            }

            Array.Resize(ref arreglo, arreglo.Length + 1);

            arreglo[arreglo.Length - 1] = numero;

            MostrarArreglo();

            txtNumero.Clear();

            lblEstado.Text = "Número agregado: " + numero;
        }

        private void btnLineal_Click(object sender, EventArgs e)
        {
            int numero;

            if (!int.TryParse(txtBuscar.Text, out numero))

            {

                MessageBox.Show("Ingrese el número que desea buscar.");

                return;

            }

            if (arreglo.Length == 0)

            {

                MessageBox.Show("El arreglo está vacío.");

                return;

            }

            lstLineal.Items.Add("Buscando: " + numero);

            int posicion = -1;

            for (int i = 0; i < arreglo.Length; i++)

            {

                lstLineal.Items.Add(

                    "Posición " + (i + 1) + ": " + arreglo[i]

                );

                if (arreglo[i] == numero)

                {

                    posicion = i;

                    break;

                }

            }

            if (posicion != -1)

            {

                lstLineal.Items.Add(

                    "Encontrado en posición: " + (posicion + 1)

                );

                lblEstado.Text = "Número encontrado por búsqueda lineal.";

            }

            else

            {

                lstLineal.Items.Add("Número no encontrado.");

                lblEstado.Text = "Número no encontrado por búsqueda lineal.";

            }

            lstLineal.Items.Add("----------------");
        }

        private void btnBinaria_Click(object sender, EventArgs e)
        {
            int numero;

            if (!int.TryParse(txtBuscar.Text, out numero))

            {

                MessageBox.Show("Ingrese el número que desea buscar.");

                return;

            }

            if (arreglo.Length == 0)

            {

                MessageBox.Show("El arreglo está vacío.");

                return;

            }

            for (int i = 0; i < arreglo.Length - 1; i++)

            {

                if (arreglo[i] > arreglo[i + 1])

                {

                    MessageBox.Show(

                        "El arreglo debe estar ordenado de menor a mayor."

                    );

                    return;

                }

            }

            lstBinaria.Items.Add("Buscando: " + numero);

            int inicio = 0;

            int fin = arreglo.Length - 1;

            int posicion = -1;

            while (inicio <= fin)

            {

                int medio = (inicio + fin) / 2;

                lstBinaria.Items.Add(

                    "Posición " + (medio + 1) + ": " + arreglo[medio]

                );

                if (arreglo[medio] == numero)

                {

                    posicion = medio;

                    break;

                }

                else if (numero < arreglo[medio])

                {

                    fin = medio - 1;

                }

                else

                {

                    inicio = medio + 1;

                }

            }

            if (posicion != -1)

            {

                lstBinaria.Items.Add(

                    "Encontrado en posición: " + (posicion + 1)

                );

                lblEstado.Text = "Número encontrado por búsqueda binaria.";

            }

            else

            {

                lstBinaria.Items.Add("Número no encontrado.");

                lblEstado.Text = "Número no encontrado por búsqueda binaria.";

            }

            lstBinaria.Items.Add("----------------");
        }

        private void MostrarArreglo()
        {
            lstArreglo.Items.Clear();

            for (int i = 0; i < arreglo.Length; i++)
            {
                lstArreglo.Items.Add(arreglo[i]);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Form1 uno = new Form1();
            uno.Show();
            this.Hide();
        }
    }
}
