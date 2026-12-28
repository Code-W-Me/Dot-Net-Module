using Interface.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;


namespace Interface
{
    internal class CMath : ILogger, IY, IX
    {
        int IY.Add(int a, int b)
        {
            return a + b;
        }

        int IY.Mult(int a, int b)
        {
            return a * b;
        }

        int IX.Add(int a, int b)
        {
            return a + b;
        }

        int IX.Sub(int a, int b)
        {
            return a - b;
        }
        void ILogger.Log(string message)
        {
            Console.WriteLine($"CMath : Log - {message}");
        }
    }
}
