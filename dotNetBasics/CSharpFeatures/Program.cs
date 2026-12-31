using System.Security.Cryptography.X509Certificates;

namespace CSharpFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Partial Classes
            //CMath cmath = new CMath();
            //cmath.Add(2, 3); 
            #endregion

            #region Object Initializer
            //Person p = new Person() { City = "Mumbai", Pid = 11 };
            //Console.WriteLine($"{p.City}, {p.Pid}");
            //Person p1 = new Person() { Pid = 11, pNumber = 123211 };
            //Console.WriteLine($"{p1.Pid}, {p1.pNumber}");
            //Person p2 = new Person() { City = "Mumbai", Pid = 11, pNumber = 121321312 };
            //Console.WriteLine($"{p2.City}, {p2.Pid}, {p2.pNumber}"); 
            #endregion

            #region Auto Property
            //Emp emps = new Emp() { Id = 122, Name = "yash", Address = "Pune", Salary = null };
            //Console.WriteLine(emps.getEmpDetails()); 
            #endregion

            #region Anonymous Types
            //Emp emp = new Emp() { Id = 1, Name = "Yash", Address = "Gokhalenagar" };
            //Console.WriteLine(emp.GetType().ToString());

            //var v1 = new { Id = 2, Address = "whatever " };
            //Console.WriteLine(v1.GetType().ToString());

            //var v2 = new { Address = "whatever ", Id = 2 };
            //Console.WriteLine(v2.GetType().ToString());

            //var v3 = new { Id = 2, Address = 23.22 };
            //Console.WriteLine(v3.GetType().ToString());
            //Console.WriteLine(); 
            #endregion

            #region Iterator 
            //MyClassCollection obj = new MyClassCollection();
            //obj.Add("Thus");
            //foreach (var item in obj)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            

        }
    }
}
