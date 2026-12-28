using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Collections.Logics.Classes
{
    internal class Books
    {
		private string _bookTitle;
		private string _bookAuther;

		public string Author
		{
			get { return _bookAuther; }
			set { _bookAuther = value; }
		}


		public string Title
		{
			get { return _bookTitle; }
			set { _bookTitle = value; }
		}
		public void getBookDetails()
		{
            Console.WriteLine($"Auther: {Author}, Title: {Title}");
		}


	}
}
