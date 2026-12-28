namespace _16_MulticastDel
{
    public delegate void MyEventHandler();
    internal class Program
    {
        static void Main(string[] args)
        {

            AnnualFunction af = new AnnualFunction();

            Console.WriteLine("Is Special Guest Present");
            bool ishere = Convert.ToBoolean(Console.ReadLine());

            //MULTICAST DELEGATE
            MyEventHandler del1 = new MyEventHandler(af.Welcome);

            del1 += af.Host;
            del1 += af.Guest;
            if(ishere)
            {
                del1 += af.SpecialGuest;
            }
            else
            {
                del1 -= af.SpecialGuest;
            }
            //del1 += af.SpecialGuest;
            del1 += af.DancePerformance;
            del1 += af.DinnerParty;
            del1 += af.VoteOfThanks;
            del1 += af.PackUp;
            del1.Invoke();

        }
    }

    public class AnnualFunction
            {
        public void Welcome()
        {
            Console.WriteLine("Welcome to event");
        }
        public void Host()
        {
            Console.WriteLine("Anchoring the event");
        }
        public void Guest()
        {
            Console.WriteLine("Guest is giving speech");
        }
        public void SpecialGuest()
        {
            Console.WriteLine("Special Guest speech");
        }
        public void DancePerformance()
        {
            Console.WriteLine("Dancing childrens");
        }
        public void DinnerParty()
        {
            Console.WriteLine("Enjoying Dinner");
        }
        public void VoteOfThanks()
        {
            Console.WriteLine("Thank you for attending the event");
        }
        public void PackUp()
        {
            Console.WriteLine("Finally Packing up the event");
        }
    }
}
