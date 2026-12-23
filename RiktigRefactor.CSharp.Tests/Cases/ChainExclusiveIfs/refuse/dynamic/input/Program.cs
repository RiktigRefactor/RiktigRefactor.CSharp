using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    class Points(int value)
    {
        public int Value => value;
        public static bool operator ==(Points left, int right) => Note("== " + right, left.Value == right);
        public static bool operator !=(Points left, int right) => !(left == right);
        public override bool Equals(object? other) => ReferenceEquals(this, other);
        public override int GetHashCode() => 0;
    }

    static string Run(dynamic points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static bool Note(string name, bool value)
    {
        Log.Add(name);
        return value;
    }

    static void Main()
    {
        Check(Run(new Points(0)) + string.Join(",", Log), "A== 0,== 1");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
