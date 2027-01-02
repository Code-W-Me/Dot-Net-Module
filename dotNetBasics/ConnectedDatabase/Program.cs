using ConnectedDatabase.DAL;
using ConnectedDatabase.Models;

namespace ConnectedDatabase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Emp emp = new Emp();
            DBContext db = new DBContext();
            int norowAffect = 0;

            //string conString = "Data Source=YASHVEER\\SQLEXPRESS;Initial Catalog=testDB1;Integrated Security=True;Pooling=False;Encrypt=False;Trust Server Certificate=False";
            while (true)
            {
                Console.WriteLine("Select operation choices : 1. Select , 2.Select By Id, 3. Insert, 4. Update, 5. Delete");
                int opCh = Convert.ToInt32(Console.ReadLine());

                switch (opCh)
                {
                    case 1:
                        List<Emp> emps = db.SelectRecords();
                        foreach (var emp in emps)
                        {
                            emp.EmpDetails();           
                        }
                        break;

                    case 2:
                        Console.WriteLine("Enter Id of Emps to Search");
                        int idTOBeSearched = Convert.ToInt32(Console.ReadLine());
                        Emp empfound = db.SelectById(idTOBeSearched);
                        if(empfound != null)
                        {
                            empfound.EmpDetails();
                        }
                        break;
                    case 3:
                        Emp empToBeInserted = new Emp();
                        Console.WriteLine("Enter Id : ");
                        empToBeInserted.Id = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter name : ");
                        empToBeInserted.Name = Console.ReadLine();

                        Console.WriteLine("Enter Address : ");
                        empToBeInserted.Address = Console.ReadLine();
                        norowAffect = db.InsertRecords(empToBeInserted);

                        if(norowAffect != null)
                        {
                            empToBeInserted.EmpDetails();
                        }

                        break;
                        case 4:
                        Emp empToBeUpdated = new Emp();
                        
                        Console.WriteLine("Enter Id to update");
                        empToBeUpdated.Id = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter name to update : ");
                        empToBeUpdated.Name = Console.ReadLine();

                        Console.WriteLine("Enter Address to update: ");
                        empToBeUpdated.Address = Console.ReadLine();
                        norowAffect = db.UpdateRecords(empToBeUpdated, empToBeUpdated.Id);

                        if(norowAffect != null)
                        {
                            empToBeUpdated.EmpDetails();
                        }
                        break;
                        case 5:
                        //Emp empToBeDeleted = new Emp();
                        Console.WriteLine("Enter Id to Delete");
                        int empToBeDeleted = Convert.ToInt32(Console.ReadLine());

                        norowAffect = db.deleteRecords(empToBeDeleted);
                        if(norowAffect > 0)
                        {
                            //empToBeDeleted.EmpDetails();
                            Console.WriteLine("Deletion Done");
                        }

                        break;
                }
                        Console.WriteLine("Do you want to Continue ? y/n");
                        string yOrn = Console.ReadLine().ToLower();
                            if (yOrn == "n")
                            {
                                break;
                            }
            

            }
        }
    }
}
