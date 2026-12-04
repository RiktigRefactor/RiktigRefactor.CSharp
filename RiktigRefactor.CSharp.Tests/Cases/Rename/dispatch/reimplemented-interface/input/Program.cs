using System;

interface IGreeter
{
    void Greet();
}

class Base : IGreeter
{
    void IGreeter.Greet() => Console.WriteLine("base");
}

class Derived : Base, IGreeter
{
    public void /*|*/Hello() => Console.WriteLine("derived");
}

class Program
{
    static void Main()
    {
        var derived = new Derived();
        derived.Hello();
        ((IGreeter)derived).Greet();
    }
}
