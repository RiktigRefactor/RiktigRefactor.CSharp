using System;
using System.Text;

class Program
{
    static void Main()
    {
        /*|*/var total = 1 + 1;
        if (total != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
