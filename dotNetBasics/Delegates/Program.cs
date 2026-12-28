namespace Delegates
{
    public delegate void MyDelegate();
    public delegate string MyDelegate1(string name);
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDelegate del = new MyDelegate(Method);
            del.Invoke();
            MyDelegate1 del1 = new MyDelegate1(Method2);
            Console.WriteLine("Enter Name : ");
            string name = Console.ReadLine();
            string greeting = del1.Invoke(name);
            Console.WriteLine(greeting);
        }

        static void Method()
        {
            Console.WriteLine("Hello from Delegates");
        }
        static string Method2(string name)
        { 
            return $"Hello, {name}!";
        }
    }
    
}
