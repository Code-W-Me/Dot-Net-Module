using System;
using System.Collections.Generic;
using System.Text;

namespace Interface.Interfaces
{
    internal interface ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Logging : Log - {message}");
        }
    }
}
