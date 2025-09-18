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
    public partial class Form_Registro : Form
    {
        private static Form_Registro instancia = null;
        public static Form_Registro unico_registro()
        {
            if (instancia == null)
            {
                instancia = new Form_Registro();
                return instancia;
            }
            return instancia;

        }
        public Form_Registro()
        {
            InitializeComponent();

        }

        
    }
}
