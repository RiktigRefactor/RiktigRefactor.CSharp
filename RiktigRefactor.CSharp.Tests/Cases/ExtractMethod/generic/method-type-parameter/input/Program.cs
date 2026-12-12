using System.Collections.Generic;

class Program
{
    static T Last<T>(List<T> items)
    {
        return /*[*/items[items.Count - 1]/*]*/;
    }

    static void Main()
    {
        if (Last(new List<string> { "a", "b" }) != "b")
        {
            throw new System.Exception("The last item should be b.");
        }
    }
}
