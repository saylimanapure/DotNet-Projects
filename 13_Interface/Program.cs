//using System.Runtime.InteropServices;

//namespace _13_Interface
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            //Implicit 
//            Console.WriteLine("1.cold 2.Hot");
//            int ch = Convert.ToInt32(Console.ReadLine());
//            IDrink obj = null;
//            if (ch == 1)
//            {
//                obj = new Colddrink();
//            }
//            else if (ch == 2)
//            {
//                obj = new HotDrink();
//            }
//            obj.GetDrink();
            
//        }
//    }


//    public interface ILogger
//    {
//        public void Log(string message)
//        {
//            Console.WriteLine($"ILogger : Log -{message}");
//        }
//    }

//    public interface IX
//    {
//        int Add (int x,int y);
//        int Sub (int x,int y);
//    }

//    public interface IY
//    {
//        int Add(int x, int y);
//        int Mul(int x, int y);
//    }

//    public class CMath:IX,IY
//    {
//        public int Add(int x, int y)
//        { 
//            return x + y; 
//        }

//        public int Mul(int x, int y)
//        {
//            return x * y;
//        }

//        public int Sub(int x, int y)
//        {
//            return x - y;
//        }
//    }


//    public interface IDrink
//    {
//        void GetDrink();
//    }

//    public class Colddrink : IDrink
//    {
//        public void GetDrink()
//        {
//            Console.WriteLine("Enjoy ur Cold drink...");
//        }
//    }

//    public class HotDrink : IDrink
//    {
//        public void GetDrink()
//        {
//            Console.WriteLine("Enjoy ur Tea...");
//        }
//    }
//}
