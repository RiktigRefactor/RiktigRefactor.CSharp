// ATTACK a Items
// ATTACK b Step
// ATTACK c Value
// ATTACK d Close
// ATTACK e Items2
// ATTACK f Close
using System;
using System.Collections;
using System.Collections.Generic;
struct En
{
    int i;
    public bool /*@b*/MoveNext() => i++ < 3;
    public int /*@c*/Current => i * 10;
}
ref struct RS
{
    int i;
    public bool MoveNext() => i++ < 1;
    public int Current => i;
    public void /*@d*/Dispose() => Console.WriteLine("disposed");
}
class RSeq { public RS GetEnumerator() => default; }
class Seq : IEnumerable<int>
{
    public En /*@a*/GetEnumerator() => default;
    IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 1; yield return 2; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 3; }
}
class Seq2 : IEnumerable
{
    public IEnumerator GetEnumerator() { yield return "base"; }
}
class Seq3 : Seq2
{
    public new IEnumerator<int> /*@e*/GetEnumerator() { yield return 9; }
}
ref struct U { public void /*@f*/Dispose() => Console.WriteLine("U gone"); }
class P
{
    static void Main()
    {
        foreach (var x in new Seq()) Console.WriteLine(x);
        foreach (var x in new RSeq()) Console.WriteLine(x);
        foreach (var x in new Seq3()) Console.WriteLine(x);
        using (var u = new U()) { Console.WriteLine("in"); }
    }
}
