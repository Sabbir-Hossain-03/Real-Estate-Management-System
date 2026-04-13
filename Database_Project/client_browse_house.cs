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
    public partial class client_browse_house : Form
    {
        public client_browse_house()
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
            client_browse cb=new client_browse();
            cb.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            client_browse_details cbd=new client_browse_details();
            cbd.Show();
            this.Hide();
        }

        private void client_browse_house_Load(object sender, EventArgs e)
        {

        }
    }
}
