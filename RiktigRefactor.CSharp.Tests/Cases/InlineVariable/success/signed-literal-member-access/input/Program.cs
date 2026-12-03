using System;

class Program
{
    static void Main()
    {
        var /*|*/delta = -5;
        var text = delta.ToString();
        if (text != "-5")
        {
            throw new Exception("text " + text);
        }
    }
}
