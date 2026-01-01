using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal abstract class DongVat
    {
        public int namsinh;
        public string ten;
        public abstract void AmThanh();

        public int getNamSinh() { return namsinh; }

        public int Tuoi // property cua c#
        {
            get { return namsinh;}
            set { namsinh = value; }
        }
        public void setNamSinh( int a)
        {
            namsinh = a;
        }
        
    }

    class Meo:DongVat
    {
        public override void AmThanh()
        {
            Console.WriteLine("Meo Meo");
        }
        public void An()
        {
            Console.WriteLine("Meo an thit");
        }

    }
    class DQV : DongVat
    {
        public override void AmThanh()
        {
            Console.WriteLine("DQV");
        }
    }
}
