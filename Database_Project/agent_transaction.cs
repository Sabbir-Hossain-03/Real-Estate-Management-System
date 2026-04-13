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
    public partial class agent_transaction : Form
    {
        public agent_transaction()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Agent_dashboard ad=new Agent_dashboard();
            ad.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Agent_dashboard ad=new Agent_dashboard();
            ad.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            agent_transaction at=new agent_transaction();
            at.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Agent_payment ap=new Agent_payment();
            ap.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Home home=new Home();
            home.Show();
            this.Hide();
        }

        private void agent_transaction_Load(object sender, EventArgs e)
        {

        }
    }
}
