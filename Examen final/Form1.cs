namespace Examen_final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPilas_Click(object sender, EventArgs e)
        {
            btnPush formulario = new btnPush();
            formulario.Show();
            this.Hide();
        }

        private void btnColas_Click(object sender, EventArgs e)
        {
            Colas colas = new Colas();
            colas.Show();
            this.Hide();
        }

        private void btlListas_Click(object sender, EventArgs e)
        {
            Listas listas = new Listas();
            listas.Show();
            this.Hide();
        }

        private void btnArbol_Click(object sender, EventArgs e)
        {
            Arboles arbol = new Arboles();
            arbol.Show();
            this.Hide();
        }

        private void btnOrdenamineto_Click(object sender, EventArgs e)
        {
            Ordenamiento ord = new Ordenamiento();
            ord.Show();
            this.Hide();
        }

        private void btnBusqueda_Click(object sender, EventArgs e)
        {
            Busqueda Bus = new Busqueda();
            Bus.Show();
            this.Hide();
        }
    }
}
