using Microsoft.Data.SqlClient;
using System.Data;
//using System.Security.Cryptography.X509Certificates;

namespace DisconnectedDatabase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conString = "Data Source=YASHVEER\\SQLEXPRESS;Initial Catalog=testDB1;Integrated Security=True;Pooling=False;Encrypt=False;Trust Server Certificate=False";
            SqlConnection con = new SqlConnection(conString);
            SqlDataAdapter da = new SqlDataAdapter("select * from EMP", con);
            da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            SqlCommandBuilder builder = new SqlCommandBuilder(da);

            DataTable dt = new DataTable();//poco
            da.Fill(dt);
            #region Select Using DataAdapter
            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");                
            //} 
            #endregion

            #region Insert Query
            //Console.WriteLine("Enter Id: ");
            //int id = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter Name: ");
            //string name = Console.ReadLine();

            //Console.WriteLine("Enter Address: ");
            //string address = Console.ReadLine();

            //DataRow newRow = dt.NewRow();

            //newRow["Id"] = id;
            //newRow["Name"] = name;
            //newRow["Address"] = address;

            //dt.Rows.Add(newRow);
            //da.Update(dt);

            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            //} 
            #endregion

            #region Update Query
            //Console.WriteLine("Enter Id to be Updated: ");
            //int id = Convert.ToInt32(Console.ReadLine());

            //DataRow rowTobeSearched = dt.Rows.Find(id);
            //Console.WriteLine("Enter Name to be Updated: ");
            //rowTobeSearched["Name"] = Console.ReadLine();

            //Console.WriteLine("Enter Address to be Updated: ");
            //rowTobeSearched["Address"] = Console.ReadLine();

            //da.Update(dt);
            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            //} 
            #endregion
            
            Console.WriteLine("Enter Id of Emp tp be Deleted");
            int id = Convert.ToInt32(Console.ReadLine());
            DataRow rowToBeDeleted = dt.Rows.Find(id);

            rowToBeDeleted.Delete();

            da.Update(dt);
            foreach (DataRow row in dt.Rows)
            {

                //Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
                Console.WriteLine("Deleted Succesfully");
            }
        }
    }
}
