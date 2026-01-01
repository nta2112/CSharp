using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Phim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button22_Click(object sender, EventArgs e)
        {

        }
        private bool a1c;
        private void a1_Click(object sender, EventArgs e)
        {
            if (a1c)
            {
                a1.BackColor = Color.Cyan; 
            }
            else
            {
                a1.BackColor = Color.DarkGreen; 
            }
            a1c = !a1c;
        }
        private bool b1c;
        private void b1_Click(object sender, EventArgs e)
        {
            if (b1c)
            {
                b1.BackColor = Color.LightGreen;
            }
            else
            {
                b1.BackColor = Color.DarkGreen;
            }
            b1c = !b1c;
        }
        private bool c1c;
        private void c1_Click(object sender, EventArgs e)
        {
            if (c1c)
            {
                c1.BackColor = Color.Gold;
            }
            else
            {
                c1.BackColor = Color.DarkGreen;
            }
            c1c = !c1c;
        }
        private bool d1c;
        private void d1_Click(object sender, EventArgs e)
        {
            if (d1c)
            {
                d1.BackColor = Color.Plum;
            }
            else
            {
                d1.BackColor = Color.DarkGreen;
            }
            d1c = !d1c;
        }
        private bool e1c;
        private void e1_Click(object sender, EventArgs e)
        {
            if (e1c)
            {
                e1.BackColor = Color.Pink;
            }
            else
            {
                e1.BackColor = Color.DarkGreen;
            }
            e1c = !e1c;
        }
        private bool f1c;
        private void f1_Click(object sender, EventArgs e)
        {
            if (f1c)
            {
                f1.BackColor = Color.Moccasin;
            }
            else
            {
                f1.BackColor = Color.DarkGreen;
            }
            f1c = !f1c;
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label2.Text = "Mời Bạn chọn ghế xem phim"+ comboBox1.Text;
        }
    }
}
