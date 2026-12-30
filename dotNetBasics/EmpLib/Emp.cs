using Company;

namespace EmpLib
{
	[Serializable]
	[Company(CompanyName = "Infosys")]
    public class Emp
    {
		private int _id;
		private string _name;
		private string _address;

        [Developer(DeveloperName = "Rahul")]
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        [Developer(DeveloperName = "piyush")]
        public string name
        {
            get { return _name; }
            set { _name = value; }
        }

        [Developer(DeveloperName ="yash")]
		public string address
		{
			get { return _address; }
			set { _address = value; }
		}

        
        

	}
}
