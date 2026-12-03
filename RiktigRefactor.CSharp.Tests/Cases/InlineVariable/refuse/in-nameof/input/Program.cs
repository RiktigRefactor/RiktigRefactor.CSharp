using System;

class Program
{
    static void Main()
    {
        var /*|*/count = 3;
        var name = nameof(count);
        if (name != "count" || count != 3)
        {
            throw new Exception("name " + name);
        }
    }
}
