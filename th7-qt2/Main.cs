using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace th7_qt2
{
    public partial class frmMain : Form
    {
        private string FullName = "";
        public frmMain(string fullName)
        {
            InitializeComponent();
            FullName = fullName;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lbHelloUser.Text = FullName;
        }
    }
}
