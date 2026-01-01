//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp1
//{
//    class demo
//    {
//         public void print()
//        {
//            Console.WriteLine("Hell in here");
//        }
//    }
//    class Hello
//    {
//        static void Main(string[] args)
//        {
//            demo d = new demo();
//            d.print();
//            Console.WriteLine("Hello c# bitch");
//            Console.ReadLine();
//        }
//    }

//}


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
            //thamso truyenthamso = new thamso();
            //Hocsinh Duong = new Hocsinh();
            //Duong.ma = 12;
            //truyenthamso.getvalue(Duong);
            //Console.WriteLine(Duong.ma);

            //Thamsoreference thamchieu = new Thamsoreference();
            //int a = 10;
            //thamchieu.getvalue(ref a);
            //Console.WriteLine(a);


            Thamsoreference thamchieu = new Thamsoreference();
            int a = 10;
            thamchieu.getvalue(out a);
            Console.WriteLine(a);

            //Sinhvien duong = new Sinhvien();
            //duong.ma = 10;
            //thamchieu.getvalue(duong);
            //Console.WriteLine(duong);

        }
    }

    class Thamsoreference
    {
        //public void getvalue(ref int a)
        //{
        //    a = a + 1;
        //    Console.WriteLine(a);
        //}
        public void getvalue(out int x)
        {
            x = 1;
            Console.WriteLine(x);
        }

        public void getvalue(ref  Sinhvien a)
        {
            a = new Sinhvien();
            a.ma += 2;
            Console.WriteLine(a.ma);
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

