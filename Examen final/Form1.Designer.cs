namespace Examen_final
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            btnOrdenamineto = new Button();
            btnColas = new Button();
            btnPilas = new Button();
            btnArbol = new Button();
            btnBusqueda = new Button();
            btlListas = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(283, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(235, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Menu de ejercicios";
            // 
            // btnOrdenamineto
            // 
            btnOrdenamineto.BackColor = Color.Chocolate;
            btnOrdenamineto.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOrdenamineto.Location = new Point(302, 392);
            btnOrdenamineto.Name = "btnOrdenamineto";
            btnOrdenamineto.Size = new Size(197, 56);
            btnOrdenamineto.TabIndex = 2;
            btnOrdenamineto.Text = "Ordenamiento";
            btnOrdenamineto.UseVisualStyleBackColor = false;
            btnOrdenamineto.Click += btnOrdenamineto_Click;
            // 
            // btnColas
            // 
            btnColas.BackColor = Color.Chocolate;
            btnColas.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnColas.Location = new Point(302, 166);
            btnColas.Name = "btnColas";
            btnColas.Size = new Size(197, 56);
            btnColas.TabIndex = 3;
            btnColas.Text = "Colas";
            btnColas.UseVisualStyleBackColor = false;
            btnColas.Click += btnColas_Click;
            // 
            // btnPilas
            // 
            btnPilas.BackColor = Color.Chocolate;
            btnPilas.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPilas.Location = new Point(302, 90);
            btnPilas.Name = "btnPilas";
            btnPilas.Size = new Size(197, 56);
            btnPilas.TabIndex = 4;
            btnPilas.Text = "Pilas";
            btnPilas.UseVisualStyleBackColor = false;
            btnPilas.Click += btnPilas_Click;
            // 
            // btnArbol
            // 
            btnArbol.BackColor = Color.Chocolate;
            btnArbol.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnArbol.Location = new Point(302, 310);
            btnArbol.Name = "btnArbol";
            btnArbol.Size = new Size(197, 56);
            btnArbol.TabIndex = 6;
            btnArbol.Text = "Arboles";
            btnArbol.UseVisualStyleBackColor = false;
            btnArbol.Click += btnArbol_Click;
            // 
            // btnBusqueda
            // 
            btnBusqueda.BackColor = Color.Chocolate;
            btnBusqueda.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBusqueda.Location = new Point(302, 474);
            btnBusqueda.Name = "btnBusqueda";
            btnBusqueda.Size = new Size(197, 56);
            btnBusqueda.TabIndex = 7;
            btnBusqueda.Text = "Busqueda";
            btnBusqueda.UseVisualStyleBackColor = false;
            btnBusqueda.Click += btnBusqueda_Click;
            // 
            // btlListas
            // 
            btlListas.BackColor = Color.Chocolate;
            btlListas.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btlListas.Location = new Point(302, 238);
            btlListas.Name = "btlListas";
            btlListas.Size = new Size(197, 56);
            btlListas.TabIndex = 8;
            btlListas.Text = "Listas";
            btlListas.UseVisualStyleBackColor = false;
            btlListas.Click += btlListas_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(800, 552);
            Controls.Add(btlListas);
            Controls.Add(btnBusqueda);
            Controls.Add(btnArbol);
            Controls.Add(btnPilas);
            Controls.Add(btnColas);
            Controls.Add(btnOrdenamineto);
            Controls.Add(lblTitulo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnOrdenamineto;
        private Button btnColas;
        private Button btnPilas;
        private Button button1;
        private Button btnArbol;
        private Button btnBusqueda;
        private Button btlListas;
    }
}
