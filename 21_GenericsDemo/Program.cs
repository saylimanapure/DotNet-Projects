namespace _21_GenericsDemo
{
    public delegate void MyDelegate<T>(T x);
    public delegate R MyDelegate2<P, Q, R, S>(P a, Q b, R c, S d);

    internal class Program
    {
        static void Main(string[] args)
        {
            Demo demo = new Demo();

            #region Arguments
            ////DEFAULT ARGUMENTS
            //demo.Greet("Sayli", "Manapure");

            ////POSITIONAL ARGUMENTS
            //demo.Greet("Sayli", "Manapure", "Mumbai"); 
            #endregion

            #region Generic Delegate
            //MyDelegate<string> del1 = new MyDelegate<string>(demo.Show);
            //del1("Sayli Manapure");

            //MyDelegate2<string,int,bool,double> del2 = new MyDelegate2<string, int, bool, double>(demo.Display);
            //bool result = del2("Sayli", 25, true, 3.14);
            //Console.WriteLine($"Result: {result}); 

            #endregion

            Emp emp1 = new Emp();
            emp1.Id = 11;
            emp1.Name = "Hugh Jackman";
            emp1.Address = "NYC";


            Emp emp2 = new Emp();
            emp2.Id = 12;
            emp2.Name = "Hugh Grant";
            emp2.Address = "New Jersey";


            Emp emp3 = new Emp();
            emp3.Id = 13;
            emp3.Name = "Tom Ellise";
            emp3.Address = "London";


            Books book1 = new Books();
            book1.Author = "Amish";
            book1.Title = "Immortals of Meluha";

            Books book2 = new Books();
            book2.Author = "Yashwant Kanetkar";
            book2.Title = "Let Us C++";

            #region LIST
            //List<int> lstnum = new List<int>();

            //    lstnum.Add(10);
            //    lstnum.Add(20);
            //    lstnum.Add(30);
            //    lstnum.Add(40);

            //    for (int i = 0; i < lstnum.Count; i++)
            //    {
            //    Console.WriteLine(lstnum[i].ToString());
            //    }

            //List <Emp> lstEmp = new List<Emp>();
            //     lstEmp.Add(emp1);
            //     lstEmp.Add(emp2);
            //     lstEmp.Add(emp3);
            //     for (int i = 0; i < lstEmp.Count; i++)
            //     {
            //    Console.WriteLine(lstEmp[i].GetEmpDetails());
            //     }

            //List <Books> lstBook = new List<Books>();
            //    lstBook.Add(book1);
            //    lstBook.Add(book2);

            //    foreach(Books book in lstBook)
            //    {
            //    book.GetBookDetails();
            //    } 
            #endregion

            Dictionary<int, Emp> dt = new Dictionary<int, Emp>();
            dt.Add(1,emp1);
            dt.Add(2, emp2);
            dt.Add(3, emp3);

            foreach(int key in dt.Keys)
            {
                Console.WriteLine($"Key: {key}");
                Emp emp = dt[key];
                Console.WriteLine($"Value: {emp.GetEmpDetails()}");
            }

        }
    }



        
    

    public class Demo
    {
        public void Show<T>(T arg)
        {
            Console.WriteLine($"Show: {arg}");
        }
        public R Display<P,Q,R,S>(P a,Q b,R c,S d)
        {
            Console.WriteLine($"Display: {a}, {b}, {d}");
            return c;
        }
        public void Greet(string fnm,string lnm,string city ="Etapalli")
        {
            Console.WriteLine($"Hello, {fnm} {lnm} from {city}!");
        }

    }

    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }


        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }


        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        public string GetEmpDetails()
        {
            //Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
            return $"Id: {Id}, Name: {Name}, Address: {Address}";
        }
    }

    public class Books
    {
        private string _BookTitle;
        private string _BookAuthor;

        public string Author
        {
            get { return _BookAuthor; }
            set { _BookAuthor = value; }
        }


        public string Title
        {
            get { return _BookTitle; }
            set { _BookTitle = value; }
        }
        public void GetBookDetails()
        {
            Console.WriteLine($"Author: {Author}, Book Title: {Title}");
        }
    }
}
