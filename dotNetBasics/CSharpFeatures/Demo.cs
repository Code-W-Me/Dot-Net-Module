using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpFeatures
{
    internal class Demo
    {
        public bool Check(int x)
        {
            return x > 10;
        }

        public void Show()
        {
            Console.WriteLine("Show Method output");
        }

        public void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }

        public int Square(int x)
        {
            return x * x;
        }

    }
}
