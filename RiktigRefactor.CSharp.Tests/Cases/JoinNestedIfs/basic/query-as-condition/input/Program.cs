using System;

class Answer(bool value)
{
    public bool Select(Func<bool, bool> selector) => selector(value);
}

class Program
{
    static bool Run(bool first, bool second)
    {
        /*|*/if (from value in new Answer(first) select value)
        {
            if (from value in new Answer(second) select value)
            {
                return true;
            }
        }

        return false;
    }

    static void Main()
    {
        if (!Run(true, true) || Run(true, false) || Run(false, true))
        {
            throw new Exception("Expected true only for two true answers.");
        }
    }
}
