using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //DongVat v  = new DongVat();
            //v.AmThanh();
            //Meo meo = new Meo();
            //meo.AmThanh();
            DongVat x = new Meo();
            x.AmThanh();
            //x.An();  lỗi
            Console.WriteLine(x.Tuoi); // property cua c#
            x.setNamSinh(12);
            x.Tuoi = 21; // property cua c#
            Console.WriteLine(x.Tuoi);
        }
    }
}
