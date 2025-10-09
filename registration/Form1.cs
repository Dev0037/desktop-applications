using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace registration
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void cuiButton1_Click(object sender, EventArgs e)
        {

        }


        private void login()
        {
            string id = txtusername.Text;
            string pass = txtpassword.Text;

            if (id == "admin" && pass == "123456")
            {
                Form2 f = new Form2();
                f.Show();
                this.Hide();
            }
            else
            {

                MessageBox.Show("Wrong username or password entered");
            }
        }

        private void reset()
        {
            txtusername.Text = "";
            txtpassword.Text = "";
        }


        private void btnlogion_Click(object sender, EventArgs e)
        {
            login();

        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {
        
            if (e.KeyChar ==(char)Keys.Enter)
            {
                login();
            }

            if (e.KeyChar == (char)Keys.Escape)
            {
                reset();

            }


        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
