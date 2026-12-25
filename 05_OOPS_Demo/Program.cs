namespace _05_OOPS_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("Enter ur Databse choice: 1.Mysql 2.Oracle ");
                String ip = Console.ReadLine();
                int dbch = Convert.ToInt32(ip);

                DatabaseFactory factory = new DatabaseFactory();
                IDatabase sobj = factory.GetSomeDatabase(dbch);

                Console.WriteLine("Enter choice of DBOperation: 1. Insert 2.Update 3.Delete ");
                int opch = Convert.ToInt32(Console.ReadLine());

                switch (dbch)
                {
                    case 1:
                        sobj.Insert();
                        break;
                    case 2:
                        sobj.Update();
                        break;
                    case 3:
                        sobj.Delete();
                        break;
                    default:
                        Console.WriteLine("Invalid db Operation Choice");
                        break;
                }


                Console.WriteLine("Do u want to continue ? y/n");
                String ynch = Console.ReadLine().ToLower();

                if (ynch == "n")
                {
                    break;
                }
            }
        }
    }

    public interface IDatabase
    {
        void Insert();
        void Update();
        void Delete();
    }

    public class DatabaseFactory
    {
        public IDatabase GetSomeDatabase(int op)
        {
            IDatabase obj = null;
            switch (op)
            {
                case 1:
                    obj = new MysqlServer();
                    break;
                case 2:
                    obj = new Oracle();
                    break;
                default:
                    Console.WriteLine("Invalid db Choice");
                    break;
            }
            return obj;
        }
    }

    public class MysqlServer : IDatabase 
    {
        public void Insert()
        {
            Console.WriteLine("Insert done in Mysql");
        }
        public void Update()
        {
            Console.WriteLine("Update In Mysql");
        }
        public void Delete()
        {
            Console.WriteLine("Delete In Mysql");
        }
    
}
    public class Oracle : IDatabase
    {
        public void Insert()
        {
            Console.WriteLine("Insert done in Mysql");
        }
        public void Update()
        {
            Console.WriteLine("Update In Mysql");
        }
        public void Delete()
        {
            Console.WriteLine("Delete In Mysql");
        }

    }
}
