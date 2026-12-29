namespace _20_Generics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath cMath = new CMath();

            #region OldDemo
            //int p = 10; 
            //int q = 20;
            //Console.WriteLine($"Before Swapping p={p}, q={q}");
            //cMath.Swap(p, q);
            //Console.WriteLine($"After Swapping p={p}, q={q}");

            //string str1 = "Hello";
            //string str2 = "Sayli !!!";
            //Console.WriteLine($"Before Swapping :{str1} {str2}");
            //cMath.Swap(ref str1, ref str2);
            //Console.WriteLine($"After Swapping :{str1} {str2}"); 
            #endregion

            #region Generics & PassByREf
            //int p = 10;
            //int q = 20;
            //Console.WriteLine($"Before Swapping: p={p}, q={q}");
            //cMath.Swap<int>(ref p, ref q);
            //Console.WriteLine($"After Swapping: p={p}, q={q}"); 
            #endregion

            #region DynamicDemo
            ////DYNAMIC METHOD => here we dont know the datatype what is going to add so we use dynamic as
            ////keyword in the method itself so that any type of values can be accepted
            //int n1 = 10;
            //int n2 = 20;
            //int sum = cMath.Add<int>(n1, n2);
            //Console.WriteLine($"Sum: {sum}");

            //double d1 = 10.5;
            //double d2 = 20.5;
            //double sum1 = cMath.Add<double>(d1, d2);
            //Console.WriteLine($"Sum: {sum1}"); 
            #endregion

            #region IN OUT Keyword
            //double radius = 5;
            //double area, circumference;
            //Console.WriteLine($"Radius: {radius}");
            //cMath.Calculate(radius, out area, out circumference);
            //Console.WriteLine($"Area: {area}");
            //Console.WriteLine($"Circumference: {circumference}"); 
            #endregion

            #region Tuples
            //string names = "Sayli Manapure";
            //var(fnm, lnm) = cMath.GetFullName(names);
            //Console.WriteLine($"Hello, {fnm} {lnm}!"); 
            #endregion

            string[] nm = new string[] { "Sayli", "Rutuja", "Sakshi", "Pooja" };
            cMath.GrretPlayers(4,nm);
            cMath.GrretPlayers(1, "Sayli");
            cMath.GrretPlayers(2, "Sayli", "Rutuja");
            cMath.GrretPlayers(3, "Sayli", "Rutuja", "Sakshi");



        }
    }

    public class CMath
    {
        //GENERIC METHOD
        public void Swap<T>(ref T a, ref T b)
        {
            T temp;
            temp = a;
            a = b;
            b = temp;
        }

        //DYNAMIC METHOD
        public T Add<T>(T a, T b)
        {
            dynamic x1 = a;
            dynamic x2 = b;

            return x1 + x2;
        }

        public void Calculate(in double radius, out double area, out double circumference)
        {
            area = 3.14 * radius * radius;
            circumference = 2 * 3.14 * radius;
        }

        public void Swap(int x, int y)
        {
            int temp;
            temp = x;
            x = y;
            y = temp;
        }
        public void Swap(ref string x, ref string y)
        {
            string temp;
            temp = x;
            x = y;
            y = temp;
        }
        public void Swap(ref double x, ref double y)
        {
            double temp;
            temp = x;
            x = y;
            y = temp;
        }

        public (string fnm, string lnm) GetFullName(string fullname)
        {
            string[] names = fullname.Split(' ');
            string firstName = names[0];
            string lastName = names[1]; 
            return (firstName, lastName);

        }

        public void GrretPlayers(int x,params string[] player_names)
        {
            Console.WriteLine($"X ={x}");
            for(int i = 0; i < player_names.Length; i++)
            {
                Console.WriteLine($"Hello {player_names[i]}");
            }
        }


    }
}
