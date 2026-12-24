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
using System.Collections.Generic;
using System.Threading;
class Box { public int V; public Box? Next; public int this[int i] { get => V + i; set => V = value - i; } }
class P
{
    static void T(object s) => Console.WriteLine(s);
    static int field = 3;
    static readonly Lock gate = new();
    static ref int Ref(int[] a, int i) => ref a[i];
    static int Va(__arglist) { var it = new ArgIterator(__arglist); return it.GetRemainingCount(); }
    static void Run(bool c, object o)
    {
        int[] arr = { 1, 2, 3 };
        ref int r = ref arr[0];
        Box? box = c ? new Box() : null;
        var d = new Dictionary<string, int>();
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@a*/r = ref Ref(arr, 2);
        r = 9;
        T(string.Join(",", arr));
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@b*/Ref(arr, 1) += 10;
        T(string.Join(",", arr));
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@c*/box?.V = 4;
        T(box?.V);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@d*/lock (gate) { field++; }
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@e*/T(Va(__arglist(1, "two", 3.0)));
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@f*/while (d.TryAdd("k" + d.Count, 1) && d.Count < 3) { }
        T(d.Count);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@g*/foreach (var (k, v) in d) { T(k + v); }
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@h*/for (int i = 0, j = 5; i < j; i += 2, j--) T(i * j);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@i*/try { checked { field = int.MaxValue; field++; } } catch (OverflowException e) when (e.Message.Length > 0) { T("ovf"); } finally { field = 0; }
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@j*/using (var ms = new System.IO.MemoryStream()) using (new System.IO.StringReader("")) { T(ms.Length); }
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@k*/do { field += 2; } while (field < 5);
        T(field);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@l*/box = new() { V = 1, Next = new() { [2] = 7 }, [1] = 5 };
        T(box.V + "," + box.Next!.V);
    }
    static void Main() { Run(true, 5); Run(false, "hello"); }
}
