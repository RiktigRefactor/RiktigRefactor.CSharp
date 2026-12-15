using System;
using System.Collections.Generic;

class Registry
{
    public static readonly bool HandlersAreDifferent;

    static Registry()
    {
        var handlers = new List<Action>();
        for (var i = 0; i < 2; i++)
        {
            /*[*/handlers.Add(() => { });/*]*/
        }

        HandlersAreDifferent = !ReferenceEquals(handlers[0], handlers[1]);
    }
}

class Program
{
    static void Main()
    {
        if (!Registry.HandlersAreDifferent)
        {
            throw new Exception("A static constructor should make a new delegate each time it converts the lambda.");
        }
    }
}
