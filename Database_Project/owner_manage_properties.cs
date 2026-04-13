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
    public partial class owner_manage_properties : Form
    {
        public owner_manage_properties()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            owner_dashboard od = new owner_dashboard();
            od.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            owner_manage_properties owner_Manage_Properties = new owner_manage_properties();
            owner_Manage_Properties.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Owner_manage_agent owner_Manage_Agent = new Owner_manage_agent();
            owner_Manage_Agent.Show();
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
            owner_dashboard od = new owner_dashboard();
            od.Show();
            this.Hide();

        }

        private void owner_manage_properties_Load(object sender, EventArgs e)
        {

        }
    }
}
