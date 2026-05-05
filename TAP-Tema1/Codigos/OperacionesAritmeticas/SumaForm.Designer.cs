namespace OperacionesAritmeticas
{
    partial class SumaForm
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
            label1 = new Label();
            label2 = new Label();
            tbNumero1 = new TextBox();
            tbNumero2 = new TextBox();
            lblResultado = new Label();
            Resultado = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(182, 91);
            label1.Name = "label1";
            label1.Size = new Size(143, 20);
            label1.TabIndex = 0;
            label1.Text = "Ingrese el Numero 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(182, 157);
            label2.Name = "label2";
            label2.Size = new Size(143, 20);
            label2.TabIndex = 1;
            label2.Text = "Ingrese el Numero 2";
            // 
            // tbNumero1
            // 
            tbNumero1.Location = new Point(331, 91);
            tbNumero1.Name = "tbNumero1";
            tbNumero1.Size = new Size(125, 27);
            tbNumero1.TabIndex = 2;
            // 
            // tbNumero2
            // 
            tbNumero2.Location = new Point(331, 157);
            tbNumero2.Name = "tbNumero2";
            tbNumero2.Size = new Size(125, 27);
            tbNumero2.TabIndex = 3;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(331, 244);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(75, 20);
            lblResultado.TabIndex = 4;
            lblResultado.Text = "Resultado";
            // 
            // Resultado
            // 
            Resultado.Location = new Point(331, 317);
            Resultado.Name = "Resultado";
            Resultado.Size = new Size(94, 29);
            Resultado.TabIndex = 5;
            Resultado.Text = "Sumar";
            Resultado.UseVisualStyleBackColor = true;
            Resultado.Click += button1_Click;
            // 
            // SumaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Resultado);
            Controls.Add(lblResultado);
            Controls.Add(tbNumero2);
            Controls.Add(tbNumero1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "SumaForm";
            Text = "SumaForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tbNumero1;
        private TextBox tbNumero2;
        private Label lblResultado;
        private Button Resultado;
    }
}