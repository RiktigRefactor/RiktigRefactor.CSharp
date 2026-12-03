using System;

class Program
{
    static void Main()
    {
        var number = 5;
        FormattableString text = /*[*/$"{number}"/*]*/;
        if (text.ArgumentCount != 1)
        {
            throw new Exception("Expected one argument.");
        }
    }
}
