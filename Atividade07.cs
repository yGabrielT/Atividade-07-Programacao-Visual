using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade_07
{
    public partial class Atividade07 : Form
    {
        public Atividade07()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnExe01_Click(object sender, EventArgs e)
        {
            Exe1 exe1Form = new Exe1();
            exe1Form.ShowDialog();
        }

        private void btnExe02_Click(object sender, EventArgs e)
        {
			Exe2 exe2Form = new Exe2();
			exe2Form.ShowDialog();
		}
    }
}
