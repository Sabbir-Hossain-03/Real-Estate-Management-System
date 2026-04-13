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
    public partial class client_browse_details : Form
    {
        public client_browse_details()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            client_profile cp=new client_profile();
            cp.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            client_dashboard cd=new client_dashboard();
            cd.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            client_transaction ct=new client_transaction();
            ct.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Home home=new Home();
            home.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            client_browse_house house=new client_browse_house();
            house.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            client_buy cb=new client_buy();
            cb.Show();
            this.Hide();
        }

        private void client_browse_details_Load(object sender, EventArgs e)
        {

        }
    }
}
