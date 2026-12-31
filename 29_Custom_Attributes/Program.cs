using _27_CompanyAttr_Lib;
using System.Reflection;
using System.Text.Json.Serialization;

namespace _29_Custom_Attributes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\MS.NET_LAB\C#_demos\28_Emp_Lib\bin\Debug\net10.0\28_Emp_Lib.dll";

            Assembly asm = Assembly.LoadFrom(path);
            Type[] types = asm.GetTypes();

            for(int i = 0;i<types.Length; i++)
            {
                Type type = types[i];

                Attribute[] allattributes = type.GetCustomAttributes().ToArray();

                for(int j = 0;j< allattributes.Length;j++)
                {
                    Attribute attr = allattributes[j];
                    if(attr is SerializableAttribute)
                    {
                        Console.WriteLine($"Type{type.FullName} is Serializable");
                    }
                    if(attr is CompanyAttribute)
                    {
                        CompanyAttribute c = attr as CompanyAttribute;
                        Console.WriteLine($"This type : {type.FullName} is developed belongs to {c.CompanyName}");
                    }
                }

                PropertyInfo[] allProperties = type.GetProperties();

                for(int j=0;j<allProperties.Length;j++)
                {
                    PropertyInfo prop = allProperties[j];

                    Attribute[] allAttributes2 = prop.GetCustomAttributes().ToArray();
                    for(int k = 0;k< allAttributes2.Length;k++)
                    {
                        Attribute attr = allAttributes2[k];
                        if(attr is DeveloperAttribute)
                        {
                            DeveloperAttribute d = attr as DeveloperAttribute;
                            Console.WriteLine($"Developer name ={d.DeveloperName}");
                        }
                    }
                }
            }
        }
    }
}
