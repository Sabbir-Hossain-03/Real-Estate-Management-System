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
    public partial class owner_profile : Form
    {
        public owner_profile()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            owner_dashboard od = new owner_dashboard();
            od.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            owner_manage_properties omp = new owner_manage_properties();
            omp.Show();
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

        private void owner_profile_Load(object sender, EventArgs e)
        {

        }
    }
}
