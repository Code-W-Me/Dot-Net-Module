using Events.Class;

namespace Events
{
    public delegate void MyResultHandler(int marks);
    internal class Program
    {
        static void Main(string[] args)
        {
            Student stud = new Student();
            stud._Pass += new MyResultHandler(stud.Pass_Stud);
            stud._Fail += stud.Fail_Stud;

            Console.WriteLine("Enter your Marks: ");
            stud.Marks = Convert.ToInt16(Console.ReadLine());
            stud.NotifyResult(stud.Marks);
        }
    }
}
