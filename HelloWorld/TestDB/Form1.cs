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

namespace TestDB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void xembtn_Click(object sender, EventArgs e)
        {
            //SqlConnection conn = new SqlConnection("Data Source=LAPTOP-CGFNOES8;Initial Catalog=HocC;Integrated Security=True");
            //conn.Open();
            //string select = "Select * From SinhVien";

            //SqlDataAdapter adt = new SqlDataAdapter(select, conn);
            //DataTable dt = new DataTable();
            //adt.Fill(dt);

            //bang.DataSource = dt;
            //conn.Close();

            string connectionString = "Data Source=LAPTOP-CGFNOES8;Initial Catalog=HocC;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);

            try
            {
                conn.Open();
                MessageBox.Show("Kết nối database thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                string select = "Select * From SinhVien";
                SqlDataAdapter adt = new SqlDataAdapter(select, conn);
                DataTable dt = new DataTable();
                adt.Fill(dt);

                bang.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối database không thành công: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
    }
}
