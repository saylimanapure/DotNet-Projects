using System.Runtime.Serialization.Formatters.Binary;

namespace _23_BinarySerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp();
            emp.Id = 1;
            emp.Name = "Sayli";
            emp.Address = "Pune";

            string filePath = @"D:\MS.NET_LAB\C#_demos\23_BinarySerialization\Data\emp.txt";

            FileStream fs = null;

            #region Serialize
            //SERIALIZE
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            }

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, emp);

            fs.Close();
            Console.WriteLine("done"); 
            #endregion


            //DESERIALIZE
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exist");
            }

            BinaryFormatter bf = new BinaryFormatter();
            Emp e = bf.Deserialize(fs) as Emp;

            fs.Close();

            Console.WriteLine($"{e.Id},{e.Name},{e.Address}");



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
