using Number = System.Int32;

class Program
{
    static Number Twice(Number value)
    {
        return /*[*/value * 2/*]*/;
    }

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
