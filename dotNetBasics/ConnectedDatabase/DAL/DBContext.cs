using ConnectedDatabase.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace ConnectedDatabase.DAL
{
    internal class DBContext
    {
        string conString = "Data Source=YASHVEER\\SQLEXPRESS;Initial Catalog=testDB1;Integrated Security=True;Pooling=False;Encrypt=False;Trust Server Certificate=False";
        public List<Emp> SelectRecords()
        {
            List<Emp> allEmps = new List<Emp>();
            using (SqlConnection con = new SqlConnection(conString))
            {
                string selectQuery = "Select * from Emp";

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = selectQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        allEmps.Add(new Emp() { Id = Convert.ToInt32(reader["Id"]), Name = reader["Name"].ToString(), Address = reader["Address"].ToString() });
                        
                    }
                }
            }
            return allEmps;
        }
        public Emp SelectById(int id)
        {
            List<Emp> allEmps = SelectRecords();

            var result = (from emp in allEmps
                          where emp.Id == id
                          select emp).FirstOrDefault();
                return result;
        }
        public  int InsertRecords(Emp empToBeInserted)
        {
            int noOFRowsAffected = 0;
            using (SqlConnection con = new SqlConnection(conString))
            {
                string insertQuery = $"Insert into Emp values({empToBeInserted.Id} , '{empToBeInserted.Name}', '{empToBeInserted.Address}')";
                
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = insertQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    noOFRowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return noOFRowsAffected;
        }

        public  int UpdateRecords(Emp empToBeUpdated, int id)
        {
            int noOFRowsAffected = 0;
            using (SqlConnection con = new SqlConnection(conString))
            {
                string updateQuery = $"update emp set Name = '{empToBeUpdated.Name}', Address = '{empToBeUpdated.Address}' where Id = {id}";
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = updateQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    noOFRowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return noOFRowsAffected;
        }

        public int deleteRecords(int id)
        {
            int noOfRowsAffected = 0;
            using (SqlConnection con = new SqlConnection(conString))
            {
                string deleteQuery = $"Delete from Emp where Id = {id}";

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = deleteQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    noOfRowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return noOfRowsAffected;
        }

    }
}
