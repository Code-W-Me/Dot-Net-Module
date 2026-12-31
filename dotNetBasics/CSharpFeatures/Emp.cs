namespace CSharpFeatures
{
    internal class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public double? Salary { get; set; }
        public string getEmpDetails()
        {
            return $"Id {Id} , Name = {Name}, Address = {Address} , Salary = {Salary}";
        }
    }
}