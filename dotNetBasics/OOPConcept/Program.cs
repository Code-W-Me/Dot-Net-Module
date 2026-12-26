using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPConcept
{
    using OOPConcept.InterfaceDatabase;
    using OOPConcept.Database;
    internal class Program

    {
        //UI Implementation
        //
        static void Main(string[] args)
        {
            #region this is standard comment
            //hello there this is comment
            //this comment is under region
            #endregion
            while (true)
            {
                Console.WriteLine("Enter Your Database Choice : 1. MySql, 2. Oracle,");
                int dbCh = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter Choice of Operation: 1. Insert, 2. Update, 3.Delete");
                int opCh = Convert.ToInt32(Console.ReadLine());
                DatabaseFactory dbFactory = new DatabaseFactory();
                IDatabase someDbCh = dbFactory.GetSomeDatabase(dbCh);

                switch (opCh)
                {
                    case 1:
                        someDbCh.Insert();
                        break;
                    case 2:
                        someDbCh.Update();
                        break;
                    case 3:
                        someDbCh.Delete();
                        break;
                    default:
                        Console.WriteLine("Invalid DB Operation");
                        break;
                }
                Console.WriteLine("Do you want to continue? y/n: ");
                string ynChoice = Console.ReadLine().ToLower();// y/n
                if (ynChoice == "n")
                {
                    break;
                }
            }

        }
    }
}
