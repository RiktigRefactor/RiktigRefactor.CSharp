// ATTACK a GetEnumerator
// ATTACK b Add
using System;
using System.Collections;
using System.Collections.Generic;
class Coll : IEnumerable<int>
{
    public string Log = "";
    IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 1; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 1; }
    public IEnumerator<int> /*@a*/Twos() { yield return 2; }
    public void Add(long x) => Log += "long" + x;
    public void /*@b*/Put(int x) => Log += "int" + x;
}
class HP(int z) { public int Z = z; public void Go() { foreach (var x in new Coll()) Console.WriteLine(x); var c = new Coll { 5 }; Console.WriteLine(c.Log); Console.WriteLine(z); } } class H { public static void Run() { new HP(1).Go(); } }
class P { static void Main() { H.Run(); } }
