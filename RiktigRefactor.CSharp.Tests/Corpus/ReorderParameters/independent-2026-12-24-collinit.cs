// ATTACK a v,k
using System;
using System.Collections;
class Bag : IEnumerable
{
    public string Log = "";
    public void /*@a*/Add(int k, int v) { Log += k + "=" + v + ";"; }
    public IEnumerator GetEnumerator() => throw new NotImplementedException();
}
class P
{
    static void Main()
    {
        var b = new Bag { { 1, 2 }, { 3, 4 } };
        Console.WriteLine(b.Log);
    }
}
