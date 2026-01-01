using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VietDB2
{
    class Pho
    {
        private double thit;
        private double banhpho;
        private double hanh;
        public Pho() 
        {
            thit = 0;
            banhpho = 0;
            hanh = 0;
        }
        public Pho(double Thit, double Banhpho, double Hanh)
        {
            thit = Thit;
            banhpho = Banhpho;
            hanh = Hanh;
        }
        public double tinhtien() { return thit * 15000 + banhpho * 10000 + hanh * 2000; }
        public double getthit() { return thit; }
        public double getbanhpho() { return banhpho; }
        public double gethanh() { return hanh; }
    }
    internal class Program
    {
       
        static void Main(string[] args)
        {
            List<Pho> list = new List<Pho>();
            Console.Write("Nhap so luong: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine("Nhap thong tin bat pho thu " + i);
                Console.Write("Luong thit = ");
                double thit = double.Parse(Console.ReadLine());
                Console.Write("Luong banh pho = ");
                double banhpho = double.Parse(Console.ReadLine());
                Console.Write("Luong hanh = ");
                double hanh = double.Parse(Console.ReadLine());
                Pho pho = new Pho(thit, banhpho, hanh);
                list.Add(pho);
            }
            Console.WriteLine("Thong tin " + n + "bat pho vua nhap la:");
            Console.WriteLine("STT\tThit\tbanhpho\thanh\tthanhtien");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(i + "\t" + list[i].getthit() + "\t" + list[i].getbanhpho() + "\t" + list[i].gethanh() + "\t" + list[i].tinhtien());
            }
            Console.ReadLine();
        }
    }
}
