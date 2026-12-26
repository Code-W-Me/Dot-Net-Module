using OOPConcept.InterfaceDatabase;
using OOPConcept.MySqlServer;
using OOPConcept.Oracle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPConcept.Database
{
    internal class DatabaseFactory
    {
        public IDatabase GetSomeDatabase(int op)
        {
            IDatabase Obj = null;
            switch (op)
            {
               case 1:
                    Obj = new MySqlServers();
                    break;
                 case 2:
                    Obj = new OracleServer();
                    break;
                case 3:
                    Obj = new MySqlServers();
                    break;
                default:
                    Console.WriteLine("Invalid Db Choic!");
                    break;
            }
            return Obj;
        }
    }
}
