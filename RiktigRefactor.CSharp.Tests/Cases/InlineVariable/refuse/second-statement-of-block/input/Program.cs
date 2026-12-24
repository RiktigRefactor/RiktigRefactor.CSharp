using System;

class Program
{
    static int calls;

    static int Next() => ++calls;

    static void Main()
    {
        var log = "";
        var /*|*/number = Next();
        {
            log += calls;
            log += number;
        }

        if (log != "11")
        {
            throw new Exception("Expected the call to run before the block, but got " + log + ".");
        }
    }
}
