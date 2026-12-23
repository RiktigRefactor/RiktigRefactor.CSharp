using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(string kind, int age)
    {
        int cost;
        /*|*/if (kind == "night")
        {
            cost = 0;
            Log.Add("cost " + cost);
        }
        else if (age < 15)
        {
            cost = 25 + age;
            Log.Add("cost " + cost);
        }
        else
        {
            cost = 35;
            if (age > 64)
            {
                cost--;
            }

            Log.Add("cost " + cost);
        }
    }

    static void Main()
    {
        Run("night", 1);
        Run("day", 1);
        Run("day", 30);
        Run("day", 70);
        Check(string.Join(",", Log), "cost 0,cost 26,cost 35,cost 34");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
