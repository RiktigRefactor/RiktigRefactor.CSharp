using System;

class Flag
{
    public static bool operator !(Flag flag) => true;

    public static implicit operator bool(Flag flag) => true;
}

class Program
{
    static bool ran;

    static void Run(Flag flag)
    {
        /*|*/if (flag)
        {
            ran = true;
        }
        else
        {
            return;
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
