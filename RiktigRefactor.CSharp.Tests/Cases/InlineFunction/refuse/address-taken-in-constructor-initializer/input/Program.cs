using System;

class Base
{
    public Base(int ignored) { }
}

unsafe class Derived : Base
{
    static int* saved;
    public int Result;

    public Derived(int x) : base(Keep(&x))
    {
        int result = /*|*/Twice(x);
        Result = result;
    }

    static int Keep(int* pointer)
    {
        saved = pointer;
        return 0;
    }

    static int SetThroughPointer()
    {
        *saved = 99;
        return 0;
    }

    static int Twice(int x)
    {
        return SetThroughPointer() + (x * 2);
    }
}

class Program
{
    static void Main()
    {
        int result = new Derived(1).Result;
        Console.WriteLine(result);
        if (result != 2)
            throw new Exception("the function used the variable of its caller: " + result);
    }
}
