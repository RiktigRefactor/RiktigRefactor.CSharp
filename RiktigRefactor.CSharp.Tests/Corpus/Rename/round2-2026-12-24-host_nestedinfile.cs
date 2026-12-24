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
interface IH { void Go(); } file class HO { public class HI : IH { public void Go() { foreach (var x in new Coll()) Console.WriteLine(x); var c = new Coll { 5 }; Console.WriteLine(c.Log); } } } class H { public static void Run() { IH h = new HO.HI(); h.Go(); } }
class P { static void Main() { H.Run(); } }
