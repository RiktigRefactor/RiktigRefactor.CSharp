using System;
using System.Collections.Generic;
using System.Linq;

class Button
{
    readonly int id = 7;

    public int Wire(int offset, List<int> ids, List<Func<int>> handlers)
    {
        handlers.Add(() => id);
        return /*[*/ids.Count(other => other == offset)/*]*/;
    }
}

class Program
{
    static void Main()
    {
        var button = new Button();
        var handlers = new List<Func<int>>();
        if (button.Wire(1, [1, 2, 1], handlers) != 2 || button.Wire(2, [1], handlers) != 0)
        {
            throw new Exception("It counts the ids that equal the offset.");
        }

        if (handlers[0] == handlers[1])
        {
            throw new Exception("Each call makes an object for `offset` and `this`, and a handler that is a method of it.");
        }
    }
}
