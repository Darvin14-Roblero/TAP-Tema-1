namespace OperacionesAritmeticas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SumaForm sumaForm = new SumaForm();
            sumaForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RestaForm restaForm = new RestaForm();
            restaForm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ProductoForm productoForm = new ProductoForm();
            productoForm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CocienteForm cocienteForm = new CocienteForm();
            cocienteForm.ShowDialog();
        }
    }
}
