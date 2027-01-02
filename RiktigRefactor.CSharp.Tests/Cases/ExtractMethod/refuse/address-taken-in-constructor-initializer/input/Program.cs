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
        Result = /*[*/SetThroughPointer() + x/*]*/;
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
}

class Program
{
    static void Main()
    {
        int result = new Derived(1).Result;
        Console.WriteLine(result);
        if (result != 99)
            throw new Exception("write through pointer not seen: " + result);
    }
}
