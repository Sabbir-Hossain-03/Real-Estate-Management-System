using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace Database_Project
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SignUp signUp = new SignUp();
            signUp.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string FullName = txtFullName.Text;
            string Email = txtEmail.Text;
            string Password = txtPassword.Text;
            string address = txtAddress.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string Phone = txtPhoneNumber.Text;

            if (Password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            try
            {
                using (OracleConnection con = new OracleConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString))
                {
                    con.Open();
                    string query = "INSERT INTO client (CLIENT_NAME,PHONE,EMAIL, PASSWORD, PREFERRED_LOCATION) VALUES (:FullName,:Phone, :Email, :Password, :Address)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;
                        // Using the explicit .Value syntax you requested
                        cmd.Parameters.Add("FullName", OracleDbType.Varchar2).Value = FullName;
                        cmd.Parameters.Add("Email", OracleDbType.Varchar2).Value = Email;
                        cmd.Parameters.Add("Password", OracleDbType.Varchar2).Value = Password;
                        cmd.Parameters.Add("Address", OracleDbType.Varchar2).Value = address;
                        cmd.Parameters.Add("Phone", OracleDbType.Varchar2).Value = Phone;

                        int rowsInserted = cmd.ExecuteNonQuery();

                        if (rowsInserted > 0)
                        {
                            MessageBox.Show("Sign Up Successful!");

  
                            Login login = new Login();
                            login.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Sign Up Failed. Please try again.");
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("General Error: " + ex.Message);
            }
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }
    }
}