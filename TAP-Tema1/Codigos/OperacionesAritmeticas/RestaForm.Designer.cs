namespace OperacionesAritmeticas
{
    partial class RestaForm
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
            Resultado = new Button();
            label1 = new Label();
            label2 = new Label();
            lblResultado = new Label();
            tbNumero1 = new TextBox();
            tbNumero2 = new TextBox();
            SuspendLayout();
            // 
            // Resultado
            // 
            Resultado.Location = new Point(314, 318);
            Resultado.Name = "Resultado";
            Resultado.Size = new Size(94, 29);
            Resultado.TabIndex = 0;
            Resultado.Text = "Restar";
            Resultado.UseVisualStyleBackColor = true;
            Resultado.Click += Resultado_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(149, 66);
            label1.Name = "label1";
            label1.Size = new Size(143, 20);
            label1.TabIndex = 1;
            label1.Text = "Ingrese el Numero 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(149, 120);
            label2.Name = "label2";
            label2.Size = new Size(143, 20);
            label2.TabIndex = 2;
            label2.Text = "Ingrese el Numero 2";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(298, 235);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(75, 20);
            lblResultado.TabIndex = 3;
            lblResultado.Text = "Resultado";
            // 
            // tbNumero1
            // 
            tbNumero1.Location = new Point(298, 66);
            tbNumero1.Name = "tbNumero1";
            tbNumero1.Size = new Size(125, 27);
            tbNumero1.TabIndex = 4;
            // 
            // tbNumero2
            // 
            tbNumero2.Location = new Point(298, 117);
            tbNumero2.Name = "tbNumero2";
            tbNumero2.Size = new Size(125, 27);
            tbNumero2.TabIndex = 5;
            // 
            // RestaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tbNumero2);
            Controls.Add(tbNumero1);
            Controls.Add(lblResultado);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Resultado);
            Name = "RestaForm";
            Text = "RestaForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Resultado;
        private Label label1;
        private Label label2;
        private Label lblResultado;
        private TextBox tbNumero1;
        private TextBox tbNumero2;
    }
}