using Collections.Logics.Classes;
using System.Net.Http.Headers;

namespace FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
           
            string filePath = @"C:\Users\yashv\source\repos\dotNetBasics\FileIO\Data\data.txt";

            FileStream fs = null;
            Employee emp = new Employee();

            emp.Id = 1;
            emp.name = "aman";
            emp.address = "Delhi";

            //Stream Writer
            #region StreamWriter
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            }
            StreamWriter sw = new StreamWriter(fs);
            sw.WriteLine("Good Morning");
            sw.WriteLine("How are You ?");
            sw.WriteLine("All good?");
            sw.Write(emp.ToString());

            sw.Flush();
            sw.Close();
            fs.Close();

            Console.WriteLine("Done");
            #endregion

            // stream Reader
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not Exists");
            }

            StreamReader sr = new StreamReader(fs);
            string data = sr.ReadToEnd();
            Console.WriteLine(data);
            sr.Close();
            fs.Close();

        }
    }
}
