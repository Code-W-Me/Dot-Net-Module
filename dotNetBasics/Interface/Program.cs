using Interface.Interfaces;

namespace Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath math = new CMath();
            IX xObj = new CMath();
            Console.WriteLine($"Add: {xObj.Add(5, 3)}, Sub :  {xObj.Sub(30,5)}");
            IY yObj = new CMath();
            Console.WriteLine($"Add :  {yObj.Add(5, 3)} , Mult : {yObj.Mult(5, 3)}");
            ILogger logger = new CMath();
            logger.Log("This is a test message.");
        }
    }
}
