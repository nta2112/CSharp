using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TongHieuTichThuong
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            char c;

            a = Convert.ToInt16(Console.ReadLine());
            b = Convert.ToInt16(Console.ReadLine());
            Console.Write("Nhap phep toan: ");
            c = Console.ReadKey().KeyChar;
            Console.WriteLine("\n" + Tinh(a, b, c));
            Console.ReadLine();
        }
        static string Tinh(int a, int b, char c)
        {
            switch (c)
            {
                case '+': return "a + b = " + (a+b);
                case '-': return "a - b = " + (a - b);
                case '*': return "a x b = " + (a * b);
                case '/': if (b != 0) return "a / b = " + (a / b);
                    else
                    {

                        return "b phải khac 0";
                    }

                default: return "Nhap phep toan dung";
            }
        }
    }
}
