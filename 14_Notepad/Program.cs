namespace _14_Notepad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Notepad notepad = new Notepad(null);
            notepad.Cut();
            notepad.Copy();
            notepad.Paste();
            notepad.DoSpellCheck();
            //Notepad notepad2 = new Notepad("gr");
            //notepad2.DoSpellCheck();

            //Notepad notepad3 = new Notepad("sp");
            //notepad3.DoSpellCheck();

        }
    }


    public class Notepad
    {
        private ISpellCheck _chekker = null;

        public Notepad(ISpellCheck chekker)
        {
           if(_chekker == null)
            {
                _chekker = new EnglishSpellChecker();

            }
           else
            {
                _chekker = chekker;
            }

        }

        

        public void Cut()
        {
            Console.WriteLine("Cut");
        }
        public void Copy()
        {
            Console.WriteLine("Copy");
        }
        public void Paste()
        {
            Console.WriteLine("Paste");
        }

        public void DoSpellCheck()
        {
            _chekker.SpellCheck();
        }
    }




    public interface ISpellCheck
    {
        void SpellCheck();
    }

    public class SpellCheckerFactory
    {
        public ISpellCheck GetSomeSpellChecker(string lang)
        {
           ISpellCheck _somechecker = null;
            switch (lang)
            {
                case "English":
                    _somechecker = new EnglishSpellChecker();
                    break;
                case "German":
                    _somechecker = new GermanSpellChecker();
                    break;
                case "Spanish":
                    _somechecker = new SpanishSpellChecker();
                    break;
                case "Klingon":
                    _somechecker = new KlingonSpellChecker();
                    break;
                case "Hindi":
                    _somechecker = new HindiSpellChecker();
                    break;
                default:
                    _somechecker = new EnglishSpellChecker();
                    break;
            }
            return _somechecker;

        }
    }

    public class EnglishSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell check in English");
        }
    }

    public class  GermanSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell check in German");
        }

    }

    public class SpanishSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell check in Spanish");
        }
    }

    public class KlingonSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell check in Klingon");
        }
    }

    public class HindiSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell check in Hindi");
        }
    }

}
