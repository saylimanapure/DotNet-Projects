//namespace _05_OOPS_Demo
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {

//            while (true)
//            {
//                console.writeline("enter ur databse choice: 1.mysql 2.oracle ");
//                string ip = console.readline();
//                int dbch = convert.toint32(ip);


//                switch (dbch)
//                {
//                    case 1:
//                        MysqlServer mysql = new MysqlServer();

//                        Console.WriteLine("Enter choice of DBOperation: 1. Insert 2.Update 3.Delete ");
//                        int opch = Convert.ToInt32(Console.ReadLine());

//                        switch(opch)
//                        {
//                            case 1:
//                                mysql.Insert();
//                                break;
//                            case 2:
//                                mysql.Update();
//                                break;
//                            case 3:
//                                mysql.Delete();
//                                break;
//                            default:
//                                Console.WriteLine("Invalid db Operation Choice");
//                                break;
//                        }

//                        break;

//                    case 2:
//                        Oracle or = new Oracle();

//                        Console.WriteLine("Enter choice of DBOperation: 1. Insert 2.Update 3.Delete ");
//                        int opch1 = Convert.ToInt32(Console.ReadLine());

//                        switch (opch1)
//                        {
//                            case 1:
//                                or.Insert();
//                                break;
//                            case 2:
//                                or.Update();
//                                break;
//                            case 3:
//                                or.Delete();
//                                break;
//                            default:
//                                Console.WriteLine("Invalid db Operation Choice");
//                                break;
//                        }

//                        break;

//                    default:
//                        Console.WriteLine("Invalid choice of database");
//                        break ;

//                }

//                Console.WriteLine("Do u want to continue ? y/n");
//                String ynch = Console.ReadLine().ToLower();

//                if (ynch == "n")
//                {
//                    break;
//                }


//            }



//        }
//    }

//    public class MysqlServer
//    {
//        public void Insert()
//        {
//            Console.WriteLine("Insert done in Mysql");
//        }
//        public void Update()
//        {
//            Console.WriteLine("Update In Mysql");
//        }
//        public void Delete()
//        {
//            Console.WriteLine("Delete In Mysql");
//        }
//    }
//    public class Oracle
//    {
//        public void Insert()
//        {
//            Console.WriteLine("Insert done in Mysql");
//        }
//        public void Update()
//        {
//            Console.WriteLine("Update In Mysql");
//        }
//        public void Delete()
//        {
//            Console.WriteLine("Delete In Mysql");
//        }

//    }
//}
