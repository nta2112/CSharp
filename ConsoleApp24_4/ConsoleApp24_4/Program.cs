using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp24_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int a = 5;
            ////int b = (float)a / 2; với c# thì sai ko thể ép kiểu từ lớn sang nhỏ
            //int b = (int)((float)a / 2); // đúng
            //Console.WriteLine(b);

            //Console.ReadLine();

            int a;
            
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(a*10);   
        }


    }
}
