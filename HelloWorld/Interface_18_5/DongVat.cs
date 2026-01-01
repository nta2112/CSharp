using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_18_5
{
    interface Ix { }
    interface Iy { }
    interface Iz { }
    class x { }
    class y { }
    class z { }
    class A :x,Ix,Iy{}
    interface IA :Ix,Iy{ }
    internal interface DongVat
    {
         void AmThanh();

        int getNamSinh();

         int Tuoi // property cua c#
        {
            get;
            set;
        }
        void setNamSinh(int a);

    }

    class Meo : DongVat
    {
        public int Tuoi { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public void AmThanh()
        {
            Console.WriteLine("Meo Meo");
        }
        public void An()
        {
            Console.WriteLine("Meo an thit");
        }

        public int getNamSinh()
        {
            throw new NotImplementedException();
        }

        public void setNamSinh(int a)
        {
            throw new NotImplementedException();
        }
    }
    class DQV : DongVat
    {
        public int Tuoi { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public void AmThanh()
        {
            Console.WriteLine("DQV");
        }

        public int getNamSinh()
        {
            throw new NotImplementedException();
        }

        public void setNamSinh(int a)
        {
            throw new NotImplementedException();
        }
    }
}
