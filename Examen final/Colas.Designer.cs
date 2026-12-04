namespace Examen_final
{
    partial class Colas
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
            txtElemento = new TextBox();
            btnEnqueue = new Button();
            btnDequeue = new Button();
            btnFront = new Button();
            btnEmpthy = new Button();
            lstCola = new ListBox();
            lblEstado = new Label();
            btnVolver = new Button();
            lstEliminados = new ListBox();
            lblEliminados = new Label();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(354, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(70, 32);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Cola";
            // 
            // lblTitulo2
            // 
            lblTitulo2.AutoSize = true;
            lblTitulo2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo2.Location = new Point(30, 82);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(258, 32);
            lblTitulo2.TabIndex = 2;
            lblTitulo2.Text = "Ingrese un Elemento";
            // 
            // txtElemento
            // 
            txtElemento.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtElemento.Location = new Point(30, 117);
            txtElemento.Name = "txtElemento";
            txtElemento.Size = new Size(671, 34);
            txtElemento.TabIndex = 10;
            // 
            // btnEnqueue
            // 
            btnEnqueue.BackColor = Color.Chocolate;
            btnEnqueue.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnqueue.Location = new Point(30, 177);
            btnEnqueue.Name = "btnEnqueue";
            btnEnqueue.Size = new Size(174, 56);
            btnEnqueue.TabIndex = 11;
            btnEnqueue.Text = "Enqueue";
            btnEnqueue.UseVisualStyleBackColor = false;
            btnEnqueue.Click += btnEnqueue_Click;
            // 
            // btnDequeue
            // 
            btnDequeue.BackColor = Color.Chocolate;
            btnDequeue.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDequeue.Location = new Point(210, 177);
            btnDequeue.Name = "btnDequeue";
            btnDequeue.Size = new Size(174, 56);
            btnDequeue.TabIndex = 12;
            btnDequeue.Text = "Dequeue";
            btnDequeue.UseVisualStyleBackColor = false;
            btnDequeue.Click += btnDequeue_Click;
            // 
            // btnFront
            // 
            btnFront.BackColor = Color.Chocolate;
            btnFront.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFront.Location = new Point(413, 177);
            btnFront.Name = "btnFront";
            btnFront.Size = new Size(174, 56);
            btnFront.TabIndex = 13;
            btnFront.Text = "Front";
            btnFront.UseVisualStyleBackColor = false;
            btnFront.Click += btnFront_Click;
            // 
            // btnEmpthy
            // 
            btnEmpthy.BackColor = Color.Chocolate;
            btnEmpthy.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmpthy.Location = new Point(614, 177);
            btnEmpthy.Name = "btnEmpthy";
            btnEmpthy.Size = new Size(174, 56);
            btnEmpthy.TabIndex = 15;
            btnEmpthy.Text = "Is Empthy";
            btnEmpthy.UseVisualStyleBackColor = false;
            btnEmpthy.Click += btnEmpthy_Click;
            // 
            // lstCola
            // 
            lstCola.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstCola.FormattingEnabled = true;
            lstCola.Location = new Point(30, 349);
            lstCola.Name = "lstCola";
            lstCola.Size = new Size(354, 280);
            lstCola.TabIndex = 16;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(30, 284);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(97, 32);
            lblEstado.TabIndex = 17;
            lblEstado.Text = "Estado";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.Chocolate;
            btnVolver.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.Location = new Point(313, 664);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(174, 56);
            btnVolver.TabIndex = 18;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // lstEliminados
            // 
            lstEliminados.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstEliminados.FormattingEnabled = true;
            lstEliminados.Location = new Point(413, 349);
            lstEliminados.Name = "lstEliminados";
            lstEliminados.Size = new Size(375, 280);
            lstEliminados.TabIndex = 19;
            // 
            // lblEliminados
            // 
            lblEliminados.AutoSize = true;
            lblEliminados.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEliminados.Location = new Point(413, 284);
            lblEliminados.Name = "lblEliminados";
            lblEliminados.Size = new Size(150, 32);
            lblEliminados.TabIndex = 20;
            lblEliminados.Text = "Eliminados";
            // 
            // Colas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(800, 753);
            Controls.Add(lblEliminados);
            Controls.Add(lstEliminados);
            Controls.Add(btnVolver);
            Controls.Add(lblEstado);
            Controls.Add(lstCola);
            Controls.Add(btnEmpthy);
            Controls.Add(btnFront);
            Controls.Add(btnDequeue);
            Controls.Add(btnEnqueue);
            Controls.Add(txtElemento);
            Controls.Add(lblTitulo2);
            Controls.Add(lblTitulo);
            Name = "Colas";
            Text = "Colas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblTitulo2;
        private TextBox txtElemento;
        private Button btnEnqueue;
        private Button btnDequeue;
        private Button btnFront;
        private Button btnEmpthy;
        private ListBox lstCola;
        private Label lblEstado;
        private Button btnVolver;
        private ListBox lstEliminados;
        private Label lblEliminados;
    }
}