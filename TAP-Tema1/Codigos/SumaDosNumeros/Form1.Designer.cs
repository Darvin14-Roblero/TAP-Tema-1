namespace SumaDosNumeros
{
    partial class lblResultado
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
            label1 = new Label();
            label2 = new Label();
            tbNumero1 = new TextBox();
            tbNumero2 = new TextBox();
            button1 = new Button();
            lblMensaje = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(400, 152);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 0;
            label1.Text = "Numero 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(400, 264);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 1;
            label2.Text = "Numero 2";
            label2.Click += label2_Click;
            // 
            // tbNumero1
            // 
            tbNumero1.Location = new Point(481, 152);
            tbNumero1.Name = "tbNumero1";
            tbNumero1.Size = new Size(198, 27);
            tbNumero1.TabIndex = 2;
            // 
            // tbNumero2
            // 
            tbNumero2.Location = new Point(481, 264);
            tbNumero2.Name = "tbNumero2";
            tbNumero2.Size = new Size(198, 27);
            tbNumero2.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(490, 407);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 4;
            button1.Text = "Sumar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Location = new Point(509, 338);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(75, 20);
            lblMensaje.TabIndex = 5;
            lblMensaje.Text = "Resultado";
            // 
            // lblResultado
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(954, 545);
            Controls.Add(lblMensaje);
            Controls.Add(button1);
            Controls.Add(tbNumero2);
            Controls.Add(tbNumero1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "lblResultado";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tbNumero1;
        private TextBox tbNumero2;
        private Button button1;
        private Label lblMensaje;
    }
}
