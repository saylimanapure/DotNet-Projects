namespace _17_Events_3
{
   
        public delegate void MyResultHandler(int marks);
        internal class Program
        {
            static void Main(string[] args)
            {
                Student student = new Student();

            student._Pass += new MyResultHandler(student.Pass_Student);
            student._Fail += new MyResultHandler(student.Fail_Student);


            Console.WriteLine("Enter the marks of student : ");
                student.marks = Convert.ToInt32(Console.ReadLine());

                //MyResultHandler pass = new MyResultHandler(student.Pass_Student);
                //MyResultHandler fail =  student.Fail_Student;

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
            public event MyResultHandler _Pass;
            public event MyResultHandler _Fail;


        private int _marks;
            public int marks
            {
                set
                {
                    _marks = value;
                    if (_marks > 40)
                    {
                        Pass_Student(_marks);
                        if(_Pass != null)
                        {
                            _Pass(_marks);
                        }
                        _Pass?.Invoke(_marks);

                }
                    else
                    {
                        Fail_Student(_marks);
                        _Fail?.Invoke(_marks);
                }
                }
                get
                {
                    return _marks;
                }

            }

            public void NotifyResult(int marks)
            {
                if (marks > 40)
                {
                   _Pass?.Invoke(marks);
            }
                else
                {
                    _Fail?.Invoke(marks);
            }
            }

            public void NotifyResultViaEmail(int marks)
            {
                if (marks > 40)
                {
                    _Pass?.Invoke(marks);
                }
                else
                {
                    _Fail?.Invoke(marks);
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

            public void EmailResult(int marks)
            {
                Console.WriteLine($"Email Sent : {marks}");
            }
            public void SmsResult(int marks)
            {
                Console.WriteLine($"SMS Sent : {marks}");
            }



        }
    

}
