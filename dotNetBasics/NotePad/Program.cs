using NotePad.Logics;
using NotePad.Logics.CheckerFactory;
using NotePad.Logics.Classes;
using NotePad.Logics.Interfaces;

namespace NotePad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyNotepad note = new MyNotepad(null);
            //note.Cut();
            //note.Copy();
            //note.paste();
            SpellCheckerFactory fact = new SpellCheckerFactory();
            ISpellCheck germanCheker = fact.GetSomeSpellChecker("ger");
            MyNotepad note2 = new MyNotepad(germanCheker);
            //note2.Cut();
            //note2.Copy();
            //note2.paste();
            //note2.callAllAtOnce();
            //note2.DoSpellCheck();

            ISpellCheck spanishChecker = fact.GetSomeSpellChecker("spa");
            MyNotepad note3 = new MyNotepad(spanishChecker);
            note3.callAllAtOnce();
            note3.DoSpellCheck();
            ISpellCheck kilngonChecker = fact.GetSomeSpellChecker("kli");
            MyNotepad note4 = new MyNotepad(kilngonChecker);
            note4.callAllAtOnce();
            note4.DoSpellCheck();
        }
    }
}
