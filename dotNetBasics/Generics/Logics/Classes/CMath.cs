using System;
using System.Collections.Generic;
using System.Text;

namespace Generics.Logics.Classes
{
    internal class CMath
    {
        public void Swap<T>(ref T x, ref T y)
        {
            T temp;
            temp = x;
            x = y;
            y = temp;
        }
        public T Add<T>(T x, T y)
        {
            dynamic x1 = x;
            dynamic y1 = y;
            return x1 + y1;
        }
    }
}
