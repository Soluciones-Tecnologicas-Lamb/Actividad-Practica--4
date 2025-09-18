using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Multi_soluciones
{
    public partial class Form_Fibonacci : Form
    {
        private static Form_Fibonacci instancia = null;
        public static Form_Fibonacci unico_Fibonacci()
        {
            if (instancia == null)
            {
                instancia = new Form_Fibonacci();
                return instancia;
            }
            return instancia;

        }
        public Form_Fibonacci()
        {
            InitializeComponent();
        }
    }
}
