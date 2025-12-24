using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectDemo
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void LoginButton_LoginPage_Click(object sender, EventArgs e)
        {
           /* if(UserIDTextBox_LoginPage.Text== "admin" && UserPasswordTextBox_LoginPage.Text=="admin")
            {
                HomePage h = new HomePage();
                h.Show();
                this.Hide();
            }
            else { MessageBox.Show("Wrong input !!!\n try again"); }*/
        }

        

        private void ExitButton_LoginPage_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ClearButton_LoginPage_Click(object sender, EventArgs e)
        {
            UserIDTextBox_LoginPage.Clear();
            UserPasswordTextBox_LoginPage.Clear();
            UserIDTextBox_LoginPage.Focus();
        }

        private void UserIDTextBox_LoginPage_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
