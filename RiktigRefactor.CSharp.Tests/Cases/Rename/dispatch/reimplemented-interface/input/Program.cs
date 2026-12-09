using System;
using System.Collections.Generic;

interface IGreeter
{
    void Greet();
}

class Base : IGreeter
{
    void IGreeter.Greet() => Program.Trace.Add("base");
}

class Derived : Base, IGreeter
{
    public void /*|*/Hello() => Program.Trace.Add("derived");
}

class Program
{
    public static readonly List<string> Trace = new();

    static void Main()
    {
        var derived = new Derived();
        derived.Hello();
        ((IGreeter)derived).Greet();
        var actual = string.Join(",", Trace);
        if (actual != "derived,base")
        {
            throw new Exception("Expected trace derived,base but was " + actual);
        }
    }
}
