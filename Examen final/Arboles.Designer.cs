namespace Examen_final
{
    partial class Arboles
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
            button1 = new Button();
            lstInorden = new ListBox();
            tvArbol = new TreeView();
            lblEstado = new Label();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(298, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(213, 32);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Arboles binarios";
            // 
            // txtElemento
            // 
            txtElemento.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtElemento.Location = new Point(12, 103);
            txtElemento.Name = "txtElemento";
            txtElemento.Size = new Size(298, 34);
            txtElemento.TabIndex = 12;
            // 
            // lblTitulo2
            // 
            lblTitulo2.AutoSize = true;
            lblTitulo2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo2.Location = new Point(12, 58);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(237, 32);
            lblTitulo2.TabIndex = 13;
            lblTitulo2.Text = "Ingrese un numero";
            // 
            // btnInsertar
            // 
            btnInsertar.BackColor = Color.Chocolate;
            btnInsertar.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertar.Location = new Point(12, 158);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(184, 66);
            btnInsertar.TabIndex = 14;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = false;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Chocolate;
            button1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 501);
            button1.Name = "button1";
            button1.Size = new Size(184, 73);
            button1.TabIndex = 19;
            button1.Text = "Recorrido \r\nInorden";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lstInorden
            // 
            lstInorden.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstInorden.FormattingEnabled = true;
            lstInorden.Location = new Point(367, 461);
            lstInorden.Name = "lstInorden";
            lstInorden.Size = new Size(397, 142);
            lstInorden.TabIndex = 20;
            // 
            // tvArbol
            // 
            tvArbol.Location = new Point(367, 158);
            tvArbol.Name = "tvArbol";
            tvArbol.Size = new Size(397, 223);
            tvArbol.TabIndex = 21;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(367, 415);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(97, 32);
            lblEstado.TabIndex = 22;
            lblEstado.Text = "Estado";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.Chocolate;
            btnVolver.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(12, 352);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(174, 56);
            btnVolver.TabIndex = 23;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // Arboles
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(837, 616);
            Controls.Add(btnVolver);
            Controls.Add(lblEstado);
            Controls.Add(tvArbol);
            Controls.Add(lstInorden);
            Controls.Add(button1);
            Controls.Add(btnInsertar);
            Controls.Add(lblTitulo2);
            Controls.Add(txtElemento);
            Controls.Add(lblTitulo);
            Name = "Arboles";
            Text = "Arboles";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private TextBox txtElemento;
        private Label lblTitulo2;
        private Button btnInsertar;
        private Button button1;
        private ListBox lstInorden;
        private TreeView tvArbol;
        private Label lblEstado;
        private Button btnVolver;
    }
}