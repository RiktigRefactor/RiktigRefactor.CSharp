using System;
using System.Text;
/*|*/using System.Text;

class Program
{
    static void Main()
    {
        var builder = new StringBuilder("ab");
        if (builder.Length != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
