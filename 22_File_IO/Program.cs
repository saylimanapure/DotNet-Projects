namespace _22_File_IO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\MS.NET_LAB\C#_demos\22_File_IO\Data\data1.txt";

            FileStream fs = null;

            Emp emp = new Emp();
            emp.Id = 101;
            emp.Name = "John";
            emp.Address = "New York";

            #region StreamWriter
            //if(File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //}

            //StreamWriter writer = new StreamWriter(fs);
            //writer.WriteLine("Good Morning");
            //writer.WriteLine("First file created by file io");

            //writer.Write(emp);
            //writer.Flush();
            //writer.Close();
            //fs.Close();

            //Console.WriteLine("Done"); 
            #endregion

            if(File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("file does not exist");
            }

            StreamReader reader = new StreamReader(fs);
            string data = reader.ReadToEnd();

            reader.Close();
            fs.Close();

            Console.WriteLine(data);
        }
    }



    public class Emp
    {
        private int _Id;

        private string _Name;

        private string _Address;

        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }



        

    }
}
