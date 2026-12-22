// ATTACK a amount
// ATTACK c Fn2
// ATTACK d buf2
// ATTACK e Tw
// ATTACK f data
// ATTACK g Pt
// ATTACK h Sp
// ATTACK i items2
// ATTACK j lk
// ATTACK k Wrap
// ATTACK l Alias2
// ATTACK m target
// ATTACK n Inc
using System;
using System.Collections.Generic;
using /*@l*/Pair = (int First, int Second);
[System.Runtime.CompilerServices.InlineArray(3)] struct /*@d*/Buf { private int _e; }
ref struct /*@h*/RS(ref int r) { public ref int R = ref r; }
class /*@k*/Box<T> where T : allows ref struct { public static int Size => 1; }
class Node { public int /*@m*/val; public Node? next; }
struct Cnt { public int V; public void operator +=(int x) { V += x * 10; } public static Cnt operator checked +(Cnt a, Cnt b) => new Cnt { V = -1 }; public static Cnt operator +(Cnt a, Cnt b) => new Cnt { V = a.V + b.V }; }
class P
{
    static int /*@c*/Fn(int x) => x + 1;
    static int /*@e*/Twice(params ReadOnlySpan<int> xs) => xs.Length * 2;
    static unsafe void Main()
    {
        int /*@a*/x = 5;
        Console.WriteLine($$"""{{x}} and {{{x:D3}}} {{(x > 3 ? $"{x,4}" : "no")}}""");
        Console.WriteLine(nameof(List<>) + nameof(/*@b*/P));
        delegate*<int, int> fp = &Fn;
        Console.WriteLine(fp(1));
        Buf b = default; b[0] = 7; Console.WriteLine(b[0]);
        Console.WriteLine(Twice(1, 2, 3));
        ReadOnlySpan<byte> /*@f*/utf = "héllo"u8;
        Console.WriteLine(utf.Length);
        Pair /*@g*/p = (1, 2); Console.WriteLine(p.First + p.Second);
        int z = 3; var rs = new RS(ref z); rs.R = 9; Console.WriteLine(z);
        int[] /*@i*/items = [1, 2, 3];
        if (items is [var first, .. var rest]) Console.WriteLine(first + rest.Length);
        var /*@j*/gate = new System.Threading.Lock();
        lock (gate) { Console.WriteLine(Box<RS>.Size); }
        Node? node = new Node(); node?.val = 4; node?.next?.val = 5; Console.WriteLine(node!.val);
        Cnt /*@n*/c = new Cnt { V = 1 }; c += 2; Console.WriteLine(c.V + checked(c + c).V);
    }
}
