using System;

class Numbers
{
    public int Sum;

    public int Length => 3;

    public ref int Slice(int start, int length) => ref Sum;
}

class Program
{
    static void Add(ref int sum) => sum++;

    static void Main()
    {
        var numbers = new Numbers();
        Add(ref /*[*/numbers[..2]/*]*/);
        if (numbers.Sum != 1)
        {
            throw new Exception("The sum should change.");
        }
    }
}
