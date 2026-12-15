using System;

interface IHasLength
{
    int Length { get; }
}

class Hidden : IHasLength
{
    int IHasLength.Length => 1;
}

class Base
{
    public static string operator +(Base left, Func<IHasLength, int> right) => "base";
}

class Derived : Base
{
    public static string operator +(Derived left, Func<Hidden, int> right) => "derived";
}

class Program
{
    static void Main()
    {
        var chosen = new Derived() + (x => /*[*/x.Length + 1/*]*/);
        if (chosen != "base")
        {
            throw new Exception($"`x.Length` is hidden in `Hidden`, so only the base operator fits, but the {chosen} one was chosen.");
        }
    }
}
