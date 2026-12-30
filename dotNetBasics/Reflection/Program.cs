using System.Reflection;

namespace Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\yashv\source\repos\dotNetBasics\Cmath\bin\Debug\net10.0\Cmath.dll";

            Assembly assRef = Assembly.LoadFrom(path);
            //public int Add(int a, int b)
            Type [] allType = assRef.GetTypes();
            for(int i = 0; i < allType.Length; i++)
            {
                Type type = allType[i];

                object dynamicallyCreatedObjects = assRef.CreateInstance(type.FullName);
                MethodInfo[] methodInfo = type.GetMethods();

                for(int j = 0; j < methodInfo.Length; j++)
                {
                    string methodSignature = "";
                    MethodInfo method = methodInfo[j];
                    // System.Int32 Add( int a, int b)
                    methodSignature = methodSignature + method.ReturnType.ToString() + " " + method.Name + "(";
                    ParameterInfo[] allparam = method.GetParameters();

                    for (int k = 0; k < allparam.Length; k++)
                    {
                        ParameterInfo currParams = allparam[k];

                        methodSignature = methodSignature + currParams.ParameterType.ToString() + " " + currParams.Name + ",";
                    }
                    methodSignature = methodSignature.TrimEnd(',');
                    methodSignature = methodSignature + ")";
                    Console.WriteLine(methodSignature);

                    object[] inputArguments = new object[allparam.Length];
                    for(int l = 0; l < allparam.Length; l++)
                    {
                        ParameterInfo para = allparam[l];
                        Console.WriteLine($"Enter input value for parameter {para.Name} of type = {para.ParameterType.ToString()}");
                        inputArguments[l] = Convert.ChangeType(Console.ReadLine(), para.ParameterType);

                    }
                    object? result = type.InvokeMember(method.Name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.InvokeMethod, null, dynamicallyCreatedObjects, inputArguments);
                    Console.WriteLine($" Result of {method.Name} = {result.ToString()}");
                }
            }
        }
    }
}
