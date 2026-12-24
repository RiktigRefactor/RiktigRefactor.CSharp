using System;

class Shape
{
    protected int calls;

    public virtual int Size { get; } = 1;

    static int First(int first, int second) => first;

    int Count() => ++calls;

    public int Measure()
    {
        return First(Size, /*[*/Count()/*]*/);
    }
}

class Square : Shape
{
    public override int Size => calls;
}

class Program
{
    static void Main()
    {
        if (new Square().Measure() != 0)
        {
            throw new Exception("The size was read too late.");
        }
    }
}
