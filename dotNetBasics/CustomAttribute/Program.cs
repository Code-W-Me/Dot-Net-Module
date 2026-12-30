using Company;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.Serialization;

namespace CustomAttribute
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\yashv\source\repos\dotNetBasics\EmpLib\bin\Debug\net10.0\EmpLib.dll";

            Assembly assRef = Assembly.LoadFrom(path);

            Type[] types = assRef.GetTypes();
            for(int i = 0; i < types.Length; i++)
            {
                Type type = types[i]; // emp

                Attribute[] allAtt = type.GetCustomAttributes().ToArray();
                for(int j=0;j< allAtt.Length; j++)
                {
                    Attribute attr = allAtt[j];
                    if (attr is SerializableAttribute)
                    {
                        Console.WriteLine($"{type.FullName}  is Serializable");
                    }
                    if(attr is CompanyAttribute)
                    {
                        CompanyAttribute c = attr as CompanyAttribute;
                        Console.WriteLine($"this Type : {type.FullName} is Developed and Belongs to {c.CompanyName}");

                    }
                }
                PropertyInfo[] allprop = type.GetProperties();

                for (int k = 0; k < allprop.Length; k++)
                {
                    PropertyInfo prop = allprop[k];

                    Attribute[] allAttribute = prop.GetCustomAttributes().ToArray();
                    
                    for(int l = 0; l < allAttribute.Length; l++)
                    {
                        Attribute attr = allAttribute[l];

                        if(attr is DeveloperAttribute)
                        {
                            DeveloperAttribute d = attr as DeveloperAttribute;
                            Console.WriteLine($" Developer Name = {d.DeveloperName}");
                        }
                    }
                } 
            }
         }
    }
}
