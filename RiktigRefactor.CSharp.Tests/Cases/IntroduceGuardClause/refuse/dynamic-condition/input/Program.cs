using System;

class Flag
{
    public static bool operator true(Flag flag) => true;

    public static bool operator false(Flag flag) => false;
}

class Program
{
    static bool ran;

    static void Run(dynamic flag)
    {
        /*|*/if (flag)
        {
            ran = true;
        }
    }

    static void Main()
    {
        Run(new Flag());
        if (!ran)
        {
            throw new Exception("the body did not run");
        }
    }
}
