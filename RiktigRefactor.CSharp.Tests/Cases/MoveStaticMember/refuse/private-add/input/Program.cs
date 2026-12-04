using System;
using System.Collections;
using System.Collections.Generic;

class Source : IEnumerable<int>
{
    readonly List<int> values = new();

    void Add(int value) => values.Add(value);

    public void Store(int value) => values.Add(value);

    public IEnumerator<int> GetEnumerator() => values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => values.GetEnumerator();

    public static Source /*|*/Create() => [1, 2];
}

static class SourceExtensions
{
    public static void Add(this Source source, int value) => source.Store(-value);
}

static class Target
{
}

class Program
{
    static void Main() => Console.WriteLine(string.Join(",", Source.Create()));
}
