using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            thamso truyenthamso = new thamso();
            //Hocsinh Duong = new Hocsinh();
            //Duong.ma = 12;
            //truyenthamso.getvalue(Duong);
            //Console.WriteLine(Duong.ma);
            Thamsoreference thamchieu = new Thamsoreference();
            int a = 10;
            thamchieu.getvalue(ref a);
            Console.WriteLine(a);
            Console.ReadLine();
        }
    }
    class Thamsoreference
    {
        public void getvalue(ref int a)
        {
            a = a + 1;
            Console.WriteLine(a);
        }
    }
    struct Sinhvien
    {
        public int ma;
        public int tuoi;
    }
    class Hocsinh
    {
        public int ma;
        public int tuoi;
    }
    class thamso
    {
        public void getvalue(Hocsinh An)
        {
            An = new Hocsinh();
            An.ma += 2;
            Console.WriteLine(An.ma);

        }
    }
}

