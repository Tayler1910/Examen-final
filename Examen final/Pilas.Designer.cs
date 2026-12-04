namespace Examen_final
{
    partial class btnPush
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
            btnPilas = new Button();
            btnPop = new Button();
            btnTope = new Button();
            lblTitulo2 = new Label();
            txtColor = new TextBox();
            lstPila = new ListBox();
            lblEstado = new Label();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(347, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(73, 32);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Pilas";
            // 
            // btnPilas
            // 
            btnPilas.BackColor = Color.Chocolate;
            btnPilas.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPilas.Location = new Point(28, 198);
            btnPilas.Name = "btnPilas";
            btnPilas.Size = new Size(174, 56);
            btnPilas.TabIndex = 5;
            btnPilas.Text = "Push";
            btnPilas.UseVisualStyleBackColor = false;
            btnPilas.Click += btnPilas_Click;
            // 
            // btnPop
            // 
            btnPop.BackColor = Color.Chocolate;
            btnPop.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPop.Location = new Point(288, 198);
            btnPop.Name = "btnPop";
            btnPop.Size = new Size(174, 56);
            btnPop.TabIndex = 6;
            btnPop.Text = "Pop";
            btnPop.UseVisualStyleBackColor = false;
            btnPop.Click += btnPop_Click;
            // 
            // btnTope
            // 
            btnTope.BackColor = Color.Chocolate;
            btnTope.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTope.Location = new Point(525, 198);
            btnTope.Name = "btnTope";
            btnTope.Size = new Size(174, 56);
            btnTope.TabIndex = 7;
            btnTope.Text = "Tope";
            btnTope.UseVisualStyleBackColor = false;
            btnTope.Click += btnTope_Click;
            // 
            // lblTitulo2
            // 
            lblTitulo2.AutoSize = true;
            lblTitulo2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo2.Location = new Point(28, 70);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(206, 32);
            lblTitulo2.TabIndex = 8;
            lblTitulo2.Text = "Ingrese un color";
            // 
            // txtColor
            // 
            txtColor.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtColor.Location = new Point(28, 128);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(671, 34);
            txtColor.TabIndex = 9;
            // 
            // lstPila
            // 
            lstPila.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstPila.FormattingEnabled = true;
            lstPila.Location = new Point(28, 376);
            lstPila.Name = "lstPila";
            lstPila.Size = new Size(681, 280);
            lstPila.TabIndex = 10;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(288, 328);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(97, 32);
            lblEstado.TabIndex = 11;
            lblEstado.Text = "Estado";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.Chocolate;
            btnVolver.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(288, 682);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(174, 56);
            btnVolver.TabIndex = 12;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnPush
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(761, 762);
            Controls.Add(btnVolver);
            Controls.Add(lblEstado);
            Controls.Add(lstPila);
            Controls.Add(txtColor);
            Controls.Add(lblTitulo2);
            Controls.Add(btnTope);
            Controls.Add(btnPop);
            Controls.Add(btnPilas);
            Controls.Add(lblTitulo);
            Name = "btnPush";
            Text = "Pilas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnPilas;
        private Button btnPop;
        private Button btnTope;
        private Label lblTitulo2;
        private TextBox txtColor;
        private ListBox lstPila;
        private Label lblEstado;
        private Button btnVolver;
    }
}