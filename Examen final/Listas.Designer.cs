namespace Examen_final
{
    partial class Listas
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
            txtElemento = new TextBox();
            lblTitulo2 = new Label();
            btnInsertar = new Button();
            btnEliminar = new Button();
            lstLista = new ListBox();
            lblEstado = new Label();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(279, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(210, 32);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Listas enlazadas";
            // 
            // txtElemento
            // 
            txtElemento.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtElemento.Location = new Point(12, 103);
            txtElemento.Name = "txtElemento";
            txtElemento.Size = new Size(671, 34);
            txtElemento.TabIndex = 11;
            // 
            // lblTitulo2
            // 
            lblTitulo2.AutoSize = true;
            lblTitulo2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo2.Location = new Point(12, 58);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(237, 32);
            lblTitulo2.TabIndex = 12;
            lblTitulo2.Text = "Ingrese un numero";
            // 
            // btnInsertar
            // 
            btnInsertar.BackColor = Color.Chocolate;
            btnInsertar.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertar.Location = new Point(12, 157);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(174, 56);
            btnInsertar.TabIndex = 13;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = false;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Chocolate;
            btnEliminar.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(293, 157);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(174, 56);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lstLista
            // 
            lstLista.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstLista.FormattingEnabled = true;
            lstLista.Location = new Point(12, 243);
            lstLista.Name = "lstLista";
            lstLista.Size = new Size(354, 280);
            lstLista.TabIndex = 17;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(403, 357);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(97, 32);
            lblEstado.TabIndex = 18;
            lblEstado.Text = "Estado";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.Chocolate;
            btnVolver.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(567, 157);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(174, 56);
            btnVolver.TabIndex = 19;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // Listas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(800, 535);
            Controls.Add(btnVolver);
            Controls.Add(lblEstado);
            Controls.Add(lstLista);
            Controls.Add(btnEliminar);
            Controls.Add(btnInsertar);
            Controls.Add(lblTitulo2);
            Controls.Add(txtElemento);
            Controls.Add(lblTitulo);
            Name = "Listas";
            Text = "Listas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private TextBox txtElemento;
        private Label lblTitulo2;
        private Button btnInsertar;
        private Button btnEliminar;
        private ListBox lstLista;
        private Label lblEstado;
        private Button btnVolver;
    }
}