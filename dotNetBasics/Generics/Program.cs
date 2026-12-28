using Generics.Logics.Classes;

namespace Generics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath cmath = new CMath();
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
            
        }
    }
}
