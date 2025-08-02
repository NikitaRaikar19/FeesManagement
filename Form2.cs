using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FeesManagement
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text=="admin" && textBox2.Text=="admin")
            {
                Form1 form=new Form1();
                //form.MdiParent = this;
                form.WindowState = FormWindowState.Maximized;
                form.Show();
            }
            else
            {
                MessageBox.Show("Invalid Credentials");
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
            WindowState = FormWindowState.Maximized;
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "student" && textBox2.Text == "student")
            {
                Form3 form = new Form3();
                //form.MdiParent = this;
                form.WindowState = FormWindowState.Maximized;
                form.Show();
            }
            else
            {
                MessageBox.Show("Invalid Credentials");
            }
        }

        private void Form2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
