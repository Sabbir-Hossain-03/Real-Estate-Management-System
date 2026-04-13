using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Database_Project
{
    public partial class client_profile : Form
    {
        public client_profile()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void client_profile_Load(object sender, EventArgs e)
        {
            // Load the data into the grid as soon as the form opens
            LoadClientDataGrid();

            // Ensure fields are locked (Not editable) when the app starts
            SetFieldsEditable(false);
        }

        // --- NEW HELPER METHOD: Locks or Unlocks the text boxes ---
        private void SetFieldsEditable(bool isEditable)
        {
            // If isEditable is true, ReadOnly is false. 
            // If isEditable is false, ReadOnly is true.
            txtName.ReadOnly = !isEditable;
            txtEmail.ReadOnly = !isEditable;
            txtPhone.ReadOnly = !isEditable;
            txtAddress.ReadOnly = !isEditable;

            // Optional: Change background color to indicate status
            Color backColor = isEditable ? Color.White : Color.LightGray;
            txtName.BackColor = backColor;
            txtEmail.BackColor = backColor;
            txtPhone.BackColor = backColor;
            txtAddress.BackColor = backColor;
        }

        private void LoadClientDataGrid()
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

                using (OracleConnection con = new OracleConnection(connString))
                {
                    con.Open();

                    // Query with Aliases
                    string query = "SELECT CLIENT_NAME AS \"Your Name\", " +
                        "PREFERRED_LOCATION AS \"Location\", EMAIL, PHONE FROM client WHERE CLIENT_ID = :userId";

                    using (OracleDataAdapter sda = new OracleDataAdapter(query, con))
                    {
                        sda.SelectCommand.Parameters.Add("userId", UserSession.UserId);

                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        // 1. Show result in DataGridView


                        // 2. Fill the TextBoxes
                        if (dt.Rows.Count > 0)
                        {
                            DataRow row = dt.Rows[0];
                            txtName.Text = row["Your Name"].ToString();
                            txtAddress.Text = row["Location"].ToString();
                            txtEmail.Text = row["EMAIL"].ToString();
                            txtPhone.Text = row["PHONE"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile: " + ex.Message);
            }
        }

        // --- NAVIGATION BUTTONS (Unchanged) ---
        private void button1_Click(object sender, EventArgs e)
        {
            client_dashboard cd = new client_dashboard();
            cd.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            client_browse cb = new client_browse();
            cb.Show();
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

        private void button7_Click(object sender, EventArgs e)
        {
            client_dashboard cb = new client_dashboard();
            cb.Show();
            this.Hide();
        }

        // Unused events
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void client_profile_Load_1(object sender, EventArgs e)
        {
            LoadClientDataGrid();
            SetFieldsEditable(false); // Make sure they are locked here too
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
        }

        // --- UPDATED LOGIC HERE ---
        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            // LOGIC STEP 1: If fields are currently LOCKED (ReadOnly), simply unlock them and return.
            if (txtName.ReadOnly == true)
            {
                SetFieldsEditable(true); // Unlock fields

                // Change the button text to "Save" so user knows next click will save
                // We cast sender to Button so we don't need to know the button's variable name
                Button btn = (Button)sender;
                btn.Text = "Save";

                MessageBox.Show("Edit mode enabled. Change your details and click 'Save'.");
                return; // Stop here. Do not run the SQL Update yet.
            }

            // LOGIC STEP 2: If fields are UNLOCKED, it means user is clicking "Save". Run SQL.

            // Check if boxes are empty
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Name and Email cannot be empty.");
                return;
            }

            try
            {
                string connString = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

                using (OracleConnection con = new OracleConnection(connString))
                {
                    con.Open();

                    // The UPDATE Query
                    string query = @"UPDATE client 
                                     SET CLIENT_NAME = :Name, 
                                         PHONE = :Phone, 
                                         EMAIL = :Email, 
                                         PREFERRED_LOCATION = :Location 
                                     WHERE CLIENT_ID = :UserId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        // Bind values from the TextBoxes
                        cmd.Parameters.Add("Name", OracleDbType.Varchar2).Value = txtName.Text;
                        cmd.Parameters.Add("Phone", OracleDbType.Varchar2).Value = txtPhone.Text;
                        cmd.Parameters.Add("Email", OracleDbType.Varchar2).Value = txtEmail.Text;
                        cmd.Parameters.Add("Location", OracleDbType.Varchar2).Value = txtAddress.Text;

                        // Bind the User ID so we know who to update
                        cmd.Parameters.Add("UserId", OracleDbType.Int32).Value = UserSession.UserId;

                        int rowsUpdated = cmd.ExecuteNonQuery();

                        if (rowsUpdated > 0)
                        {
                            MessageBox.Show("Profile Updated Successfully!");

                            // Refresh the grid to show new data
                            LoadClientDataGrid();

                            // LOGIC STEP 3: Lock the fields again and change button back to "Update"
                            SetFieldsEditable(false);
                            Button btn = (Button)sender;
                            btn.Text = "Update";
                        }
                        else
                        {
                            MessageBox.Show("Update Failed. Error finding user.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating profile: " + ex.Message);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}