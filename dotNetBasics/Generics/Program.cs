using Collections.Logics.Classes;
using Generics.Logics.Classes;

namespace Generics
{
    public delegate void MyDelegate<T>(T x);
    public delegate T3 MyDelegate1<T1, T2, T3, T4>(T1 x1, T2 x2, T3 x3, T4 x4);
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath cmath = new CMath();
            Demo demo = new Demo();
            #region Generic Pass By Refrence
            //int a = 2, b = 5;
            //Console.WriteLine($"Before Swapping a = {a} and  b = {b}");
            //cmath.Swap(ref a, ref b);
            //Console.WriteLine($"After Swapping a = {a} and  b = {b}");

            //string p = "Hello", q = "Yash";

            //Console.WriteLine($"Before Swapping p = {p} and  q = {q}");
            //cmath.Swap(ref p, ref q);
            //Console.WriteLine($"After Swapping p = {p} and  q = {q}"); 
            #endregion

            #region Dynamic Type
            //int n1 = 23, n2 = 22;
            //int sum = cmath.Add<int>(n1, n2);
            //Console.WriteLine(sum);

            //double c = 22.23, d = 88.22;
            //double sum1 = cmath.Add<double>(c, d);
            //Console.WriteLine(sum1);
            //string e = "Hello", f = " c#";
            //string sum2 = cmath.Add<string>(e, f);
            //Console.WriteLine(sum2); 
            #endregion

            Employee emp1 = new Employee();
            emp1.Id = 11;
            emp1.name = "Yash";
            emp1.address = "Gokhalenagar";

            Employee emp2 = new Employee();
            emp2.Id = 12;
            emp2.name = "Raj";
            emp2.address = "Ambegaon";

            Employee emp3 = new Employee();
            emp3.Id = 13;
            emp3.name = "Dinesh";
            emp3.address = "Nagpur";

            Books bk = new Books();
            bk.Author = "Yashwantrao";
            bk.Title = "C# Begginig";


            Books bk1 = new Books();
            bk1.Author = "R. S. Agarwal";
            bk1.Title = "Maths";

            #region List <T> one Dimentional Collection
            //List<int> lstNum = new List<int>();
            //lstNum.Add(10);
            //lstNum.Add(20);
            //lstNum.Add(30);
            //lstNum.Add(40);

            //for (int i = 0; i < lstNum.Count; i++)
            //{
            //    Console.WriteLine(lstNum[i].ToString());
            //} 
            #endregion

            #region List<Employee and Books>
            //List<Employee> emp = new List<Employee>();
            //emp.Add(emp1);
            //emp.Add(emp2);
            //emp.Add(emp3);

            //for (int i = 0; i < emp.Count; i++)
            //{
            //    emp[i].getEmpDetails();
            //}

            //List<Books> blist = new List<Books>();
            //blist.Add(bk);
            //blist.Add(bk1);
            //foreach (Books book in blist)
            //{
            //    book.getBookDetails();
            //} 
            #endregion

            #region Four Parameter Implementation
            //MyDelegate1<int, string, bool, double> del1 = new MyDelegate1<int, string, bool, double>(demo.Display);
            //bool result = del1(1, "yash", true, 67.67);
            //Console.WriteLine($"Result {result}"); 
            #endregion

        }
    }
}
