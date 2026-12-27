using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace _13_Interface
{
    internal class Explicit
    {
         static void Main(string[] args)
        {
            Logger obj = new Math();
            obj.Log("hello");

            Math math = new Math();

            IXX xobj = new Math();
            Console.WriteLine($"Add = {xobj.Add(2, 3)}, Sub = {xobj.Sub(8, 5)}");

            IYY yobj = new Math();
            Console.WriteLine($" Add = {yobj.Add(3,4)}, Mul={yobj.Mul(7,6)}");
        }
        

    }


    public interface Logger
    {
        public void Log(string message)
        {
            Console.WriteLine($"ILogger : Log - {message}");
        }
    }

    public interface IXX
    {
        int Add(int x, int y);
        int Sub(int x, int y);
    }

    public interface IYY
    {
        int Add(int x, int y);
        int Mul(int x, int y);
    }


    public class Math : IXX, IYY, Logger
    {
        int IXX.Add(int x, int y)
        {
            return x + y + 100;
        }
        int IYY.Add(int x, int y)
        {
            return x + y ;
        }
        int IYY.Mul(int x, int y)
        {
            return x * y;
        }

        int IXX.Sub(int x, int y)
        {
            return (x - y);
        }

        void Logger.Log(string message)
        {
            Console.WriteLine($"CMath : Log - {message}");
        }

    }


   
}
