using OOPConcept.InterfaceDatabase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPConcept.Oracle
{
    internal class OracleServer : IDatabase
    {
        public void Insert()
        {
            Console.WriteLine("Insert Done in Oracle Db");
        }
        public void Update()
        {
            Console.WriteLine("Update Done in Oracle Db");
        }
        public void Delete()
        {
            Console.WriteLine("Delete Done in Oracle Db");
        }
    }
}
