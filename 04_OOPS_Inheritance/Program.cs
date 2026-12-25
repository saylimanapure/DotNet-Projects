namespace _04_OOPS_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Base obj = new Base();
            obj.Show();
            obj.Hide();
            obj.Greet("Sayli");

            Derived obj1 = new Derived();
            obj1.Greet("Sayli");

            Base b = new Derived();
            b.Show();
            b.Greet("Sayli");

            

        }
    }

    public class Base
    {
        public void Show()
        {
            Console.WriteLine("1 Show from base");
        }
        public void Hide()
        {
            Console.WriteLine("2 Hide From Base");
        }
        public virtual void Greet(string name)
        {
            Console.WriteLine($"Helloo.. from base{name}!");
        }
    }


    public class Derived : Base
    {
        public void Show()
        { 
            Console.WriteLine("Show from derived");
        }

        public override void Greet(string name)
        {
            Console.WriteLine($"Hii ...from derived to {name}");
        }
        

        


    }



}
