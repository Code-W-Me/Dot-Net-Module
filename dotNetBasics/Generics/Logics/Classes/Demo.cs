using System;
using System.Collections.Generic;
using System.Text;

namespace Generics.Logics.Classes
{
    internal class Demo
    {
        public R Display<P, Q, R, S>(P x,Q y, R n, S z)
        {
            Console.WriteLine($"{x} , {y} , {z}");
            return n;
        }
    }
}
