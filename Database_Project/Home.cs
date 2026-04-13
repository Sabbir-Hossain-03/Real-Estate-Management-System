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
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click_2(object sender, EventArgs e)
        {

        }

        private void label2_Click_3(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Houses housesForm = new Houses();
            housesForm.Show();
            this.Hide();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            Apartments apartmentsForm = new Apartments();
            apartmentsForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            About aboutForm = new About();
            aboutForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            contact contactForm = new contact();
            contactForm.Show();
            this.Hide();
        }

        private void SignUp_Click(object sender, EventArgs e)
        {
            SignUp signUpForm = new SignUp();
            signUpForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Apartment_rent apartmentRentForm = new Apartment_rent();
            apartmentRentForm.Show();
            this.Hide();
        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            plots plotsForm = new plots();
            plotsForm.Show();
            this.Hide();
        }
    }
}
