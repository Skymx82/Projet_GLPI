using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetMathevonGuyot
{
    public partial class ResponsableForm : Form
    {
        private int idUtilisateur;
        public ResponsableForm(int id)
        {
            InitializeComponent();
            idUtilisateur = id;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
