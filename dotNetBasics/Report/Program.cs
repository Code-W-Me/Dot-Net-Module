using Report.abstractClass;
using Report.MyReportFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Report
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true) {
                Console.WriteLine("Enter your Report Choice: 1. PDF,2. DOCX");
                int rCh = Convert.ToInt32(Console.ReadLine());
                ReportFactory fact = new ReportFactory();
                Reports someRep = fact.GetSomeReportObj(rCh);
                someRep.GenerateReport();

                Console.WriteLine("Do you want to Continue? y/n : ");
                string ynCh = Console.ReadLine().ToLower();
                if (ynCh == "n")
                {
                    break;
                }
            }
        }
    }
}
