// ATTACK a v,k
using System;
using System.Collections;
class Bag : IEnumerable
{
    public string Log = "";
    public IEnumerator GetEnumerator() => throw new NotImplementedException();
}
static class X
{
    public static void /*@a*/Add(this Bag b, int k, int v) { b.Log += k + "=" + v + ";"; }
}
class P
{
    static void Main()
    {
        var b = new Bag { { 1, 2 }, { 3, 4 } };
        Console.WriteLine(b.Log);
    }
}
