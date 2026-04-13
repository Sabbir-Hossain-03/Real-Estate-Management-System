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
    public partial class Apartment_rent : Form
    {
        public Apartment_rent()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Apartments apartments = new Apartments();
            apartments.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Home home= new Home();
            home.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Login login= new Login();
            login.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SignUp signUp= new SignUp();
            signUp.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            detailed_apartment da=new detailed_apartment();
            da.Show();
            this.Hide();
        }

        private void Apartment_rent_Load(object sender, EventArgs e)
        {

        }
    }
}
