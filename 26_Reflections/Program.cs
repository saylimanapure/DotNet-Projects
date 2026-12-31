using System.Reflection;

namespace _26_Reflections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            string filePath = @"D:\MS.NET_LAB\C#_demos\25_CMath_Lib\bin\Debug\net10.0\25_CMath_Lib.dll";

            Assembly asm = Assembly.LoadFrom(filePath);

            Type[] allTypes = asm.GetTypes();

            for(int i = 0; i < allTypes.Length; i++)
            {
                Type t = allTypes[i];
                //Console.WriteLine(t);

                object dynamicallyCreatedObject = asm.CreateInstance(t.FullName); 

                MethodInfo[] allMethods = t.GetMethods();

                for (int j = 0; j< allMethods.Length; j++)
                {
                    string methodSignature = "";

                    MethodInfo m = allMethods[j];

                    methodSignature = methodSignature + m.ReturnType.ToString() + " " + m.Name + "(";

                    ParameterInfo[] parameters = m.GetParameters();
                    for(int k = 0; k< parameters.Length; k++)
                    {
                        ParameterInfo currPara = parameters[k];

                        methodSignature = methodSignature + currPara.ParameterType.ToString() + " " + currPara.Name + "(";

                    }
                    methodSignature = methodSignature.TrimEnd(',');
                    methodSignature = methodSignature + ")";
                    //Console.WriteLine("Start Executing");
                    Console.WriteLine(methodSignature);


                    //OBjects Input Params 
                    object[] inputArguments = new object[parameters.Length];

                    for (int l = 0; l < inputArguments.Length; l++)
                    {
                        ParameterInfo para = parameters[l];

                        Console.WriteLine($"Enter ip value for parameter {para.Name} of type = {para.ParameterType.ToString()} ");
                        inputArguments[l] = Convert.ChangeType(Console.ReadLine(), para.ParameterType);

                    }

                    object? result = t.InvokeMember(
                        m.Name,
                        BindingFlags.Public |
                        BindingFlags.Instance |
                        BindingFlags.InvokeMethod,
                        null,
                        dynamicallyCreatedObject,
                        inputArguments
                        );
                    Console.WriteLine($"Result of {m.Name} = {result.ToString()}");
                }
            }
        }
    }
}
