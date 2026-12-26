using System;
using System.Collections.Generic;

class Button
{
    readonly int id = 7;

    public void Wire(List<Func<int>> handlers)
    {
        for (var i = 0; i < 2; i++)
        {
            /*[*/var offset = i * 2;
            handlers.Add(() => offset);
            handlers.Add(() => id);/*]*/
        }
    }
}

class Program
{
    static void Main()
    {
        var handlers = new List<Func<int>>();
        new Button().Wire(handlers);
        if (handlers[1] != handlers[3] || handlers[2]() != 2)
        {
            throw new Exception("The second handler is a method of the button, so both are equal.");
        }
    }
}
