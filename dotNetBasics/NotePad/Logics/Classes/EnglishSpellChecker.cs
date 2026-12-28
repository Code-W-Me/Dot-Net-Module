using NotePad.Logics.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotePad.Logics.Classes
{
    internal class EnglishSpellChecker : ISpellCheck
    {


        public void SpellCheck()
        {
            Console.WriteLine("English Spell Checking Done.");
        }
    }
    internal class GermanSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("German Spell Checking Done.");
        }
    }
    internal class SpanishSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spanish Spell Checking Done.");
        }
    }
    internal class KlingonSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Klingon Spell Checking Done.");
        }
    }
}
