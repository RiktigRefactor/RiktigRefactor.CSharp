using System;

class Base
{
    public int Limit = 1;
}

class Derived : Base
{
    public int Twice(int number) => number * /*[*/5/*]*/;

    public object Probe()
    {
        dynamic self = this;
        return self.Limit;
    }
}

class Program
{
    static void Main()
    {
        if (!Equals(new Derived().Probe(), 1))
        {
            throw new Exception("wrong limit");
        }
    }
}
