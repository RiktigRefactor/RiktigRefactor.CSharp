using System;
using System.Text;

class Program
{
    static StringBuilder Builder = new();

    static int Replace()
    {
        Builder = new StringBuilder();
        return 1;
    }

    static void Main()
    {
        var original = Builder;
        Builder.Append(/*[*/Replace()/*]*/);
        if (original.ToString() != "1")
        {
            throw new Exception("Expected the first builder to hold 1.");
        }
    }
}
