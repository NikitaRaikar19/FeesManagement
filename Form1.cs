using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace FeesManagement
{
    public partial class Form1 : Form

    {
      

        
        SqlConnection connection = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FeeDB;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();
        }
        

        

        private void button4_Click(object sender, EventArgs e)
        {
            if (name.Text == "" || fname.Text == "" || gender.Text == "" || class1.Text == "" || rollno.Text == "" || admssnfee.Text == "" || feemonth.Text == "" || fine.Text == "" || prevbal.Text == "" || totalfee.Text == "" || payed.Text == "" || datetime.Text == "" || balance.Text == "")
            {
                MessageBox.Show("Please Fill all fields");
            }
            else
            {
                connection.Open();
                SqlCommand cmd = connection.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "insert into [FeeTable] (AdmissionNo, Name, FName, Gender, Class, RollNo, AdmissionFee, MonthlyFee, FeeMonth, Fine, PrevBalance, TotalFee, TotalPayed, PaymentDate, Balance) values ('" + admssn.Text + "','" + name.Text + "','" + fname.Text + "','" + gender.Text + "','" + class1.Text + "','" + rollno.Text + "','" + admssnfee.Text + "','" + feemonth.Text + "','" + feemonth.Text + "','" + fine.Text + "','" + prevbal.Text + "','" + totalfee.Text + "','" + payed.Text + "','" + datetime.Text + "','" + balance.Text + "')";
                cmd.ExecuteNonQuery();
                connection.Close();
                MessageBox.Show("Data inserted Successfully");

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(admssnfee.Text)&&!string.IsNullOrEmpty(feemonth.Text)&& !string.IsNullOrEmpty(fine.Text)&& !string.IsNullOrEmpty(prevbal.Text) )
            {
                int t1 = Convert.ToInt32(admssnfee.Text);
                int t2 = Convert.ToInt32(fine.Text);
                int t3 = Convert.ToInt32(prevbal.Text);
                

                int total = t1 + t2 + t3;
                totalfee.Text = Convert.ToString(total);

                int p1 = Convert.ToInt32(payed.Text);
                int pay = total - p1;
                balance.Text = Convert.ToString(pay);


                //totalfee.Text = (Convert.ToDouble(admssnfee.Text) )+ (Convert.ToDouble(fine.Text) )+ (Convert.ToDouble(balance.Text)).ToString();
                //totalfee.Text=(Convert.ToInt32(admssnfee.Text) + Convert.ToInt32(fine.Text)+ Convert.ToInt32(balance.Text)).ToString();
                //balance.Text = (Convert.ToInt32(totalfee.Text) - (Convert.ToInt32(payed.Text))).ToString();

            }
        }

        public void display()
        {
            connection.Open();
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from FeeTable";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            dta.Fill(dt);
            dataGridView1.DataSource = dt;
            connection.Close();

        }
        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            connection.Open();
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText= "select * from FeeTable where AdmissionNo='" + search.Text+"'";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            connection.Close();


        }

        private void button7_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            display();
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            admssn.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            name.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            fname.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            gender.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
            class1.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
            rollno.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
            admssnfee.Text = dataGridView1.SelectedRows[0].Cells[6].Value.ToString();
            mfee.Text = dataGridView1.SelectedRows[0].Cells[7].Value.ToString();
            feemonth.Text = dataGridView1.SelectedRows[0].Cells[8].Value.ToString();
            fine.Text = dataGridView1.SelectedRows[0].Cells[9].Value.ToString();
            prevbal.Text = dataGridView1.SelectedRows[0].Cells[10].Value.ToString();
            totalfee.Text = dataGridView1.SelectedRows[0].Cells[11].Value.ToString();
            payed.Text = dataGridView1.SelectedRows[0].Cells[12].Value.ToString();
            datetime.Text = dataGridView1.SelectedRows[0].Cells[13].Value.ToString();
            balance.Text = dataGridView1.SelectedRows[0].Cells[14].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from [FeeTable] where AdmissionNo = '" + search.Text +"' "  ;
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Data deleted Successfully");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.BackColor = System.Drawing.Color.Transparent;
            label2.BackColor = System.Drawing.Color.Transparent;
            label3.BackColor = System.Drawing.Color.Transparent;
            label4.BackColor = System.Drawing.Color.Transparent;
            label5.BackColor = System.Drawing.Color.Transparent;
            label6.BackColor = System.Drawing.Color.Transparent;
            label7.BackColor = System.Drawing.Color.Transparent;
            label8.BackColor = System.Drawing.Color.Transparent;
            label9.BackColor = System.Drawing.Color.Transparent;
            label10.BackColor = System.Drawing.Color.Transparent;
            label11.BackColor = System.Drawing.Color.Transparent;
            label12.BackColor = System.Drawing.Color.Transparent;
            label13.BackColor = System.Drawing.Color.Transparent;
            label14.BackColor = System.Drawing.Color.Transparent;
            label15.BackColor = System.Drawing.Color.Transparent;
            label16.BackColor = System.Drawing.Color.Transparent;
            label17.BackColor = System.Drawing.Color.Transparent;
            label18.BackColor = System.Drawing.Color.Transparent;
            label19.BackColor = System.Drawing.Color.Transparent;
            label20.BackColor = System.Drawing.Color.Transparent;
            label21.BackColor = System.Drawing.Color.Transparent;
            label22.BackColor = System.Drawing.Color.Transparent;
            label23.BackColor = System.Drawing.Color.Transparent;
            label24.BackColor = System.Drawing.Color.Transparent;
            label25.BackColor = System.Drawing.Color.Transparent;
            label26.BackColor = System.Drawing.Color.Transparent;
            label27.BackColor = System.Drawing.Color.Transparent;
            label28.BackColor = System.Drawing.Color.Transparent;
            label29.BackColor = System.Drawing.Color.Transparent;


        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        //private void button8_Click(object sender, EventArgs e)
        //{
        //    admssn.Text = "";
        //    name.Text = "";
        //    fname.Text = "";
        //    gender.Text = "";
        //    class1.Text = "";
        //    rollno.Text = "";
        //    admssnfee.Text = "";
        //    mfee.Text = "";
        //    feemonth.Text = "";
        //    fine.Text = "";
        //    prevbal.Text = "";
        //    totalfee.Text = "";
        //    payed.Text = "";
        //    datetime.CustomFormat = "";
        //    balance.Text = "";
        //}

       

        //private void name_TextChanged(object sender, EventArgs e)
        //{

        //    if (!System.Text.RegularExpressions.Regex.IsMatch(name.Text, "^[a-zA-Z]+$"))
        //    {
        //        MessageBox.Show("Enter Valid Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        //name.Text.Remove(name.Text.Length);
        //        name.Clear();
        //        name.Focus();
        //    }

        //}

        //private void fname_TextChanged(object sender, EventArgs e)
        //{
        //    if (!System.Text.RegularExpressions.Regex.IsMatch(name.Text, "^[a-zA-Z]+$"))
        //    {
        //        MessageBox.Show("Enter Valid Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        //name.Text.Remove(name.Text.Length);
        //        name.Clear();
        //        name.Focus();
        //    }
        //}

        private void admssn_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(admssn.Text, "^[0-9]+$"))
            {
                MessageBox.Show("Enter Valid Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //name.Text.Remove(name.Text.Length);
                admssn.Clear();
                admssn.Focus();
            }
        }

        private void rollno_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(rollno.Text, "^[0-9]+$"))
            {
                MessageBox.Show("Enter Valid Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //name.Text.Remove(name.Text.Length);
                rollno.Clear();
                rollno.Focus();
            }
        }

        private void admssnfee_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(admssnfee.Text, "^[0-9]+$"))
            {
                MessageBox.Show("Enter Valid Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //name.Text.Remove(name.Text.Length);
                admssnfee.Clear();
                admssnfee.Focus();
            }
        }

        private void mfee_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(mfee.Text, "^[0-9]+$"))
            {
                MessageBox.Show("Enter Valid Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //name.Text.Remove(name.Text.Length);
                mfee.Clear();
                mfee.Focus();
            }
        }

        private void feemonth_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(feemonth.Text, "^[0-9]+$"))
            {
                MessageBox.Show("Enter Valid Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //fee.Text.Remove(name.Text.Length);
                feemonth.Clear();
                feemonth.Focus();
            }
        }

        private void fine_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(fine.Text, "^[0-9]+$"))
            {
                MessageBox.Show("Enter Valid Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //name.Text.Remove(name.Text.Length);
                fine.Clear();
                fine.Focus();
            }
        }

        private void prevbal_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(prevbal.Text, "^[0-9]+$"))
            {
                MessageBox.Show("Enter Valid Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //name.Text.Remove(name.Text.Length);
                prevbal.Clear();
                prevbal.Focus();
            }
        }

        private void payed_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(payed.Text, "^[0-9]+$"))
            {
                MessageBox.Show("Enter Valid Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //name.Text.Remove(name.Text.Length);
                payed.Clear();
                payed.Focus();
            }
        }

        private void name_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(name.Text, "^[a-zA-Z]+$"))
            {
                MessageBox.Show("Enter Valid Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //name.Text.Remove(name.Text.Length);
                name.Clear();
                name.Focus();
            }
        }

        private void fname_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(fname.Text, "^[a-zA-Z]+$"))
            {
                MessageBox.Show("Enter Valid Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //name.Text.Remove(name.Text.Length);
                fname.Clear();
                fname.Focus();
            }
        }
    }
}
