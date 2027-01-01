namespace CSharpFeatures
{
    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        //public double? Salary { get; set; }
        public void getEmpDetails()
        {
            Console.WriteLine($"Id {Id} , Name = {Name}, Address = {Address} ");
        }
    }
}