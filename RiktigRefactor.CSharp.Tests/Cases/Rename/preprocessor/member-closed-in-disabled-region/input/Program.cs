using System;

class Program
{
    static int x = 100;
    static int y = 200;

    static int M()
    {
        int /*|*/x = 1;
#if NEVER_DEFINED
        return 0;
    }

    static int Other()
    {
#endif
        return x;
    }

    static void Main()
    {
        if (M() != 1 || y != 200)
        {
            throw new Exception("Expected 1.");
        }
    }
}
