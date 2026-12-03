using System;

class Program
{
    static void Main()
    {
        var big = int.MaxValue;
        try
        {
            var result = checked(/*[*/big * 2/*]*/);
            throw new Exception("Expected an overflow but got " + result + ".");
        }
        catch (OverflowException)
        {
        }
    }
}
