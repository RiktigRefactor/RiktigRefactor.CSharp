using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    struct Fancy(string name, bool value)
    {
        public static bool operator true(Fancy operand) => Note("true " + operand.Name, operand.Value);
        public static bool operator false(Fancy operand) => Note("false " + operand.Name, !operand.Value);
        public static Fancy operator &(Fancy left, Fancy right) => new(left.Name + right.Name, left.Value & right.Value);
        public string Name => name;
        public bool Value => value;
    }

    static void Run(dynamic a, dynamic b)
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
        Run(new Fancy("a", true), new Fancy("b", true));
        Check(string.Join(",", Log), "true a,true b,body");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
