using System;
using System.Collections.Generic;

class Button
{
    readonly int id = 7;

    public int Wire(int offset, List<Func<int>> handlers)
    {
        /*[*/handlers.Add(() => id);/*]*/
        Func<int> next = () => offset + 1;
        return next();
    }
}

class Program
{
    static void Main()
    {
        var button = new Button();
        var handlers = new List<Func<int>>();
        if (button.Wire(1, handlers) != 2 || button.Wire(2, handlers) != 3 || handlers[0] == handlers[1])
        {
            throw new Exception("Each call makes an object for `offset` and `this`, and a handler that is a method of it.");
        }
    }
}
