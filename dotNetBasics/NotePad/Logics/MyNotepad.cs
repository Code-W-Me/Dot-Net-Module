using NotePad.Logics.Classes;
using NotePad.Logics.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotePad.Logics
{
    internal class MyNotepad
    {
        private ISpellCheck _checker = null;
        public MyNotepad( ISpellCheck checker)
                {
                    if (checker == null)
                    {
                        _checker = new EnglishSpellChecker();
                    }
                    else
                    {
                        _checker = checker;
                    } 
                }
        public void Cut()
        {
            Console.WriteLine("Cut is Done");
        }
        public void Copy()
        {
            Console.WriteLine("Copy is Done");
        }
        public void paste()
        {
            Console.WriteLine("Paste is Done");
        }
        public void callAllAtOnce()
        {
            Cut();
            Copy();
            paste();
        }
        public void DoSpellCheck()
        {
            _checker.SpellCheck();
        }
    }
}
