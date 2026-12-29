using System;
using System.Collections.Generic;
using System.Text;

namespace Collections.Logics.Classes
{
    internal class Employee
    {

        private int _Id;
        private string _name;
        private string _address;

        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
       

        public string name
        {
            get { return _name; }
            set { _name = value; }
        }
        

        public string address
        {
            get { return _address; }
            set { _address = value; }
        }
        public void getEmpDetails()
        {
            Console.WriteLine($"Id: {Id}, name: {name}, address: {address}");
        }


    }
}
