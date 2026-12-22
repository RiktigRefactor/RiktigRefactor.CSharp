using System;

interface IFormatter
{
    string Format(int value);
}

class Formatter<T>
{
    public virtual string Format(T value) => "generic";

    public virtual string /*|*/Write(string value) => "other";
}

class IntFormatter : Formatter<int>, IFormatter
{
}

class Program
{
    static void Main()
    {
        IFormatter formatter = new IntFormatter();
        if (formatter.Format(1) != "generic")
        {
            throw new Exception("The generic method should implement the interface.");
        }
    }
}
