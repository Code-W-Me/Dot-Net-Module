using Report.abstractClass;
using Report.Model.MyPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Report.MyReportFactory
{
    internal class ReportFactory
    {
        public Reports GetSomeReportObj(int ch)
        {
            Reports someRep = null;
            switch (ch)
            {
                case 1:
                    someRep = new PDF();
                    break;
            }
            return someRep;
        }
    }
}
