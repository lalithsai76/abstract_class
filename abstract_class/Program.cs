using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstract_class
{
    abstract class myclass
    {
        public abstract void cal(int c);
    }
    class square: myclass
    {
        public override void cal(int c)
        {
            Console.WriteLine("area:{0}",c*c);
        }
    }
    class cube :myclass
    {
        public override void cal(int c)
        {
            Console.WriteLine("cube:{0}",c*c*c);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            cube c = new cube();
            c.cal(20);
            square s= new square();
            s.cal(10);
        }
    }
}
