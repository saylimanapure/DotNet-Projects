namespace _19_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Integer Array

            //int[] numbers = new int[3];
            //numbers[0] = 10;
            //numbers[1] = 20;
            //numbers[2] = 30;

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i].ToString());
            //} 
            #endregion

            #region String
            //string[] names = new string[4];
            //names[0] = "John";
            //names[1] = "Jane";
            //names[2] = "Doe";
            //names[3] = "Smith";

            //for (int i = 0; i < names.Length; i++)
            //{
            //    Console.WriteLine(names[i]);
            //} 
            #endregion

            Emp e = new Emp();
            e.Id = 11;
            e.Name = "Sayli";
            e.Address1 = "Etapalli";
            e.Empdetails();

            Books b = new Books();
            b.Book = "Immortals of Mehula";
            b.Author = "Amish";
            b.Getdetails();

            

        }
    }

    public class Emp
    {
        private int id;
        private string name;
        private string address;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Address1
        {
            get { return address; }
            set {  address = value; }
        }

        public void Empdetails()
        {
            Console.WriteLine($"Id is{id}, Name is {name}, From {address}");
        }
    }


    public class Books
    {
        private string BookTitle;

        public string Book
        {
            get { return BookTitle; }
            set { BookTitle = value; }
        }

        private string BookAuthor;

        public string Author
        {
            get { return BookAuthor; }
            set { BookAuthor = value; }
        }

        public void Getdetails()
        {
            Console.WriteLine($"The Book {BookTitle} is written by {Author} ");
        }

    }







}
