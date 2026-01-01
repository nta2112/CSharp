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
namespace KT2
{
    public partial class Form1 : Form
    {
        int stt = 0;
        string connectionString = "Data source =LAPTOP-CGFNOES8;Initial Catalog=HocC;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();
            SqlConnection conn = new SqlConnection(connectionString);
            string theloai = comboBox1.Text;
            conn.Open();
            string select = "Select STT , TenHang As 'Tên hàng', DonGia As 'DonGia' FROM TheLoai where TheLoai = '"+ theloai +"' ";
            SqlDataAdapter adt = new SqlDataAdapter(select,conn);
            DataTable dt = new DataTable();
            adt.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            double total = 0;

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["Column7"].Value != null && row.Cells["Column6"].Value != null)
                {
                    int quantity = Convert.ToInt32(row.Cells["Column6"].Value);
                    double price = Convert.ToDouble(row.Cells["Column7"].Value);
                    total += quantity * price;
                }
            }
            textBox2.Text = total.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //dataGridView2.Columns.Clear();
            //dataGridView2.DataSource = null;
            dataGridView2.Rows.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    dataGridView1.CurrentRow.Selected = true;

            //    dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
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
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //if (dataGridView1.SelectedRows.Count > 0)
            //{

                string ten = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                string gia = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                int sl = (int)numericUpDown1.Value;
                
                int rowIndex = dataGridView2.Rows.Add();
                DataGridViewRow newRow = dataGridView2.Rows[rowIndex];
                
                newRow.Cells[0].Value = stt++;
                newRow.Cells[1].Value = ten;  
                newRow.Cells[2].Value = sl; 
                newRow.Cells[3].Value = gia;    
                newRow.Cells[4].Value = null;
            //}
            //else
            //{
            //    MessageBox.Show("Vui lòng chọn một sản phẩm từ danh sách.");
            //}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentCell != null)
            {
                //int rowIndex = dataGridView2.CurrentCell.RowIndex;
                //dataGridView2.Rows.RemoveAt(rowIndex);
                
                dataGridView2.Rows.RemoveAt(dataGridView2.CurrentCell.RowIndex);
            }
            else
            {
                MessageBox.Show("Please select a cell to delete the row.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
