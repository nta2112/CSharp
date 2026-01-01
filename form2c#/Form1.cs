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

namespace form2c_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "d/M/y";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DateTime ngayMuon = dateTimePicker1.Value;
            DateTime ngayTra = dateTimePicker2.Value;
            TimeSpan songay = ngayTra - ngayMuon;
            int thanhtien = songay.Days *Convert.ToInt32(textBox3.Text);
            dataGridView1.CurrentRow.Cells[6].Value = thanhtien.ToString();
            dataGridView1.CurrentRow.Cells[5].Value = dateTimePicker2.Text;
            dataGridView1.CurrentRow.Cells[7].Value = "";
            dataGridView1.Columns[6].Visible = false;
            SqlConnection conn = new SqlConnection("");
            conn.Open();

            SqlCommand cmd = new SqlCommand("update Into TENBANG values('"+textBox1.Text+"','"+textBox2.Text+"','"+comboBox1.Text+"','"+dateTimePicker1.Text+"','"+dateTimePicker2.Text+"','thanhtien','chưa trả')", conn);
            int row = cmd.ExecuteNonQuery();
            if(row > 0)
            {
                MessageBox.Show("thanh cong");
            }
            else
            {
                MessageBox.Show("That Bai");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex >=0)
            {
                if (comboBox1.Text == "doraemon")
                {
                    textBox3.Text = "20";
                
                }else if(comboBox1.Text == "shin")
                {
                    textBox3.Text = "25";
                   
                }
                else
                {
                    textBox3.Text = "30";
                 
                }
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = "d/M/y";
        }
        public int stt = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(stt++, textBox1.Text, textBox2.Text, comboBox1.Text, dateTimePicker1.Text, "","","chưa trả");
            SqlConnection conn = new SqlConnection("");
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert Into TENBANG values('" + textBox1.Text + "','" + textBox2.Text + "','" + comboBox1.Text + "','" + dateTimePicker1.Text + "', '', '', 'chưa trả')", conn);
            int row = cmd.ExecuteNonQuery();
            if (row > 0)
            {
                MessageBox.Show("thanh cong");
            }
            else
            {
                MessageBox.Show("That Bai");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            try
            {
                int sdt = Convert.ToInt32(textBox2.Text);
                if(sdt < 0)
                {
                    MessageBox.Show("loi");
                }
            }
            catch (Exception)
            {

                MessageBox.Show("loi");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[1].ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[2].ToString();
            comboBox1.Text = dataGridView1.CurrentRow.Cells[3].ToString();
            dateTimePicker1.Text = dataGridView1.CurrentRow.Cells[4].ToString();
            dateTimePicker2.Text = dataGridView1.CurrentRow.Cells[5].ToString();
        }
    }
}
