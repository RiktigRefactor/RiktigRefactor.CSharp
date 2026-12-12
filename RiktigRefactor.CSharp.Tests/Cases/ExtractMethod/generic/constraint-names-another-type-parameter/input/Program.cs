using System.Collections.Generic;

class Program
{
    static int Count<TList, TItem>(TList items)
        where TList : List<TItem>
    {
        return /*[*/items.Count * 2/*]*/;
    }

    static void Main()
    {
        if (Count<List<int>, int>(new List<int> { 1 }) != 2)
        {
            throw new System.Exception("The count should be 2.");
        }
    }
}
