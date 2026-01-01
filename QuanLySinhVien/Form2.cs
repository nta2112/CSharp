using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=LAPTOP-CGFNOES8;Initial Catalog=HocC;Integrated Security=True");

            conn.Open();
            string s = "Select * from SinhVien ";
            if (radioButton1.Checked)
            {
                s += "where MaSV = " + textBox1.Text;

            }
            else if (radioButton2.Checked)
            {
                s += "where HoTen like N'%" + textBox1.Text + "%'";
            }
            else if (radioButton3.Checked)
            {

            }
            SqlDataAdapter adapter = new SqlDataAdapter(s,conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;

           
            conn.Close();
        }
    }
}
