using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOPConcept.InterfaceDatabase;

namespace OOPConcept.MySqlServer
{
    internal class MySqlServers: IDatabase
    {
        public void Insert()
        {
            Console.WriteLine("Insert Done in MySql Db");
        }
        public void Update()
        {
            Console.WriteLine("Update Done in MySql Db");
        }
        public void Delete()
        {
            Console.WriteLine("Delete Done in MySql Db");
        }
    }
}
