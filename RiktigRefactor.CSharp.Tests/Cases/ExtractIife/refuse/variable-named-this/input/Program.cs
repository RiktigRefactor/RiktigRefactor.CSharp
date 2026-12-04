using System;

class Counter
{
    int count = 2;

    public int Sum(int @this) => /*[*/@this + count/*]*/;
}

class Program
{
    static void Main() => Console.WriteLine(new Counter().Sum(3));
}
