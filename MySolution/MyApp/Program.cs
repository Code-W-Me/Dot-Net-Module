using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MyApp.Logics;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello Wolrd");
            Employee emp = new Employee();
           Console.WriteLine(emp.greet());
            Console.ReadKey();
        }
    }
}
