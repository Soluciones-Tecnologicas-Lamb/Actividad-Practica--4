namespace Multi_soluciones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void registroDePersonalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_Registro FRM = Form_Registro.unico_registro();
            FRM.MdiParent = this;
            FRM.Show();
            FRM.BringToFront();
        }

        private void conversorDeDivisasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_Divisas FRM = new Form_Divisas();
            FRM.MdiParent = this;
            FRM.Show();
            FRM.BringToFront();
        }

        private void serieFibonacciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_Fibonacci FRM = new Form_Fibonacci();
            FRM.MdiParent = this;
            FRM.Show();
            FRM.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Identity_building.Text = "© 2025 Soluciones Tecnológicas Lamb. Todos los derechos reservados.\r\n";

        }
    }
}
