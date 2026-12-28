using System.Collections;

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
           // e.Empdetails();

            Books b = new Books();
            b.Book = "Immortals of Mehula";
            b.Author = "Amish";
            // b.Getdetails();

            #region ArrayList
            //ArrayList arr = new ArrayList();
            //arr.Add(10);
            //arr.Add("Hello");
            //arr.Add(20.5);
            //arr.Add(true);
            //arr.Add(e);
            //arr.Add(b);

            //for (int i = 0; i < arr.Count; i++)
            //{
            //    if (arr[i] is int)
            //    {
            //        //UNBOXING
            //        int x = Convert.ToInt32(arr[i]);
            //        Console.WriteLine(x);
            //    }
            //    if (arr[i] is string)
            //    {
            //        string s = Convert.ToString(arr[i]);
            //        Console.WriteLine(s);
            //    }
            //    if (arr[i] is double)
            //    {
            //        //UNBOXING
            //        double d = Convert.ToDouble(arr[i]);
            //        Console.WriteLine(d);
            //    }
            //    if (arr[i] is bool)
            //    {
            //        //UNBOXING
            //        bool b1 = Convert.ToBoolean(arr[i]);
            //        Console.WriteLine(b1);
            //    }
            //    if (arr[i] is Emp)
            //    {
            //        Emp e1 = arr[i] as Emp;
            //        e1.Empdetails();
            //    }
            //    if (arr[i] is Books)
            //    {
            //        Books b2 = arr[i] as Books;
            //        b2.Getdetails();
            //    }

            //}

            #endregion

            #region Stack & Queue
            //Stack st = new Stack();
            //st.Push(10);
            //st.Push(20);
            //st.Push(30);
            //st.Push(40); 
             
            //int length = st.Count;
            //for (int i = 0; i < length; i++)
            //{
            //    Console.WriteLine(st.Pop());
            //}
            //Console.WriteLine("====================");
            //Queue q = new Queue();
            //q.Enqueue(10);
            //q.Enqueue(20);
            //q.Enqueue(30);

            //int len = q.Count;
            //for (int i = 0; i < len; i++)
            //{
            //    Console.WriteLine(q.Dequeue());
            //}

            #endregion

            Hashtable ht = new Hashtable();
            ht.Add(1, 10);
            ht.Add(2, 20);
            ht.Add(3, 30);
            ht.Add(4, 40);
            ht.Add(5, 50);
            ht[4] = 55;

            for(int i = 0; i < ht.Count; i++)
            {
                Console.WriteLine(ht[i]);
            }
            foreach(var key in ht.Keys)
            {
                Console.WriteLine($"Key is {key} and Value is {ht[key]}");
            }

            foreach(var value in ht.Values)
            {
                Console.WriteLine($"Value is {value}");
            }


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
