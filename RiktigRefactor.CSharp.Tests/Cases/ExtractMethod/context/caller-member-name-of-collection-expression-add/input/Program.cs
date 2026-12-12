using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class Names : IEnumerable<int>
{
    public List<string> AddedBy { get; } = [];

    public void Add(int item, [CallerMemberName] string name = "") => AddedBy.Add(name);

    public IEnumerator<int> GetEnumerator() => throw new System.NotSupportedException();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

class Order
{
    public void Run()
    {
        /*[*/Names names = [1];/*]*/
        if (names.AddedBy[0] != "Run")
        {
            throw new System.Exception($"Got {names.AddedBy[0]}.");
        }
    }
}

class Program
{
    static void Main() => new Order().Run();
}
