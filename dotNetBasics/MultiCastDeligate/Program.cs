using MultiCastDeligate.Logics.AnnualFunction;

namespace MultiCastDeligate
{
    public delegate void MyDelegate();
    internal class Program
    {

        static void Main(string[] args)
        {
            
            
            AnnualFunctions anFun = new AnnualFunctions();
            Console.WriteLine("Is VIP Guest is Here: " );
            Boolean ishere = Convert.ToBoolean(Console.ReadLine());
            // multi cast delegate
            MyDelegate del = new MyDelegate(anFun.Welcome);
            del += anFun.Host;
            del += anFun.Guest;
            if (ishere)
            {
                del += anFun.VipGuest;
            }
            else
            {
                del -= anFun.VipGuest;
            }
            del += anFun.Dance;
            del += anFun.Music;
            del += anFun.Dinner;
            del += anFun.GoodBye;
            del += anFun.Packup;
            del.Invoke();

       

    }
    }
}
