namespace SumaDosNumeros
{
    public partial class lblResultado : Form
    {
        public lblResultado()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int numero1=tbNumero1.Text != "" ? int.Parse(tbNumero1.Text) : 0;
            int numero2 = tbNumero2.Text != "" ? int.Parse(tbNumero2.Text) : 0;
            int resultado = numero1 + numero2;
            lblMensaje.Text ="la suma de " + numero1 + " y " + numero2 + " es " + resultado.ToString();
        }
    }
}
