using System.Security.Cryptography.X509Certificates;

namespace CSharpFeatures
{
    //public delegate bool MyDelegate(int x);
    internal class Program
    {

        static void Main(string[] args)
        {
            int no = 22;
            Demo demo = new Demo();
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

            #region Call with MyDelegate
            //Demo demo = new Demo();
            //int no = 2;
            //MyDelegate del = new MyDelegate(demo.Check);

            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is Less than 10");
            //} 
            #endregion

            #region Delegate keyword for Anonymous Method
            //MyDelegate del = delegate (int x)
            //    {
            //        Console.WriteLine("Hello");
            //        return x > 10;
            //    };
            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is lessthan 10");
            //} 
            #endregion

            #region Lambda Expression
            //MyDelegate del = (x) => x > 10;
            ////if (del(no))
            ////{
            ////    Console.WriteLine($"{no} is greater than 10");
            ////}
            ////else
            ////{
            ////    Console.WriteLine($"{no} is lessthan 10");
            ////}

            //MyDelegate del1 = (x) => x % 2 == 0;

            //if (del1(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is lessthan 10");
            //} 
            #endregion

            #region Predicate Delegate
            //Predicate<int> pred = (x) => x % 2 == 0;
            //Predicate<int> pred1 = delegate (int x) { return x % 2 == 0; };
            //Predicate<int> pred2 = new Predicate<int>(demo.Check);
            //if (pred2(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is lessthan 10");
            //} 
            #endregion

            #region Delegate using Action 
            //Action del = delegate () { Console.WriteLine("Hello supp!!.."); };
            ////del.Invoke();
            //Action del1 = () => demo.Show();
            //del1();
            //demo.Show();

            //Action<int, int> del2 = delegate (int x, int y)
            //{
            //    Console.WriteLine($"Sum of  x and Y is {x + y}");
            //}; 
            #endregion

            #region Func in Function
            //Func<int, int> del = new Func<int, int>(demo.Square);
            //int x = del(2);
            //Console.WriteLine(x);
            //Func<int, bool> del1 = (no) => no % 2 == 0;
            //Func<int, bool> del2 = (no) => no % 2 != 0;
            //bool iseven = del1(12);
            //bool isOdd = del1(13);
            //Console.WriteLine($"Even = {iseven}, Odd : {isOdd}"); 
            #endregion

            List<Emp> allEmps = new List<Emp>() {
                new Emp(){Id = 11, Name = "Ramesh", Address="Pune" },
                new Emp(){Id = 12, Name = "Suresh", Address="Patana" },
                new Emp(){Id = 13, Name = "Jignesh", Address="Puri" },
                new Emp(){Id = 14, Name = "Prathamesh", Address="Mumbai" },
                new Emp(){Id = 15, Name = "Sarvesh", Address="Manali" },
                new Emp(){Id = 16, Name = "Ganesh", Address="Mandi" },
                new Emp(){Id = 17, Name = "Mahesh", Address="Kolhapur" },
                new Emp(){Id = 18, Name = "Dinesh", Address="Karad" },
                new Emp(){Id = 19, Name = "Dharmesh", Address="Solapur" },
                new Emp(){Id = 20, Name = "Nagesh", Address="Pune" },
                new Emp(){Id = 21, Name = "Bhavesh", Address="Panji" },
            };

            Console.WriteLine("Enter City Name: ");
            string city = Console.ReadLine().ToLower();

            #region using Predicate<Emp>
            //Predicate<Emp> pred = (emp) => emp.Address.ToLower().StartsWith(city);
            //List<Emp> filterdEmp = new List<Emp>();

            //foreach (var emp in allEmps)
            //            {
            //    if (pred(emp))
            //    {
            //        filterdEmp.Add(emp);
            //    }
            //            }
            //foreach (var e in filterdEmp)
            //            {
            //    e.getEmpDetails();
            //            } 
            #endregion

            #region MyWhere and MySelect
            //Func<Emp, bool> pred1 = (emp) => emp.Address.ToLower().StartsWith(city);
            ////List<Emp> filterdEmp = List<Emp>.MyWhere(allEmps, pred1);
            //List<Emp> filterdEmp = MyClass.MyWhere(allEmps, pred1).ToList();

            //var filterd1 = allEmps.MyWhere(pred1);
            //var filterdEmp1 = allEmps.MyWhere(pred1).MySelect();
            //foreach (var e in filterdEmp1 )
            //{
            //    e.getEmpDetails();
            //}
            //var fileterdEmp = allEmps.MyWhere((emp) => emp.Address.ToLower() == "pune");

            #endregion

            #region Int[], where() and List() Combination
            //int[] arr = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //          var data = arr.Where(x => x % 2 == 0).ToList();
            //          foreach (var item in data)
            //          {
            //              Console.WriteLine(item);
            //          } 
            #endregion

            #region LinQ
		    var filterdEmpData = (from emp in allEmps
                                  where emp.Address.ToLower().StartsWith(city)
                                  select emp).ToList();

            var Result = (from emp in allEmps
                          select emp);
            var Result1 = (from emp in filterdEmpData
                           select emp);
            //foreach (var item in filterdEmpData)
            //            {
            //    item.getEmpDetails();
            //            }
            allEmps.Add(new Emp() { Id = 22, Name = "yash", Address = "Pune" });

            //foreach (var item in allEmps)
            //{
            //    item.getEmpDetails();
            //}


            var res = (from emp in allEmps
                       where emp.Address.ToLower().StartsWith(city)
                       select new Holder() { Hname = emp.Name, HAddress = emp.Address});




            foreach (var item in res)
                        {
                item.EmpDetails();
                        }
            #endregion

        }


    }
}
