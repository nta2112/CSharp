//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace LamTyPho
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {

//        }
//    }
//    class Pho
//    {
//        public double banh { get; set; }
//        public double thit { get; set; }
//        public double hanh { get; set; }
//        public Pho()
//        {
//            this.banh = 0;
//            this.hanh = 0; 
//            this.thit = 0; 
//        }
//        public Pho(double banh, double thit, double hanh)
//        {
//            this.banh = banh;
//            this.thit = thit;
//            this.hanh = hanh;
//        }
//    }
//}

using ConsoleApplication1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            bool isValidInput = false;
            while (!isValidInput)
            {
                try
                {
                    Console.Write("Nhap so luong: ");
                     n = int.Parse(Console.ReadLine());
                    if (n <= 0)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                    isValidInput = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: chi co the nhap so nguyen to");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Error: Hay nhap so nguyen duong");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ban ngu den muc deo the nhap 1 so nguyen to va gay ra 1 loi ma toi cung deo biet tai sao lai co the xay ra");
                }
            }
            
            Console.WriteLine("????");
            Console.ReadLine();
        }
    }
    class Pho
    {
        private double banh;
        private double thit;
        private double hanh;

        public double Banh { get { return banh; } set { banh = value; } }
        public double Thit { get { return thit; } set { thit = value; } }
        public double Hanh { get { return hanh; } set { hanh = value; } }

        public Pho()
        {
            this.banh = 0;
            this.hanh = 0;
            this.thit = 0;
        }
        public Pho(double banh, double thit, double hanh)
        {
            this.banh = banh;
            this.thit = thit;
            this.hanh = hanh;
        }
        public double tinhtien()
        {
            return thit * 15000 + banh * 10000 + hanh * 2000;
        }
    }
}






//int a = 10;
//Pho[] p = new Pho[10];
//for (int i = 0; i < a; i++)
//{
//    p[i] = new Pho();
//    Console.WriteLine("Nhap du lieu cho bat pho thu " + i);
//    Console.Write("Luong thit: ");
//    p[i].Thit = double.Parse(Console.ReadLine());
//    Console.Write("Luong banh: ");
//    p[i].Banh = double.Parse(Console.ReadLine());
//    Console.Write("Luong hanh: ");
//    p[i].Hanh = double.Parse(Console.ReadLine());
//}
//Console.WriteLine("10 bát phở bạn vừa nhập là: ");
//Console.WriteLine("STT\t" + "Thit\t" + "Bánh Phở \t" + "Hành\t" + "Giá");
//Console.WriteLine(new string('-', 50));
//for (int i = 0; i < a; i++)
//{
//    Console.WriteLine(i + "\t" + p[i].Banh + "\t" + p[i].Thit + "\t" + p[i].Hanh + "\t" + p[i].tinhtien());
//}
//Console.ReadLine();