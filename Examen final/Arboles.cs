using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Examen_final
{
    public partial class Arboles : Form
    {
        NodoArbol raiz = null;
        public Arboles()
        {
            InitializeComponent();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            int numero;

            if (!int.TryParse(txtElemento.Text, out numero))
            {
                MessageBox.Show("Ingrese un número válido");
                return;
            }
            if (Existe(numero, raiz))
            {
                MessageBox.Show("El numero ya existe");
                return;
            }

            raiz = InsertarNodo(raiz, numero);
            MostrarArbol();
            txtElemento.Clear();
            lblEstado.Text = "Elemento insertado" + numero;
        }
        private NodoArbol InsertarNodo(NodoArbol actual, int numero)
        {
            if (actual == null)
            {
                NodoArbol nuevo = new NodoArbol();
                nuevo.dato = numero;
                return nuevo;
            }
            if (numero < actual.dato)
            {
                actual.izquierdo = InsertarNodo(actual.izquierdo, numero);
            }
            else if (numero > actual.dato)
            {
                actual.derecho = InsertarNodo(actual.derecho, numero);
            }

            return actual;
        }

        private bool Existe(int numero, NodoArbol actual)
        {
            if (actual == null)
            {
                return false;
            }
            if (actual.dato == numero)
            {
                return true;
            }
            if (numero < actual.dato)
            {
                return Existe(numero, actual.izquierdo);
            }
            else
            {
                return Existe(numero, actual.derecho);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lstInorden.Items.Clear();
            if (raiz == null)
            {
                MessageBox.Show("El arbol esta vacio");
                return;
            }
            RecorridoInorden(raiz);
            lblEstado.Text = "Recorrido inorden realizado";
        }

        private void RecorridoInorden(NodoArbol actual)
        {
            if (actual != null)
            {
                RecorridoInorden(actual.izquierdo);
                lstInorden.Items.Add(actual.dato);
                RecorridoInorden(actual.derecho);
            }
        }
        private void MostrarArbol()
        {
            tvArbol.Nodes.Clear();
            if (raiz == null)
            {
                return;
            }
            TreeNode nodoRaiz = new TreeNode(raiz.dato.ToString());
            tvArbol.Nodes.Add(nodoRaiz);

            AgregarNodos(raiz.izquierdo, nodoRaiz);
            AgregarNodos(raiz.derecho, nodoRaiz);
            tvArbol.ExpandAll();
        }

        private void AgregarNodos(NodoArbol actual, TreeNode padre)
        {
            if (actual != null)
            {
                TreeNode nuevo = new TreeNode(actual.dato.ToString());

                padre.Nodes.Add(nuevo);
                AgregarNodos(actual.izquierdo, nuevo);
                AgregarNodos(actual.derecho, nuevo);

            }
        }

        public class NodoArbol
        {
            public int dato;
            public NodoArbol izquierdo;
            public NodoArbol derecho;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Form1 uno = new Form1();
            uno.Show();
            this.Hide(); 
        }
    }

}
