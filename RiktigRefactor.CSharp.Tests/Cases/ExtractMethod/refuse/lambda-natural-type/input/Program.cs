using System;

class Program
{
    static void Main()
    {
        Delegate one = /*[*/() => 1/*]*/;
        if (!one.DynamicInvoke()!.Equals(1))
        {
            throw new Exception("The delegate should return 1.");
        }
    }
}
