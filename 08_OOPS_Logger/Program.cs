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
                Database sobj = factory.GetSomeDatabase(dbch);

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

    public abstract class Database
    {
        //void Insert();
        //void Update();
        //void Delete();

        protected abstract void DoInsert();
        protected abstract void DoUpdate();
        protected abstract void DoDelete();
        protected abstract string GetDatabaseName();

        public Logger _logger = null;
        public Database()
        {
            _logger = Logger.GetLogger();
        }

        // Wrapper Methods
        public void Insert()
        {
            DoInsert();
            _logger.Log($"Insert ops done with {GetDatabaseName()}");
        }
        public void Update()
        {
            DoUpdate();
            _logger.Log($"Update ops done with {GetDatabaseName()}");
        }
        public void Delete()
        {
            DoDelete();
            _logger.Log($"Delete ops done with {GetDatabaseName()}");
        }

    }


    //Factory Design Pattern : Objects Producing Pattern
    public class DatabaseFactory
    {
        public Database GetSomeDatabase(int op)
        {
            Database obj = null;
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
    public class MysqlServer : Database
    {

        //private Logger _logger = null;
        //public MysqlServer()
        //{
        //    _logger = Logger.GetLogger();
        //}

        protected override string GetDatabaseName()
        {
            return "Mysql Server.";
        }

        protected override void DoInsert()
        {
            Console.WriteLine("Insert done in MySql db");
        }

        protected override void DoUpdate()
        {
            Console.WriteLine("Update In Mysql");
            //_logger.Log("Update Oper done with Mysql Server from log");
        }
        protected override void DoDelete()
        {
            Console.WriteLine("Delete In Mysql");
            //_logger.Log("Delete Oper done with Mysql Server from log");
        }

    }
    public class Oracle : Database
    {

        //private Logger _logger = null;
        //public Oracle()
        //{
        //    _logger = Logger.GetLogger();
        //}

        protected override string GetDatabaseName()
        {
            return "Oracle";
        }

        protected override void DoInsert()
        {
            Console.WriteLine("Insert done in Mysql");
            //_logger.Log("Insert Oper done with Oracle from log");
        }
        protected override void DoUpdate()
        {
            Console.WriteLine("Update In Mysql");
            //_logger.Log("Update Oper done with Oracle from log");
        }
        protected override void DoDelete()
        {
            Console.WriteLine("Delete In Mysql");
            //_logger.Log("Delete Oper done with Oracle from log");
        }

    }

    public class MSSql : Database
    {
        //private Logger _logger = null;
        //public MSSql()
        //{
        //    _logger = Logger.GetLogger();
        //}
        protected override string GetDatabaseName()
        {
            return "MSSql";
        }
        protected override void DoInsert()
        {
            Console.WriteLine("Insert done in MSSql");
            //_logger.Log("Insert Oper done with MSSql from log");
        }
        protected override void DoUpdate()
        {
            Console.WriteLine("Update In MSSql");
            //_logger.Log("Update Oper done with MSSql from log");
        }
        protected override void DoDelete()
        {
            Console.WriteLine("Delete In MSSql");
            //_logger.Log("Delete Oper done with Oracle from log");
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

