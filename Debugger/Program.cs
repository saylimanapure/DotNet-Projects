namespace Debugger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("in main file");
            Add(5, 6);
            Mul(5, 6);
            Div(30, 5);
            Sub(34, 30);
        }

        static void Add(int x, int y)
        {
            int c = x + y;
            Console.WriteLine("Addition is : " + c);
        }

        static void Mul(int x, int y)
        {
            int c = x + y;
            Console.WriteLine("Multiplication is : " + c);
        }

        static void Div(int x, int y)
        {
            int c = x / y;
            Console.WriteLine("Division is :" + c);
        }

        static void Sub(int x, int y)
        {
            int c = (x - y);
            Console.WriteLine("subtraction is : " + c);
        }
    }
}
