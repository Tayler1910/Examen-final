namespace Examen_final
{
    partial class Ordenamiento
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
            txtNumero = new TextBox();
            lblTitulo2 = new Label();
            btnInsertar = new Button();
            btnOrdenar = new Button();
            lblArreglo = new Label();
            lstOriginal = new ListBox();
            lblPasos = new Label();
            lstPasos = new ListBox();
            lblResultado = new Label();
            lstResultado = new ListBox();
            lblEstado = new Label();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(300, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(187, 32);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "Ordenamiento";
            // 
            // txtNumero
            // 
            txtNumero.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNumero.Location = new Point(45, 103);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(416, 34);
            txtNumero.TabIndex = 13;
            // 
            // lblTitulo2
            // 
            lblTitulo2.AutoSize = true;
            lblTitulo2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo2.Location = new Point(45, 56);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(237, 32);
            lblTitulo2.TabIndex = 14;
            lblTitulo2.Text = "Ingrese un numero";
            // 
            // btnInsertar
            // 
            btnInsertar.BackColor = Color.Chocolate;
            btnInsertar.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertar.Location = new Point(45, 152);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(184, 66);
            btnInsertar.TabIndex = 15;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = false;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnOrdenar
            // 
            btnOrdenar.BackColor = Color.Chocolate;
            btnOrdenar.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOrdenar.Location = new Point(277, 152);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(184, 66);
            btnOrdenar.TabIndex = 16;
            btnOrdenar.Text = "Ordenar";
            btnOrdenar.UseVisualStyleBackColor = false;
            btnOrdenar.Click += btnOrdenar_Click;
            // 
            // lblArreglo
            // 
            lblArreglo.AutoSize = true;
            lblArreglo.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblArreglo.Location = new Point(45, 243);
            lblArreglo.Name = "lblArreglo";
            lblArreglo.Size = new Size(206, 32);
            lblArreglo.TabIndex = 17;
            lblArreglo.Text = "Arreglo original";
            // 
            // lstOriginal
            // 
            lstOriginal.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstOriginal.FormattingEnabled = true;
            lstOriginal.Location = new Point(45, 293);
            lstOriginal.Name = "lstOriginal";
            lstOriginal.Size = new Size(397, 119);
            lstOriginal.TabIndex = 21;
            // 
            // lblPasos
            // 
            lblPasos.AutoSize = true;
            lblPasos.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPasos.Location = new Point(45, 434);
            lblPasos.Name = "lblPasos";
            lblPasos.Size = new Size(297, 32);
            lblPasos.TabIndex = 22;
            lblPasos.Text = "Pasos del ordenamiento";
            // 
            // lstPasos
            // 
            lstPasos.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstPasos.FormattingEnabled = true;
            lstPasos.Location = new Point(45, 469);
            lstPasos.Name = "lstPasos";
            lstPasos.Size = new Size(397, 119);
            lstPasos.TabIndex = 23;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(45, 625);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(141, 32);
            lblResultado.TabIndex = 24;
            lblResultado.Text = "Resultado ";
            // 
            // lstResultado
            // 
            lstResultado.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstResultado.FormattingEnabled = true;
            lstResultado.Location = new Point(45, 682);
            lstResultado.Name = "lstResultado";
            lstResultado.Size = new Size(397, 119);
            lstResultado.TabIndex = 25;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(481, 489);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(97, 32);
            lblEstado.TabIndex = 26;
            lblEstado.Text = "Estado";
            // 
            // Ordenamiento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(800, 834);
            Controls.Add(lblEstado);
            Controls.Add(lstResultado);
            Controls.Add(lblResultado);
            Controls.Add(lstPasos);
            Controls.Add(lblPasos);
            Controls.Add(lstOriginal);
            Controls.Add(lblArreglo);
            Controls.Add(btnOrdenar);
            Controls.Add(btnInsertar);
            Controls.Add(lblTitulo2);
            Controls.Add(txtNumero);
            Controls.Add(lblTitulo);
            Name = "Ordenamiento";
            Text = "Ordenamiento";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private TextBox txtNumero;
        private Label lblTitulo2;
        private Button btnInsertar;
        private Button btnOrdenar;
        private Label lblArreglo;
        private ListBox lstOriginal;
        private Label lblPasos;
        private ListBox lstPasos;
        private Label lblResultado;
        private ListBox lstResultado;
        private Label lblEstado;
    }
}