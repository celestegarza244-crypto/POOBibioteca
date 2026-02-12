namespace POOBibioteca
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
            lblAutor = new Label();
            txtTitulo = new TextBox();
            txtAutor = new TextBox();
            btnAgregarLibro = new Button();
            btnPrestar = new Button();
            lblMensaje = new Label();
            label1 = new Label();
            listBox1 = new ListBox();
            bntDevolver = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(29, 116);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(47, 20);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Titulo";
            // 
            // lblAutor
            // 
            lblAutor.AutoSize = true;
            lblAutor.Location = new Point(29, 152);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(46, 20);
            lblAutor.TabIndex = 1;
            lblAutor.Text = "Autor";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(82, 116);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(202, 27);
            txtTitulo.TabIndex = 2;
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(82, 152);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(202, 27);
            txtAutor.TabIndex = 3;
            // 
            // btnAgregarLibro
            // 
            btnAgregarLibro.BackColor = SystemColors.ActiveCaption;
            btnAgregarLibro.Location = new Point(82, 222);
            btnAgregarLibro.Name = "btnAgregarLibro";
            btnAgregarLibro.Size = new Size(119, 29);
            btnAgregarLibro.TabIndex = 4;
            btnAgregarLibro.Text = "Agregar Libro";
            btnAgregarLibro.UseVisualStyleBackColor = false;
            btnAgregarLibro.Click += btnAgregarLibro_Click;
            // 
            // btnPrestar
            // 
            btnPrestar.BackColor = SystemColors.ActiveCaption;
            btnPrestar.Location = new Point(455, 308);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(143, 29);
            btnPrestar.TabIndex = 5;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = false;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Location = new Point(29, 334);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(209, 20);
            lblMensaje.TabIndex = 7;
            lblMensaje.Text = "\"Bienvenidos a la biblioteca...\"";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(94, 9);
            label1.Name = "label1";
            label1.Size = new Size(664, 81);
            label1.TabIndex = 8;
            label1.Text = "BIBLIOTECA DE CELESTE";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(324, 105);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(464, 184);
            listBox1.TabIndex = 9;
            // 
            // bntDevolver
            // 
            bntDevolver.BackColor = SystemColors.ActiveCaption;
            bntDevolver.Location = new Point(459, 356);
            bntDevolver.Name = "bntDevolver";
            bntDevolver.Size = new Size(136, 28);
            bntDevolver.TabIndex = 10;
            bntDevolver.Text = "Devolver";
            bntDevolver.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bntDevolver);
            Controls.Add(listBox1);
            Controls.Add(label1);
            Controls.Add(lblMensaje);
            Controls.Add(btnPrestar);
            Controls.Add(btnAgregarLibro);
            Controls.Add(txtAutor);
            Controls.Add(txtTitulo);
            Controls.Add(lblAutor);
            Controls.Add(lblTitulo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblAutor;
        private TextBox txtTitulo;
        private TextBox txtAutor;
        private Button btnAgregarLibro;
        private Button btnPrestar;
        private Label lblMensaje;
        private Label label1;
        private ListBox listBox1;
        private Button bntDevolver;
    }
}
