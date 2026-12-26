using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    class Rates
    {
        static readonly int Started = Log("started");

        public static int Rate(int index) => /*[*/new[] { 1, 2 }/*]*/[index];

        public static int Start() => Started;
    }

    static readonly List<string> Entries = new List<string>();

    static int Log(string text)
    {
        Entries.Add(text);
        return Entries.Count;
    }

    static void Main()
    {
        Rates.Rate(0);
        Log("after");
        Rates.Start();
        Check(Entries[0], "after");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
