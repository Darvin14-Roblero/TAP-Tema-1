using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OperacionesAritmeticas
{
    public partial class ProductoForm : Form
    {
        public ProductoForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int numero1 = tbNumero1.Text != "" ? int.Parse(tbNumero1.Text) : 0;
            int numero2 = tbNumero2.Text != "" ? int.Parse(tbNumero2.Text) : 0;
            int resultado = numero1 * numero2;
            lblResultado.Text = "el producto de " + numero1 + " y " + numero2 + " es " + resultado.ToString();
        }
    }
}
