using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Collections.Logics.Classes
{
    internal class Employee
    {

        private int _Id;
        private string _name;
        private string _address;
        [JsonIgnore]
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
        public string getEmpDetails()
        {
            return $"Id: {Id}, name: {name}, address: {address}";
        }


    }
}
