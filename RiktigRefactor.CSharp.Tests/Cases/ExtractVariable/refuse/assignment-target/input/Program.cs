using System;

class Program
{
    static void Main()
    {
        var values = new int[1];
        /*[*/values[0]/*]*/ = 5;
        if (values[0] != 5)
        {
            throw new Exception("Expected 5.");
        }
    }
}
