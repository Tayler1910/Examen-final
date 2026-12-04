namespace Examen_final
{
    partial class Busqueda
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblTitulo2 = new Label();
            txtNumero = new TextBox();
            btnInsertar = new Button();
            lblArreglo = new Label();
            lstArreglo = new ListBox();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnLineal = new Button();
            btnBinaria = new Button();
            lstLineal = new ListBox();
            lstBinaria = new ListBox();
            btnVolver = new Button();
            lblEstado = new Label();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(331, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(135, 32);
            lblTitulo.TabIndex = 4;
            lblTitulo.Text = "Busqueda";
            // 
            // lblTitulo2
            // 
            lblTitulo2.AutoSize = true;
            lblTitulo2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo2.Location = new Point(34, 44);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(237, 32);
            lblTitulo2.TabIndex = 14;
            lblTitulo2.Text = "Ingrese un numero";
            // 
            // txtNumero
            // 
            txtNumero.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNumero.Location = new Point(34, 79);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(416, 34);
            txtNumero.TabIndex = 15;
            // 
            // btnInsertar
            // 
            btnInsertar.BackColor = Color.Chocolate;
            btnInsertar.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertar.Location = new Point(34, 119);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(184, 66);
            btnInsertar.TabIndex = 16;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = false;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // lblArreglo
            // 
            lblArreglo.AutoSize = true;
            lblArreglo.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblArreglo.Location = new Point(34, 188);
            lblArreglo.Name = "lblArreglo";
            lblArreglo.Size = new Size(105, 32);
            lblArreglo.TabIndex = 17;
            lblArreglo.Text = "Arreglo";
            // 
            // lstArreglo
            // 
            lstArreglo.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstArreglo.FormattingEnabled = true;
            lstArreglo.Location = new Point(34, 228);
            lstArreglo.Name = "lstArreglo";
            lstArreglo.Size = new Size(397, 119);
            lstArreglo.TabIndex = 22;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuscar.Location = new Point(34, 366);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(320, 32);
            lblBuscar.TabIndex = 23;
            lblBuscar.Text = "Numero que desea buscar";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(34, 401);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(416, 34);
            txtBuscar.TabIndex = 24;
            // 
            // btnLineal
            // 
            btnLineal.BackColor = Color.Chocolate;
            btnLineal.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLineal.Location = new Point(34, 466);
            btnLineal.Name = "btnLineal";
            btnLineal.Size = new Size(238, 66);
            btnLineal.TabIndex = 25;
            btnLineal.Text = "Busqueda lineal";
            btnLineal.UseVisualStyleBackColor = false;
            btnLineal.Click += btnLineal_Click;
            // 
            // btnBinaria
            // 
            btnBinaria.BackColor = Color.Chocolate;
            btnBinaria.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBinaria.Location = new Point(493, 466);
            btnBinaria.Name = "btnBinaria";
            btnBinaria.Size = new Size(238, 66);
            btnBinaria.TabIndex = 26;
            btnBinaria.Text = "Busqueda binaria";
            btnBinaria.UseVisualStyleBackColor = false;
            btnBinaria.Click += btnBinaria_Click;
            // 
            // lstLineal
            // 
            lstLineal.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstLineal.FormattingEnabled = true;
            lstLineal.Location = new Point(12, 538);
            lstLineal.Name = "lstLineal";
            lstLineal.Size = new Size(296, 142);
            lstLineal.TabIndex = 27;
            // 
            // lstBinaria
            // 
            lstBinaria.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstBinaria.FormattingEnabled = true;
            lstBinaria.Location = new Point(467, 538);
            lstBinaria.Name = "lstBinaria";
            lstBinaria.Size = new Size(296, 142);
            lstBinaria.TabIndex = 28;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.Chocolate;
            btnVolver.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(560, 89);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(184, 66);
            btnVolver.TabIndex = 29;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(22, 712);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(97, 32);
            lblEstado.TabIndex = 30;
            lblEstado.Text = "Estado";
            // 
            // Busqueda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(800, 764);
            Controls.Add(lblEstado);
            Controls.Add(btnVolver);
            Controls.Add(lstBinaria);
            Controls.Add(lstLineal);
            Controls.Add(btnBinaria);
            Controls.Add(btnLineal);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(lstArreglo);
            Controls.Add(lblArreglo);
            Controls.Add(btnInsertar);
            Controls.Add(txtNumero);
            Controls.Add(lblTitulo2);
            Controls.Add(lblTitulo);
            Name = "Busqueda";
            Text = "Busqueda";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblTitulo2;
        private TextBox txtNumero;
        private Button btnInsertar;
        private Label lblArreglo;
        private ListBox lstArreglo;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnLineal;
        private Button btnBinaria;
        private ListBox lstLineal;
        private ListBox lstBinaria;
        private Button btnVolver;
        private Label lblEstado;
    }
}