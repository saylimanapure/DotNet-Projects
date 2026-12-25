using _02_DotnetCoreTemplate.Logics;
using Microsoft.VisualBasic;
using System.Threading.Channels;

namespace _02_DotnetCoreTemplate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Emp obj1 = new Emp();
            obj1.Hello();

            // Myclass obj = new Myclass();
            // obj.Greet();
            Greet();

            
        }
        public static void Greet()
        {
            Console.WriteLine("From MyClass");
        }


    }
    public class Myclass
    { 
       
       
    }

}
