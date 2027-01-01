using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace CSharpFeatures
{
    public static class MyClass
    {
        //Func<Emp, bool> pred1 = (emp) => emp.Address.ToLower().StartsWith(city);

        public static List<Emp> MySelect(this IEnumerable<Emp> arr)
        {
            List<Emp> list = new List<Emp>();
            foreach (var item in arr)
                        {
                            list.Add(item);
                        }
            return list;
        }
        public static IEnumerable<Emp> MyWhere(this IEnumerable<Emp> arr, Func<Emp, bool> pred1)
        {
            List<Emp> filretedEmpData = new List<Emp>();
            foreach (var emp in arr)
            {
                if (pred1(emp))
                {
                    filretedEmpData.Add(emp);
                }
            }

            return filretedEmpData;
        }
    }
}
