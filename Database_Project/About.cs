using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Database_Project
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Home home=new Home();
            home.Show();
            this.Hide();
        }

        private void Login_Click(object sender, EventArgs e)
        {
            Login login=new Login();
            login.Show();
            this.Hide();
        }

        private void SignUp_Click(object sender, EventArgs e)
        {
            SignUp signUp=new SignUp();
            signUp.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            contact contact=new contact();
            contact.Show();
            this.Hide();
        }

        private void About_Load(object sender, EventArgs e)
        {

        }
    }
}
