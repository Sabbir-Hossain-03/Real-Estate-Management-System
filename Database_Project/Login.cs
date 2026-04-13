using Oracle.ManagedDataAccess.Client; // Required for Oracle Connection
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration; // Required for ConfigurationManager
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Database_Project
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void Login_Load(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SignUp signup = new SignUp();
            signup.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SignUp signup = new SignUp();
            signup.Show();
            this.Hide();
        }


        private void button3_Click(object sender, EventArgs e)
        {

            string email = txtEmail.Text;
            string password = txtPassword.Text;

            try
            {

                string connString = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

                using (OracleConnection con = new OracleConnection(connString))
                {
                    con.Open();

                    // Query selects * so we can get CLIENT_ID from the results
                    string query = "SELECT * FROM CLIENT WHERE EMAIL = :Email AND PASSWORD = :Password";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add("Email", OracleDbType.Varchar2).Value = email;
                        cmd.Parameters.Add("Password", OracleDbType.Varchar2).Value = password;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // --- NEW LOGIC ADDED HERE ---
                                // Retrieve the CLIENT_ID from the database row and save it to the session
                                // Ensure the column name matches your database exactly (e.g., CLIENT_ID)
                                UserSession.UserId = Convert.ToInt32(reader["CLIENT_ID"]);
                                // ----------------------------

                                MessageBox.Show("Login Successful!");

                                client_browse client_Browse = new client_browse();
                                client_Browse.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid Email or Password.");
                            }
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
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}