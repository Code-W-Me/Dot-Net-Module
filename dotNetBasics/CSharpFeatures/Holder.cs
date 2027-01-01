namespace CSharpFeatures
{
    public class Holder
    {
        public string Hname { get; set; }
        public string HAddress { get; set; }
        public void EmpDetails()
        {
            Console.WriteLine($"Name : {Hname} , Address : {HAddress}");
            //string blah = "Data Source=YASHVEER\\SQLEXPRESS;Initial Catalog=testDB1;Integrated Security=True;";
        }
    }
}