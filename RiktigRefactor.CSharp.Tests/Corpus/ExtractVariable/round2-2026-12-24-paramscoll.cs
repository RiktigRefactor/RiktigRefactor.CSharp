// ATTACK first V
// ATTACK second V
// ATTACK idx V
using System;
using System.Collections;
using System.Collections.Generic;
class Bag : IEnumerable<int>
{
    readonly List<int> _items = new();
    public Bag() { Console.WriteLine("new Bag at " + Program.Clock); }
    public void Add(int item) { Console.WriteLine($"Add {item} at {Program.Clock}"); _items.Add(item); }
    public IEnumerator<int> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
class Table { public int this[params Bag keys] => 0; }
static class Program
{
    public static int Clock;
    static int Tick() => ++Clock;
    static void Sum(params Bag items) { int s = 0; foreach (var i in items) s += i; Console.WriteLine(s); }
    static void Main()
    {
        Sum(/*[first*/Tick()/*]first*/);
        int one = 1;
        Sum(one, /*[second*/Tick()/*]second*/);
        var t = new Table();
        Console.WriteLine(t[one, /*[idx*/Tick()/*]idx*/]);
    }
}
