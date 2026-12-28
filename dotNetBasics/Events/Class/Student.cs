using System;
using System.Collections.Generic;
using System.Text;

namespace Events.Class
{
    internal class Student
    {
        public event MyResultHandler _Pass;
        public event MyResultHandler _Fail;

        private int _Marks;

        public int Marks
        {
            get { return _Marks; }
            set { _Marks = value; }
        }
        public void NotifyResult(int marks)
        {
            if(marks > 40)
            {
                _Pass?.Invoke(marks);
            }
            else
            {
                _Fail?.Invoke(marks);
            }
        }
        public void Pass_Stud(int marks)
        {
            Console.WriteLine($"Congratulations! you have passed with {marks} Marks!!");
        }
        public void Fail_Stud(int marks)
        {
            Console.WriteLine($"Better Luck Next Time, You have Failed with {marks} marks!!");
        }
    }

    
}
