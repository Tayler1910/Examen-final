using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Examen_final
{
    public partial class Ordenamiento : Form
    {
        int[] arreglo = new int[0];
        public Ordenamiento()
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

            txtNumero.Clear();

            lblEstado.Text = "Número agregado: " + numero;
            MostrarOriginal();
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (arreglo.Length == 0)

            {

                MessageBox.Show("Ingrese números primero.");

                return;

            }

            lstOriginal.Items.Clear();

            lstPasos.Items.Clear();

            lstResultado.Items.Clear();

            lstOriginal.Items.Add(string.Join(", ", arreglo));

            int[] copia = new int[arreglo.Length];

            Array.Copy(arreglo, copia, arreglo.Length);

            for (int i = 0; i < copia.Length - 1; i++)

            {

                for (int j = 0; j < copia.Length - 1 - i; j++)

                {

                    if (copia[j] > copia[j + 1])

                    {

                        int temporal = copia[j];

                        copia[j] = copia[j + 1];

                        copia[j + 1] = temporal;

                    }

                }

                lstPasos.Items.Add(

                    "Paso " + (i + 1) + ": " +

                    string.Join(", ", copia)

                );

            }

            lstResultado.Items.Add(string.Join(", ", copia));

            lblEstado.Text = "Ordenamiento completado.";
        }
        private void MostrarOriginal()
        {
            lstOriginal.Items.Clear();
            lstOriginal.Items.Add(string.Join(", ", arreglo));
        }

    } 
}
