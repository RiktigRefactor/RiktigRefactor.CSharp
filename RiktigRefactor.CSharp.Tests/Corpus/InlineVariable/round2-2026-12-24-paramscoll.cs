// ATTACK first -
// ATTACK second -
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
static class Program
{
    public static int Clock;
    static int Tick() => ++Clock;
    static void Sum(params Bag items) { int s = 0; foreach (var i in items) s += i; Console.WriteLine(s); }
    static void Main()
    {
        var /*@first*/a = Tick();
        Sum(a);
        int one = 1;
        var /*@second*/b = Tick();
        Sum(one, b);
    }
}
