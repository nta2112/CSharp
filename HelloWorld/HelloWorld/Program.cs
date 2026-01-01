using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello Character World");
            NhapTen t = new NhapTen();
            t.NhapVaIn();

            Console.ReadLine();
        }
    }
    class NhapTen
    {
        public string ten;

        public void NhapVaIn()
        {
            ten = Console.ReadLine();
            Console.WriteLine("Xin chao thang "+ten);
        }
    }
}
