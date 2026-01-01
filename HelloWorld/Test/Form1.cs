using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SqlClient;

using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bCfg_Click(object sender, EventArgs e)
        {
            string gender = " ";
            if (radioNam.Checked)
            {
                gender = "Nam";
            }
            else if (radioNu.Checked)
            {
                gender = "Nữ";
            }
            string masv = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            //string query = "update SinhVien set HoTen = N'" + txtHoTen.Text + "' where MaSV = " + masv + "";
            string query = "update SinhVien set MaSV = "+ txtMa.Text+ ", HoTen = N'" +txtHoTen.Text + "', NgaySinh = N'" 
                + dateTimePicker1.Text + "', NoiSinh = N'" + textBox2.Text + "', GioiTinh = N'"+gender+"'  where MaSV = " + masv + "";

            SqlConnection conn = new SqlConnection("Data source =LAPTOP-CGFNOES8;Initial Catalog=HocC;Integrated Security=True");
            conn.Open();

            SqlCommand update = new SqlCommand(query, conn);
            int row = update.ExecuteNonQuery();
            if (row > 0)
            {
                MessageBox.Show("Cập nhật thành công");
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên với mã số này");
            }

            string select = "Select * from SinhVien ";
            SqlDataAdapter adt = new SqlDataAdapter(select, conn);
            DataTable dt = new DataTable();
            adt.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();

        }
        //public int indexselected = -1;
        //private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    txtMa.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
        //    txtHoTen.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
        //    dateTimePicker1.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
        //    if (dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString() == "Nam")
        //    {
        //        radioNam.Checked = true;
        //    }
        //    else
        //    {
        //        radioNu.Checked = true;
        //    }

        //    textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
        //    indexselected = e.RowIndex;

        //}

        private void Form1_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data source =LAPTOP-CGFNOES8;Initial Catalog=HocC;Integrated Security=True");
            conn.Open();
            string select = "SELECT MaSV AS 'Mã sinh viên', HoTen AS 'Họ Tên', NgaySinh AS 'Ngày sinh', GioiTinh AS 'Giới Tính', NoiSinh AS 'Nơi Sinh' FROM SinhVien; ";
            SqlDataAdapter adt = new SqlDataAdapter(select, conn);
            DataTable dt = new DataTable();
            adt.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            string gender = " ";
            if (radioNam.Checked)
            {
                gender = "Nam";
            }
            else if (radioNu.Checked)
            {
                gender = "Nữ";
            }
            SqlConnection conn = new SqlConnection("Data source =LAPTOP-CGFNOES8;Initial Catalog=HocC;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert Into SinhVien values('" + txtMa.Text + "','" + txtHoTen.Text + "','" + dateTimePicker1.Text 
                + "','" + textBox2.Text + "', '"+ gender + "'" + " )", conn);
            int row = cmd.ExecuteNonQuery();
            if (row > 0)
            {
                MessageBox.Show("thanh cong");
            }
            else
            {
                MessageBox.Show("That Bai");
            }

            string select = "Select * from SinhVien ";
            SqlDataAdapter adt = new SqlDataAdapter(select, conn);
            DataTable dt = new DataTable();
            adt.Fill(dt);

            dataGridView1.DataSource = dt;
            conn.Close();
            //dataGridView1.Rows.Add(txtMa.Text, txtHoTen.Text, textBox2.Text, dateTimePicker1.Text, gender);
        }
        public int indexselected = -1;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                dataGridView1.CurrentRow.Selected = true;

                txtMa.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtHoTen.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                dateTimePicker1.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                if (dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString() == "Nam")
                {
                    radioNam.Checked = true;
                }
                else
                {
                    radioNu.Checked = true;
                }

                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                indexselected = e.RowIndex;
            }
        }
        private void bDel_Click(object sender, EventArgs e)
        {
            string masv = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            SqlConnection conn = new SqlConnection("Data source =LAPTOP-CGFNOES8;Initial Catalog=HocC;Integrated Security=True");
            conn.Open();
            SqlCommand del = new SqlCommand("Delete From SinhVien Where MaSV = "+masv+" ", conn);
            int row = del.ExecuteNonQuery();

            string select = "Select * from SinhVien ";
            SqlDataAdapter adt = new SqlDataAdapter(select, conn);
            DataTable dt = new DataTable();
            adt.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void radioNam_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
