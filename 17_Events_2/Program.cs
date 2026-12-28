namespace _17_Events_2
{
    public delegate void MyResultHandler(int marks);
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();

            Console.WriteLine("Enter the marks of student : ");
            student.marks = Convert.ToInt32(Console.ReadLine());

            //MyResultHandler pass = new MyResultHandler(student.Pass_Student);
            //MyResultHandler fail = new MyResultHandler(student.Fail_Student);

            //if (student.marks >= 35)
            //{
            //    pass(student.marks);
            //}
            //else
            //{
            //    fail(student.marks);
            //}




        }
    }
    public class Student
    {
        public event MyResultHandler _pass;
        private int _marks;
        public int marks
        {
            set
            {
                _marks = value;
            }
            get
            {
                return _marks;
            }

        }
        public void Pass_Student(int marks)
        {
            Console.WriteLine($"Student passed with {marks} marks !!");
        }
        public void Fail_Student(int marks)
        {
            Console.WriteLine($"Student failed with {marks} marks !!");
        }


    }
}
