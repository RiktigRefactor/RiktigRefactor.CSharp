using System;
using System.Runtime.CompilerServices;

namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    class UnionAttribute : Attribute
    {
    }

    interface IUnion
    {
        object? Value { get; }
    }
}

[Union]
struct Answer : IUnion
{
    readonly object _value;

    public Answer(int number)
    {
        _value = number;
        Reads = 0;
    }

    public Answer(string text)
    {
        _value = text;
        Reads = 0;
    }

    public int Reads { get; private set; }

    public object? Value
    {
        get
        {
            Reads++;
            return _value;
        }
    }
}

class Program
{
    static void Main()
    {
        Answer answer = new(5);
        var before = answer.Reads;
        var isNumber = /*[*/answer is int/*]*/;
        if (!isNumber || answer.Reads == before)
            throw new Exception("the pattern read a copy");
    }
}
