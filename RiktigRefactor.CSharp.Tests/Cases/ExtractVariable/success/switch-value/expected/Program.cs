using System;

class Program
{
    static int calls;

    static int Next() => ++calls;

    static void Main()
    {
        var name = "";
        var next = Next();
        switch (next)
        {
            case 1:
                name = "one";
                break;
            default:
                name = "other";
                break;
        }

        if (name != "one" || calls != 1)
        {
            throw new Exception("Expected the value to be computed once.");
        }
    }
}
