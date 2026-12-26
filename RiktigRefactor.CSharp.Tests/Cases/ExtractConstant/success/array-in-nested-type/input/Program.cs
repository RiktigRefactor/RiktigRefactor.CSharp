using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    class Inner
    {
        public static int Next(int index) => /*[*/new[] { 3, 5 }/*]*/[index];
    }

    static readonly DateTime Started = DateTime.Now;

    static void Main() => Check(Inner.Next(1), 5);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
