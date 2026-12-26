// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MyInt = System.Int32;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    struct Inner { public int V; public void Inc() => V++; }
    struct Box : IEnumerable<int> { public Inner In; public int Calls; public IEnumerator<int> GetEnumerator() { Calls++; yield return Calls; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
    static int Assign(int count) { count = 5; return count; }
    static int Incr(int count) { count++; return count; }
    static int OutArg(int count) { int.TryParse("42", out count); return count; }
    static int Decon(int count) { (count, _) = (8, 0); return count; }
    static int RefArg(int count) { Interlocked.Increment(ref count); return count; }
    static int Nested(Box box) { box.In.Inc(); return box.In.V; }
    static int Each(Box box) { var s = 0; foreach (var x in box) s += x; return s + box.Calls; }
    static int Coalesce(int? count) { count ??= 3; return count.Value; }
    static int Loop(int count) { var s = 0; for (; count > 0; count--) s += count; return s; }
    static int ReadOnly(int count) { var s = count + 1; return s * count; }
    static string Tup((int a, int b) pair) { pair.a += 10; return pair.ToString(); }
    static int Arr(int[] data) { data = new[] { 9 }; return data[0]; }
    static void Main()
    {
        int count = 2;
        L(/*@a*/Assign(count)); L(count);
        L(/*@b*/Incr(count)); L(count);
        L(/*@c*/OutArg(count)); L(count);
        L(/*@d*/Decon(count)); L(count);
        L(/*@e*/RefArg(count)); L(count);
        var box = new Box();
        L(/*@f*/Nested(box)); L(box.In.V);
        L(/*@g*/Each(box)); L(box.Calls);
        int? maybe = null;
        { int? count2 = maybe; L(count2); }
        L(/*@i*/Loop(count)); L(count);
        L(/*@j*/ReadOnly(count)); L(count);
        var pair = (a: 1, b: 2);
        L(/*@k*/Tup(pair)); L(pair);
        var data = new[] { 1 };
        L(/*@l*/Arr(data)); L(data[0]);
    }
    static void H2()
    {
        int? count = null;
        L(/*@h*/Coalesce(count)); L(count);
    }
}
