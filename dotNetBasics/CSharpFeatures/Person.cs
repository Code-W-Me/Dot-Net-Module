namespace CSharpFeatures
{
    internal class Person
    {
		private int _Pid;
		private string _City;
		private long _Phno;

		public long pNumber
		{
			get { return _Phno; }
			set { _Phno = value; }
		}

		public string City
		{
			get { return _City; }
			set { _City = value; }
		}

		public int Pid
		{
			get { return _Pid; }
			set { _Pid = value; }
		}

	}
}