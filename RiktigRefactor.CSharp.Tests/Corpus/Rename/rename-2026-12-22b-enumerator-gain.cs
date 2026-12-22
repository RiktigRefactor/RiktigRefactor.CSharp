// ATTACK a GetEnumerator
// ATTACK b MoveNext
// ATTACK c Current
// ATTACK d Dispose
// ATTACK e GetEnumerator
// ATTACK d2 Dispose
using System;
using System.Collections;
using System.Collections.Generic;
class En
{
    int i;
    public bool /*@b*/Step() => i++ < 3;
    bool MoveNext() => false;
    public int /*@c*/Value => i * 10;
    public void /*@d*/Close() => Console.WriteLine("closed");
}
ref struct En2
{
    int i;
    public bool MoveNext() => i++ < 2;
    public int Current => i;
    public void /*@d2*/Close() => Console.WriteLine("closed2");
}
class Seq : IEnumerable<int>
{
    public IEnumerator<int> /*@a*/Items() { yield return 100; }
    IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 1; yield return 2; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 3; }
}
class Seq2 { }
static class X
{
    public static IEnumerator<int> GetEnumerator(this Seq2 s) { yield return 4; }
    public static IEnumerator<string> /*@e*/Strings(this Seq2 s) { yield return "s"; }
}
class P
{
    static void Main()
    {
        foreach (var x in new Seq()) Console.WriteLine(x);
        foreach (var x in new Seq2()) Console.WriteLine(x);
    }
}
