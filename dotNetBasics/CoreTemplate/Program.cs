namespace CoreTemplate

{
    using CoreTemplate.Logics;

    internal class Program

    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Employee emp = new Employee();
            Console.WriteLine(emp.greet());
        }
    }
}
