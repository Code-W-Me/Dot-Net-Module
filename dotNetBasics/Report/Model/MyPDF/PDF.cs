using Report.abstractClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Report.Model.MyPDF
{
    internal class PDF : Reports
    {
        protected override void Parse()
        {
            Console.WriteLine("Pdf Parsed");
        }
        protected override void Validate()
        {
            Console.WriteLine("Pdf Validated");
        }
        protected override void Save()
        {
            Console.WriteLine("Pdf Saved");
        }
    }
}
