using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    class Flag(bool value)
    {
        public static implicit operator bool(Flag flag) => Note("convert", flag.Value);
        public bool Value => value;
    }

    static void Run(bool a, Flag b)
    {
        /*|*/if (a)
        {
            if (b)
            {
                Log.Add("body");
            }
        }
    }

    static bool Note(string name, bool value)
    {
        Log.Add(name);
        return value;
    }

    static void Main()
    {
        Run(true, new Flag(true));
        Run(false, new Flag(true));
        Check(string.Join(",", Log), "convert,body");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
