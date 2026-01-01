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

namespace QlyDiemthi
{
    public partial class Form1 : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=LAPTOP-CGFNOES8;Initial Catalog=HocC;Integrated Security=True");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand sc = new SqlCommand("select (MaSv) from Diem", conn);
            SqlDataReader reader;
            reader = sc.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("MaSv", typeof(string));
            dt.Load(reader);
            comboBox1.ValueMember ="MaSv";
            comboBox1.DataSource = dt;
            conn.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            string selectedMaSv = comboBox1.SelectedValue.ToString();

                // Mở kết nối
                conn.Open();

                // Tạo câu lệnh SQL để truy vấn dữ liệu
                SqlCommand sc = new SqlCommand("SELECT * FROM Diem WHERE MaSv = @MaSv", conn);
                sc.Parameters.AddWithValue("@MaSv", selectedMaSv);

                // Thực thi câu lệnh và đọc dữ liệu
                SqlDataReader reader = sc.ExecuteReader();

                // Kiểm tra nếu có dữ liệu trả về
                if (reader.Read())
                {
                    // Gán giá trị vào các TextBox
                    textBox1.Text = reader["Toan"].ToString();
                    textBox2.Text = reader["Van"].ToString();
                    textBox3.Text = reader["Anh"].ToString();
                    textBox4.Text = reader["Hoten"].ToString();
            }

                // Đóng reader
                reader.Close();
                conn.Close();
           
        }
    }
}
