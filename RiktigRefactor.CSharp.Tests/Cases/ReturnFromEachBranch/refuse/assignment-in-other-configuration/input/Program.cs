using System;

class Program
{
    static int Pick(bool isOpen)
    {
        int result;
        if (isOpen)
        {
            result = 1;
#if OTHER
            result = 3;
#endif
        }
        else
        {
            result = 2;
        }
        return /*|*/result;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "3";
#else
        const string Expected = "1";
#endif
        var actual = Pick(true).ToString();
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
