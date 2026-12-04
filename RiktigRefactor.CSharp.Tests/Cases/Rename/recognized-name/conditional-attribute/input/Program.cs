using System;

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
    [System.Diagnostics.OnlyWhen("NEVER_DEFINED")]
    static void Log() => Console.WriteLine("logged");

    static void Main()
    {
        Log();
        Console.WriteLine("end");
    }
}
