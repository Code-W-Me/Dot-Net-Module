using Microsoft.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;

namespace ConnectedArchitecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connString = "Data Source=YASHVEER\\SQLEXPRESS;Initial Catalog=testDB1;Integrated Security=True;Trusted_Connection=True;TrustServerCertificate=True";

            #region Select Query
            //SqlConnection con = new SqlConnection(connString);
            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = con;
            //cmd.CommandText = "select * from EMP";
            //cmd.CommandType = System.Data.CommandType.Text;

            //con.Open();
            //SqlDataReader reader = cmd.ExecuteReader();
            //while (reader.Read())
            //{
            //    int id = Convert.ToInt32(reader["Id"]);
            //    string nm = reader["Name"].ToString();
            //    string address = reader["Address"].ToString();
            //    Console.WriteLine($"Id : {id} , Name : {nm}, Address : {address}");
            //}
            //con.Close(); 
            #endregion

            #region Insert Query
            //SqlConnection con = new SqlConnection(connString);
            //SqlCommand cmd = new SqlCommand("insert into Emp values(7, 'Ramesh', 'Pune')", con);
            ////cmd.Connection = con;
            ////cmd.CommandText = "insert into Emp values(7, 'Ramesh', 'Pune')";
            //cmd.CommandType = System.Data.CommandType.Text;
            //con.Open();
            //int noRowsAffect = cmd.ExecuteNonQuery();
            //con.Close();
            //if (noRowsAffect > 0)
            //{
            //    Console.WriteLine("Record Inserted Succefully");
            //} 
            #endregion

            #region Update Query
            //SqlConnection con = new SqlConnection(connString);
            //int id = 4;
            //string nm = "Piyush";
            //string address = "Amravati";

            //SqlCommand cmd = new SqlCommand($"Update Emp Set Name = '{nm}', Address = '{address} where Id = {id}'", con);
            //con.Open();
            //int noRowsAffect = cmd.ExecuteNonQuery();
            //con.Close();
            //if (noRowsAffect > 0)
            //{
            //    Console.WriteLine("Updated Succesfully");
            //} 
            #endregion

            #region Delete Query
            //SqlConnection con = new SqlConnection(connString);
            //int id = 7;
            //SqlCommand cmd = new SqlCommand($"Delete from Emp where Id = {id}", con);
            //con.Open();
            //int noRowsAffect = cmd.ExecuteNonQuery();
            //if (noRowsAffect > 0)
            //{
            //    Console.WriteLine("Deleted records ");
            //} 
            #endregion


        }
    }
}
