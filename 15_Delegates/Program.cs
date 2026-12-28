namespace _15_Delegates
{
    public delegate void MyDelegate();
    public delegate void MyDelegate_2(string m);
    public delegate void MyDelegate_3(int id);
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDelegate delobj = new MyDelegate(Show);
            delobj.Invoke();

            MyDelegate del2 = new MyDelegate(Hii);
            del2.Invoke();

            //MyDelegate_2 delobj2 = new MyDelegate_2(Hii);
            //delobj2.Invoke();

            MyDelegate_2 delobj2 = new MyDelegate_2(Greet);
            Console.WriteLine("Enter name");
            string name = Console.ReadLine();
            //delobj2.Invoke(name);
            delobj2(name);                //Both are same, above line is same as below line


            MyDelegate del3 = new MyDelegate(new MyClass().Display);
            del3.Invoke();

            MyDelegate del4 = new MyDelegate(MyClass.Welcome);  //MyClass.Welcome is static method so we can call it directly using class name
            del4.Invoke();

            MyDelegate_3 del5 = new MyDelegate_3(new MyClass().Foo);
            Console.WriteLine("Enter ID");
            int id = int.Parse(Console.ReadLine());  
            del5.Invoke(id);
        } 

        static void Show()
        {
            Console.WriteLine("Hello");
        }

        static void Hii()
        {
            Console.WriteLine("Hi there!");
        }

        static void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }


    public class MyClass
    {
        public void Display()
        {
            Console.WriteLine("Display");
        }

        public void Foo(int id)
        {
            Console.WriteLine($"Foo: id : {id}");
        }
        public static void Welcome()
        {
            Console.WriteLine("Welcome");
        }
    }


}
