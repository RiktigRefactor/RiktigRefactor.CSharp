using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class Names : IEnumerable<int>
{
    public Names([CallerMemberName] string name = "") => CreatedBy = name;

    public string CreatedBy { get; }

    public void Add(int item)
    {
    }

    public IEnumerator<int> GetEnumerator() => throw new System.NotSupportedException();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

class Order
{
    public void Run()
    {
        /*[*/Names names = [1];/*]*/
        if (names.CreatedBy != "Run")
        {
            throw new System.Exception($"Got {names.CreatedBy}.");
        }
    }
}

class Program
{
    static void Main() => new Order().Run();
}
