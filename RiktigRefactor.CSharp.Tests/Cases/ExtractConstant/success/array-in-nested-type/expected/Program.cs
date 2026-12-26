using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    class Inner
    {
        private static readonly int[] Names = new[] { 3, 5 };
        public static int Next(int index) => Names[index];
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
