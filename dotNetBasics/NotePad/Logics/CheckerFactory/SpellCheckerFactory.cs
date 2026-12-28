using NotePad.Logics.Classes;
using NotePad.Logics.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotePad.Logics.CheckerFactory
{
    internal class SpellCheckerFactory 
    {
        public ISpellCheck GetSomeSpellChecker(string lang)
        {
            ISpellCheck spellChecker = null;
            switch (lang)
            {
                case "eng" :
                    spellChecker = new EnglishSpellChecker();
                    break;
                case "ger" :
                    spellChecker = new GermanSpellChecker();
                    break;
                case "spa" :
                    spellChecker = new SpanishSpellChecker();
                    break;
                case "kli" :
                    spellChecker = new KlingonSpellChecker();
                    break;
                default:
                    spellChecker = new EnglishSpellChecker();
                     break;
            }
            return spellChecker;
        }
    }
}
