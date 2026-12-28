namespace _06_OOPS_DesignPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("Enetr your report choice: 1. PDF, 2. DOCX, 3. Excel, 4. JSON, 5. CSV");
                int rCh = Convert.ToInt32(Console.ReadLine());

                ReportFactory factory = new ReportFactory();
                Report someReport = factory.GetSomeReportObj(rCh);
                someReport.GenerateReport();

                Console.WriteLine("Do you wan tot continue? y/n :");
                string ynChoice = Console.ReadLine().ToLower();
                if (ynChoice == "n")
                {
                    break;
                }
            }

        }
    }

    public abstract class Report
    {
        protected abstract void Parse();
        protected abstract void Validate();
        protected abstract void Save();

        public virtual void GenerateReport()
        {
            Parse();
            Validate();
            Save();
        }
    }

    public abstract class SpecialReport : Report
    {
        protected abstract void ReValidate();
        public sealed override void GenerateReport()
        {
            Parse();
            Validate();
            ReValidate();
            Save();
        }
    }

    public class ReportFactory
    {
        public Report GetSomeReportObj(int ch)
        {
            Report someReport = null;
            switch (ch)
            {
                case 1:
                    someReport = new PDF();
                    break;
                case 2:
                    someReport = new DocX();
                    break;
                case 3:
                    someReport = new Excel();
                    break;
                case 4:
                    someReport = new JSON();
                    break;
                case 5:
                    someReport = new CSV();
                    break;
                default:
                    Console.WriteLine("Invalid report selection!");
                    break;
            }
            return someReport;
        }
    }

    public class PDF : Report
    {
        protected override void Parse()
        {
            Console.WriteLine("PDF parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("PDF validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("PDF saved!");
        }

    }

    public class DocX : Report
    {
        protected override void Parse()
        {
            Console.WriteLine("DocX parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("DocX validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("DocX saved!");
        }

    }

    public class Excel : Report
    {
        protected override void Parse()
        {
            Console.WriteLine("Excel parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("Excel validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("Excel saved!");
        }

    }

    public class JSON : SpecialReport
    {
        protected override void Parse()
        {
            Console.WriteLine("JSON parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("JSON validated!");
        }
        protected override void ReValidate()
        {
            Console.WriteLine("JSON re -validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("JSON saved!");
        }

    }

    public class CSV : SpecialReport
    {
        protected override void Parse()
        {
            Console.WriteLine("CSV parsed!");
        }
        protected override void Validate()
        {
            Console.WriteLine("CSV validated!");
        }
        protected override void ReValidate()
        {
            Console.WriteLine("CSV re -validated!");
        }
        protected override void Save()
        {
            Console.WriteLine("CSV saved!");
        }
    }

}
