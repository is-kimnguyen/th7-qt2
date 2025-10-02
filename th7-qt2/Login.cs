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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usernameValue = tbUsername.Text;
            string fullNameValue = tbFullName.Text;
            string passwordValue = tbPassword.Text;
            MessageBox.Show("Đăng nhập thành công với. \n Username: " + fullNameValue + "\n Password: " + passwordValue);
            lbLogin.Text = "Xin chào "+ fullNameValue;

            frmMain frmMain = new frmMain(fullNameValue);
            frmMain.ShowDialog();
            this.Hide();
        }
    }
}
