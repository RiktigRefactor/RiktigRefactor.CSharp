using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong, List<(string Name, object Value)> items)
    {
        if (isLong)
        {
            Log.Add("long");
            foreach (var (name, value) in items)
            {
                var (first, _) = (name[0], 0);
                const string Separator = ":";
                try
                {
                    switch (value)
                    {
                        case string { Length: > 1 } text:
                            Log.Add(first + Separator + text);
                            break;
                        case int number when number > 0:
                            var (twice, half) = (number * 2, number / 2);
                            Log.Add(first + Separator + twice + half);
                            break;
                        default:
                            throw new ArgumentException(name);
                    }
                }
                catch (ArgumentException exception) when (exception.Message is var message && message.Length > 1)
                {
                    Log.Add(message);
                }
            }
        }
        else
        {
            Log.Add("short");
            foreach (var (name, value) in items)
            {
                var (first, _) = (name[0], 0);
                const string Separator = ":";
                try
                {
                    switch (value)
                    {
                        case string { Length: > 1 } text:
                            Log.Add(first + Separator + text);
                            break;
                        case int number when number > 0:
                            var (twice, half) = (number * 2, number / 2);
                            Log.Add(first + Separator + twice + half);
                            break;
                        default:
                            throw new ArgumentException(name);
                    }
                }
                catch (ArgumentException exception) when (exception.Message is var message && message.Length > 1)
                {
                    Log.Add(message);
                }
            }
        }
    }

    static void Main()
    {
        Run(true, [("ab", "xy"), ("cd", 5), ("ef", 0)]);
        Run(false, [("ab", "x")]);
        Check(string.Join(",", Log), "long,a:xy,c:102,ef,short,ab");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
