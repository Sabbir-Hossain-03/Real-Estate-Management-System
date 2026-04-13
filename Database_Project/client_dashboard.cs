using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// 1. ADD THESE TWO NAMESPACES
using System.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace Database_Project
{
    public partial class client_dashboard : Form
    {
        public client_dashboard()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // 2. CREATE A METHOD TO FETCH DATA
        private void LoadDashboardData()
        {
            try
            {

                string connString = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

                using (OracleConnection con = new OracleConnection(connString))
                {
                    con.Open();


                    string query = @"SELECT c.client_name, 
                                            p.property_id, 
                                            p.prop_type
                                     FROM client c
                                     JOIN transaction_realestate t ON c.client_id = t.client_id
                                     JOIN property p ON t.property_id = p.property_id
                                     WHERE c.client_id = :currentUserId";

                    using (OracleDataAdapter sda = new OracleDataAdapter(query, con))
                    {
                        // --- NEW LOGIC: Bind the User ID from the Session ---
                        // We use SelectCommand.Parameters because it's a DataAdapter
                        sda.SelectCommand.Parameters.Add("currentUserId", UserSession.UserId);
                        // ---------------------------------------------------

                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        // Bind the DataTable to the DataGridView
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        // 3. CALL THE METHOD WHEN THE FORM LOADS
        private void client_dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        // OPTIONAL: Call it here if button1 is a "Refresh" button
        private void button1_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        // --- Standard Navigation Buttons (No changes needed below) ---

        private void button7_Click(object sender, EventArgs e)
        {
            client_browse cb = new client_browse();
            cb.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            client_profile cp = new client_profile();
            cp.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            client_transaction ct = new client_transaction();
            ct.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}