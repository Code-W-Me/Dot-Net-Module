using Collections.Logics.Classes;
using System.Text.Json;

namespace JsonSerialzation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.Id = 111;
            emp.name = "yash";
            emp.address = "Chandigarh";

            string filePath = @"C:\Users\yashv\source\repos\dotNetBasics\JsonSerialzation\Data\data.json";

            
            FileStream fs = null;
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            }
            JsonSerializer.Serialize<Employee>(fs, emp);
            fs.Close();
            Console.WriteLine("Done");



            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not Found");
            }
            Employee e = JsonSerializer.Deserialize<Employee>(fs);
            fs.Close();
            Console.WriteLine($"{e.Id} , {e.name} , {e.address}");
        }
    }
}
 