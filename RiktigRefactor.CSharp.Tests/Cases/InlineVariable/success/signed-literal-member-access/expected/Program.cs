using System;

class Program
{
    static void Main()
    {
        var text = (-5).ToString();
        if (text != "-5")
        {
            throw new Exception("text " + text);
        }
    }
}
