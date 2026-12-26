namespace _08_OOPS_Logger
{
    internal class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("Enter ur Databse choice: 1.Mysql 2.Oracle 3. MS-Sql");
               // String ip = Console.ReadLine();
                int dbch = Convert.ToInt32(Console.ReadLine());

                DatabaseFactory factory = new DatabaseFactory();
                IDatabase sobj = factory.GetSomeDatabase(dbch);

                Console.WriteLine("Enter choice of DBOperation: 1. Insert 2.Update 3.Delete ");
                int opch = Convert.ToInt32(Console.ReadLine());

                switch (opch)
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

    //Factory Design Pattern : Objects Producing Pattern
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
                case 3:
                    obj = new MSSql();
                    break;
                default:
                    Console.WriteLine("Invalid db Choice");
                    break;
            }
            return obj;
        }
    }

    //Single Responsibility Principle
    public class MysqlServer : IDatabase
    {

        private Logger _logger = null;
        public MysqlServer()
        {
            _logger = Logger.GetLogger();
        }


        public void Insert()
        {
            Console.WriteLine("Insert done in Mysql");
            _logger.Log("Insert Oper done with Mysql Server from log");
        }
        public void Update()
        {
            Console.WriteLine("Update In Mysql");
            _logger.Log("Update Oper done with Mysql Server from log");
        }
        public void Delete()
        {
            Console.WriteLine("Delete In Mysql");
            _logger.Log("Delete Oper done with Mysql Server from log");
        }

    }
    public class Oracle : IDatabase
    {

        private Logger _logger = null;
        public Oracle()
        {
            _logger = Logger.GetLogger();
        }
        public void Insert()
        {
            Console.WriteLine("Insert done in Mysql");
            _logger.Log("Insert Oper done with Oracle from log");
        }
        public void Update()
        {
            Console.WriteLine("Update In Mysql");
            _logger.Log("Update Oper done with Oracle from log");
        }
        public void Delete()
        {
            Console.WriteLine("Delete In Mysql");
            _logger.Log("Delete Oper done with Oracle from log");
        }

    }

    public class MSSql : IDatabase
    {
        private Logger _logger = null;
        public MSSql()
        {
            _logger = Logger.GetLogger();
        }
        public void Insert()
        {
            Console.WriteLine("Insert done in MSSql");
            _logger.Log("Insert Oper done with MSSql from log");
        }
        public void Update()
        {
            Console.WriteLine("Update In MSSql");
            _logger.Log("Update Oper done with MSSql from log");
        }
        public void Delete()
        {
            Console.WriteLine("Delete In MSSql");
            _logger.Log("Delete Oper done with Oracle from log");
        }

    }
    //Singleton Design Pattern 
    public class Logger
    {
        private static Logger _logger = new Logger();
        
        private Logger()
        {
            Console.WriteLine("Logger Object gets created ");
        }
        public static Logger GetLogger()
        {
            return _logger;
        }

        public void Log (string message)
        {
            Console.WriteLine($"Logged -{message} at {DateTime.Now.ToString()}");
        }
    }
}

