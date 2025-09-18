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
    public partial class Form_Divisas : Form
    {
        private static Form_Divisas instancia = null;
        public static Form_Divisas unico_Divisas()
        {
            if (instancia == null)
            {
                instancia = new Form_Divisas();
                return instancia;
            }
            return instancia;

        }
        public Form_Divisas()
        {
            InitializeComponent();
        }
    }
}
