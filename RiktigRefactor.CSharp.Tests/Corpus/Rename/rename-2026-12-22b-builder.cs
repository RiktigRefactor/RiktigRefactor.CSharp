// ATTACK a Make
// ATTACK b Create
// ATTACK c Create
// ATTACK d Builder2
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
[CollectionBuilder(typeof(/*@d*/Builder), "Create")]
class Bag : IEnumerable<int>
{
    public List<int> L = new();
    public IEnumerator<int> GetEnumerator() => L.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => L.GetEnumerator();
}
static class Builder
{
    public static Bag /*@a*/Create(ReadOnlySpan<int> s) { var b = new Bag(); foreach (var x in s) b.L.Add(x); return b; }
    public static Bag /*@b*/Other(ReadOnlySpan<int> s) { var b = new Bag(); b.L.Add(-1); return b; }
    public static Bag /*@c*/Third(ReadOnlySpan<long> s) { var b = new Bag(); b.L.Add(-2); return b; }
}
class P
{
    static void Main() { Bag b = [1, 2, 3]; Console.WriteLine(string.Join(",", b)); }
}
