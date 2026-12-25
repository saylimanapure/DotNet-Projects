namespace _07_StringInterpolation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            Console.WriteLine("Enter no.");
            int n = Convert.ToInt32(Console.ReadLine());
            Type noType = n.GetType();
            Console.WriteLine(noType.ToString());



            Console.WriteLine("Enter double no/salary");
            double salary = Convert.ToDouble(Console.ReadLine());

            Type salType = salary.GetType();
            Console.WriteLine(salType.ToString());

            Console.WriteLine("Is Active : true/false");
            bool isActive = Convert.ToBoolean(Console.ReadLine());
            Type isActiveType = isActive.GetType();
            Console.WriteLine(isActiveType.ToString());

            String str = string.Format("No : {0}, Salary : {1} , isActive :{2}",n, salary,isActive);
            Console.WriteLine(str);

            Console.WriteLine($"No : {n}, Salary : {salary},isActive :{isActive}");
        }
    }
}
