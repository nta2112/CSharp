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
using System.Collections;

namespace K22324_04
{
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=LAPTOP-SG0PICQ3\\SQLEXPRESS;Initial Catalog=bt;Integrated Security=True;Encrypt=False";
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "64TTNT2")
            {
                dataGridView1.Columns.Clear();
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();
                string query = "Select masv as 'Mã SV', name as 'Họ Tên', lop as 'Lớp' from sinhvien where lop = N'64TTNT2'";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable tb = new DataTable();
                adapter.Fill(tb);
                dataGridView1.DataSource = tb;
                conn.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string msv = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            dataGridView2.Columns.Clear();
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = "Select masv as 'Mã SV', monhoc as 'Môn học' , hs1 as 'Điểm HS1', hs2 as 'Điểm HS2', thi as 'Điểm Thi', thilai as 'Điểm Thi lại' from monhoc where masv = '"+msv+"'";
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable tb = new DataTable();
            adapter.Fill(tb);
            dataGridView2.DataSource = tb;
            conn.Close();

        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView2.Rows[e.RowIndex].Cells[0].Value.ToString();
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            textBox2.Text = dataGridView2.Rows[e.RowIndex].Cells[1].Value.ToString();
            textBox4.Text = dataGridView2.Rows[e.RowIndex].Cells[2].Value.ToString();
            textBox6.Text = dataGridView2.Rows[e.RowIndex].Cells[3].Value.ToString();
            textBox5.Text = dataGridView2.Rows[e.RowIndex].Cells[4].Value.ToString();
            textBox7.Text = dataGridView2.Rows[e.RowIndex].Cells[5].Value.ToString();

        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            //string query = "Insert into monhoc values('"+textBox1.Text+"','"+textBox2.Text+"','"+textBox4.Text+"','"+textBox6.Text+"','"te"')";
            //SqlCommand cmd = new SqlCommand(query, conn);
            //cmd.ExecuteNonQuery();
            //conn.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
            //Application.Exit();
        }
    }
}
