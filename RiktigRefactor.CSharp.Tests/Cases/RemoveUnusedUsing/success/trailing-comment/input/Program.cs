using System;
/*|*/using System.Text; // keep for the builder

class Program
{
    static void Main()
    {
        if (1 + 1 != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
