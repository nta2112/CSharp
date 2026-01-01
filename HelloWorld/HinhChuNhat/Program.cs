using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HinhChuNhat
{
    class HCN
    {
        private float dai, rong;
        public HCN()
        {
            dai = 0; rong = 0;
        }
        public HCN(float dai, float rong)
        {
            this.dai = dai;
            this.rong = rong;
        }
        public void SetDai(float dai)
        {
            this.dai = dai;
        }
        public void SetRong(float rong)
        {
            this.rong = rong;
        }
        public double TinhChuVi()
        {
            return 2 * (dai + rong);
        }
        public double TinhDT()
        {
            return (dai * rong);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            HCN hcn = new HCN();
            Console.Write("Hay nhap chieu dai ");
            float dai = float.Parse(Console.ReadLine());
            hcn.SetDai(dai);
            Console.Write("Hay nhap chieu rong ");
            float rong = float.Parse(Console.ReadLine());
            hcn.SetRong(rong);
            Console.WriteLine("Chu vi: " + hcn.TinhChuVi());
            Console.WriteLine("Dien tich: " + hcn.TinhDT());
            Console.ReadLine();
        }
    }
}
