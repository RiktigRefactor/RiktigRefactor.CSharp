using System.Collections.Generic;

class Stack<T>
{
    readonly List<T> _items = new List<T>();

    public void Push(T item) => this._items.Add(item);

    public T Peek()
    {
        var items = this._items;
        return Extracted(items);
    }

    private static T? Extracted(List<T> items) => items[items.Count - 1];
}

class Program
{
    static void Main()
    {
        var stack = new Stack<int>();
        stack.Push(4);
        if (stack.Peek() != 4)
        {
            throw new System.Exception("The top should be 4.");
        }
    }
}
