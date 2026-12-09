using System;
using System.Collections.Generic;

namespace System.Diagnostics
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    class /*|*/OnlyWhenAttribute(string condition) : Attribute
    {
        public string Condition => condition;
    }
}

class Program
{
    static readonly List<string> trace = new();

    [System.Diagnostics.OnlyWhen("NEVER_DEFINED")]
    static void Log()
    {
        trace.Add("logged");
        Console.WriteLine("logged");
    }

    static void Main()
    {
        Log();
        Console.WriteLine("end");
        if (trace.Count != 1) throw new Exception("Log must still run: the attribute must not become Conditional.");
    }
}
