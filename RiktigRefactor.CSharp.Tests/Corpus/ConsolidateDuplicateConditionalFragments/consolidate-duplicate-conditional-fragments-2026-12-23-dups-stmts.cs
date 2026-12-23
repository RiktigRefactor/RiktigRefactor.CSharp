// ATTACK a0 -
// ATTACK a1 -
// ATTACK a2 -
// ATTACK a3 -
// ATTACK a4 -
// ATTACK a5 -
// ATTACK a6 -
// ATTACK a7 -
// ATTACK a8 -
// ATTACK a9 -
// ATTACK a10 -
// ATTACK a11 -
// ATTACK a12 -
// ATTACK a13 -
// ATTACK a14 -
// ATTACK a15 -
// ATTACK a16 -
// ATTACK a17 -
// ATTACK a18 -
// ATTACK a19 -
// ATTACK a20 -
// ATTACK a21 -
// ATTACK a22 -
// ATTACK a23 -
// ATTACK a24 -
// ATTACK a25 -
// ATTACK a26 -
// ATTACK a27 -
// ATTACK a28 -
// ATTACK a29 -
// ATTACK a30 -
// ATTACK a31 -
// ATTACK a32 -
// ATTACK a33 -
// ATTACK a34 -
// ATTACK a35 -
// ATTACK a36 -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int[] arr = { 1, 2, 3 };
    static event Action? Ev;
    static void H() => T("H");
    static string Gen<X>(X v) => typeof(X).Name + v;
    static int Opt(int a = 1, int b = 2) => a * 10 + b;
    static int Par(params int[] v) => v.Length;
    static void Main()
    {
        try { Run(true); } catch (Exception e) { T(e.Message); } try { Run(false); } catch (Exception e) { T(e.Message); }
    }
    static void Run(bool c)
    {
        int x = 0; string? s = null;
        /*@a0*/if (c)
        {
            x += 1;
            lock (typeof(P)) { T(x); }
        }
        else
        {
            x -= 2;
            lock (typeof(P)) { T(x); }
        }
        /*@a1*/if (c)
        {
            x += 2;
            checked { x += 1; T(x); }
        }
        else
        {
            x -= 3;
            checked { x += 1; T(x); }
        }
        /*@a2*/if (c)
        {
            x += 3;
            unchecked { x += int.MaxValue; x -= int.MaxValue; T(x); }
        }
        else
        {
            x -= 4;
            unchecked { x += int.MaxValue; x -= int.MaxValue; T(x); }
        }
        /*@a3*/if (c)
        {
            x += 4;
            try { T(x); throw new Exception("q"); } catch (Exception e) { T(e.Message); } finally { T("fin"); }
        }
        else
        {
            x -= 5;
            try { T(x); throw new Exception("q"); } catch (Exception e) { T(e.Message); } finally { T("fin"); }
        }
        /*@a4*/if (c)
        {
            x += 5;
            switch (x % 3) { case 0: T("zero"); break; case 1: T("one"); goto case 0; default: T("d"); break; }
        }
        else
        {
            x -= 6;
            switch (x % 3) { case 0: T("zero"); break; case 1: T("one"); goto case 0; default: T("d"); break; }
        }
        /*@a5*/if (c)
        {
            x += 6;
            do { x++; } while (x % 5 != 0);
        }
        else
        {
            x -= 7;
            do { x++; } while (x % 5 != 0);
        }
        /*@a6*/if (c)
        {
            x += 7;
            while (x % 7 != 0) x++;
        }
        else
        {
            x -= 8;
            while (x % 7 != 0) x++;
        }
        /*@a7*/if (c)
        {
            x += 8;
            for (int i = 0; i < 2; i++) { if (i == 1) break; T(i); }
        }
        else
        {
            x -= 9;
            for (int i = 0; i < 2; i++) { if (i == 1) break; T(i); }
        }
        /*@a8*/if (c)
        {
            x += 9;
            foreach (var (k, v) in new Dictionary<int, int> { [1] = 2 }) T(k + v);
        }
        else
        {
            x -= 10;
            foreach (var (k, v) in new Dictionary<int, int> { [1] = 2 }) T(k + v);
        }
        /*@a9*/if (c)
        {
            x += 10;
            using (new System.IO.MemoryStream()) { T(x); }
        }
        else
        {
            x -= 11;
            using (new System.IO.MemoryStream()) { T(x); }
        }
        /*@a10*/if (c)
        {
            x += 11;
            ;
        }
        else
        {
            x -= 12;
            ;
        }
        /*@a11*/if (c)
        {
            x += 12;
            { }
        }
        else
        {
            x -= 13;
            { }
        }
        /*@a12*/if (c)
        {
            x += 13;
            { T(x); }
        }
        else
        {
            x -= 14;
            { T(x); }
        }
        /*@a13*/if (c)
        {
            x += 14;
            if (x > 3) { T("big"); } else if (x > 0) { T("pos"); } else { T("neg"); }
        }
        else
        {
            x -= 15;
            if (x > 3) { T("big"); } else if (x > 0) { T("pos"); } else { T("neg"); }
        }
        /*@a14*/if (c)
        {
            x += 15;
            if (x > 3) T("big");
        }
        else
        {
            x -= 16;
            if (x > 3) T("big");
        }
        /*@a15*/if (c)
        {
            x += 16;
            unsafe { int y = x; int* p = &y; *p += 1; T(*p); }
        }
        else
        {
            x -= 17;
            unsafe { int y = x; int* p = &y; *p += 1; T(*p); }
        }
        /*@a16*/if (c)
        {
            x += 17;
            unsafe { fixed (int* p = arr) { p[0]++; T(p[0]); } }
        }
        else
        {
            x -= 18;
            unsafe { fixed (int* p = arr) { p[0]++; T(p[0]); } }
        }
        /*@a17*/if (c)
        {
            x += 18;
            T(x switch { > 3 => "big", > 0 => "pos", _ => "neg" });
        }
        else
        {
            x -= 19;
            T(x switch { > 3 => "big", > 0 => "pos", _ => "neg" });
        }
        /*@a18*/if (c)
        {
            x += 19;
            T(arr is [var f, ..] ? f : -1);
        }
        else
        {
            x -= 20;
            T(arr is [var f, ..] ? f : -1);
        }
        /*@a19*/if (c)
        {
            x += 20;
            T(new[] { 1, 2, 3 }[^1] + arr[..1].Length);
        }
        else
        {
            x -= 21;
            T(new[] { 1, 2, 3 }[^1] + arr[..1].Length);
        }
        /*@a20*/if (c)
        {
            x += 21;
            (x, arr[0]) = (arr[0], x);
        }
        else
        {
            x -= 22;
            (x, arr[0]) = (arr[0], x);
        }
        /*@a21*/if (c)
        {
            x += 22;
            arr[0] += x++ + ++x;
        }
        else
        {
            x -= 23;
            arr[0] += x++ + ++x;
        }
        /*@a22*/if (c)
        {
            x += 23;
            x = x > 0 ? x : -x;
        }
        else
        {
            x -= 24;
            x = x > 0 ? x : -x;
        }
        /*@a23*/if (c)
        {
            x += 24;
            s ??= "init" + x;
        }
        else
        {
            x -= 25;
            s ??= "init" + x;
        }
        /*@a24*/if (c)
        {
            x += 25;
            T(s?.Length ?? -1);
        }
        else
        {
            x -= 26;
            T(s?.Length ?? -1);
        }
        /*@a25*/if (c)
        {
            x += 26;
            T($"{x,5:D3}|{s ?? "n"}|{(c ? 1 : 2)}");
        }
        else
        {
            x -= 27;
            T($"{x,5:D3}|{s ?? "n"}|{(c ? 1 : 2)}");
        }
        /*@a26*/if (c)
        {
            x += 27;
            T(nameof(x) + typeof(List<int>).Name + sizeof(long) + default(int));
        }
        else
        {
            x -= 28;
            T(nameof(x) + typeof(List<int>).Name + sizeof(long) + default(int));
        }
        /*@a27*/if (c)
        {
            x += 28;
            T((x, y: 2).y + new { x }.x);
        }
        else
        {
            x -= 29;
            T((x, y: 2).y + new { x }.x);
        }
        /*@a28*/if (c)
        {
            x += 29;
            T(new List<int> { x, 2 }.Count + new Dictionary<string, int> { ["a"] = x }["a"]);
        }
        else
        {
            x -= 30;
            T(new List<int> { x, 2 }.Count + new Dictionary<string, int> { ["a"] = x }["a"]);
        }
        /*@a29*/if (c)
        {
            x += 30;
            T(((int[])[x, .. arr]).Length);
        }
        else
        {
            x -= 31;
            T(((int[])[x, .. arr]).Length);
        }
        /*@a30*/if (c)
        {
            x += 31;
            T(arr is { Length: > 0 } ? 1 : 0);
        }
        else
        {
            x -= 32;
            T(arr is { Length: > 0 } ? 1 : 0);
        }
        /*@a31*/if (c)
        {
            x += 32;
            T(checked(x + 1) + unchecked(x * 2));
        }
        else
        {
            x -= 33;
            T(checked(x + 1) + unchecked(x * 2));
        }
        /*@a32*/if (c)
        {
            x += 33;
            T(string.Join(",", arr) + (object)x + (x as object) + (x is int));
        }
        else
        {
            x -= 34;
            T(string.Join(",", arr) + (object)x + (x as object) + (x is int));
        }
        /*@a33*/if (c)
        {
            x += 34;
            T(Gen<int>(x) + Gen(s));
        }
        else
        {
            x -= 35;
            T(Gen<int>(x) + Gen(s));
        }
        /*@a34*/if (c)
        {
            x += 35;
            T(Opt() + Opt(b: 3) + Par() + Par(1, 2));
        }
        else
        {
            x -= 36;
            T(Opt() + Opt(b: 3) + Par() + Par(1, 2));
        }
        /*@a35*/if (c)
        {
            x += 36;
            Ev += H; Ev?.Invoke(); Ev -= H;
        }
        else
        {
            x -= 37;
            Ev += H; Ev?.Invoke(); Ev -= H;
        }
        /*@a36*/if (c)
        {
            x += 37;
            throw new InvalidOperationException("boom" + x);
        }
        else
        {
            x -= 38;
            throw new InvalidOperationException("boom" + x);
        }
        T("end " + x);
    }
}
