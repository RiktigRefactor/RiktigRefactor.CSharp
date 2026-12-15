using System;
using System.Collections.Generic;

class Program
{
    static readonly HashSet<Action> handlers = new(ReferenceEqualityComparer.Instance);

    static void Register(Action handler) => handlers.Add(handler);

    static void Main()
    {
        void Subscribe<U>()
        {
            /*[*/Register(() => Console.WriteLine("tick"));/*]*/
        }

        Subscribe<int>();
        Subscribe<int>();
        if (handlers.Count != 2)
        {
            throw new Exception("Each subscription should register a delegate of its own.");
        }
    }
}
