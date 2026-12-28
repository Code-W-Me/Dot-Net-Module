using System;
using System.Collections.Generic;
using System.Text;

namespace MultiCastDeligate.Logics.AnnualFunction
{
    internal class AnnualFunctions
    {
        public void Welcome()
        {
            Console.WriteLine("Welcome Everyone");
        }
        public void Host()
        {
            Console.WriteLine("This is the Host, and here are the Event Details");

        }
        public void Guest()
        {
            Console.WriteLine("Guest will have some blah blah ");
        }
        public void VipGuest()
        {
            Console.WriteLine("Vip Guest will have Blah Blah");
        }
        public void Dance()
        {
            Console.WriteLine("Dance Performance");
        }
        public void Music()
        {
            Console.WriteLine("Music Performance");
        }
        public void Dinner()
        {
            Console.WriteLine("Diner is served Jhapat Loo!!");
        }
        public void GoodBye()
        {
            Console.WriteLine("Sayonara minnasai!!");
        }
        public void Packup()
        {
            Console.WriteLine("Finally Done with this sheee");
        }
    }
}
