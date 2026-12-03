using System;
using System.Text;
/*|*/using System.Globalization;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var builder = new StringBuilder();
        var list = new List<int> { 1, 2 };
        builder.Append(list.Count);
        if (builder.ToString() != "2")
        {
            throw new Exception("Expected 2.");
        }
    }
}
