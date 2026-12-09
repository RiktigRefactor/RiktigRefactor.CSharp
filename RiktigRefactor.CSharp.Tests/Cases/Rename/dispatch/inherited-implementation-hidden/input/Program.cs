using System;

using System.Collections.Generic;

interface IGreeter
{
    void Greet();
}

class Base
{
    public void Greet() => Program.Trace.Add("base");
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

        if (string.Join(",", Trace) != "derived,base")
            throw new Exception("Trace was: " + string.Join(",", Trace));
    }
}
