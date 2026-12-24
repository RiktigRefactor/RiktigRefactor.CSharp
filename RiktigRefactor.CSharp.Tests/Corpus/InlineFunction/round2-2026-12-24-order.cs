// ATTACK concat -
// ATTACK rank -
// ATTACK paramsc -
using System;
using System.Collections;
using System.Collections.Generic;
class Order { public string Status = "open"; public override string ToString() => $"Order({Status})"; }
class Bag : IEnumerable<int>
{
    readonly List<int> _items = new();
    public Bag() { Console.WriteLine("new Bag at " + Program.Clock); }
    public void Add(int item) { _items.Add(item); }
    public IEnumerator<int> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
static class Program
{
    public static int Clock;
    static int Tick() => ++Clock;
    static string Ship(Order order) { order.Status = "shipped"; return " -> 42"; }
    static string Wrap(string s) => s + "!";
    static int Same(int x) => x;
    static void Sum(params Bag items) { int s = 0; foreach (var i in items) s += i; Console.WriteLine(s); }
    static void Main()
    {
        var order = new Order();
        string line = order + /*@concat*/Wrap(Ship(order));
        Console.WriteLine(line);
        var grid = new int[Tick(), /*@rank*/Same(Tick())];
        Console.WriteLine(grid.GetLength(0) + " " + grid.GetLength(1));
        Sum(/*@paramsc*/Same(Tick()));
    }
}
