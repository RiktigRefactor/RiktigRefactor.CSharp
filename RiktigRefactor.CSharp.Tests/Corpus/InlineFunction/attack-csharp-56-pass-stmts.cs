// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    struct Pt { public int X; public void Move() => X++; public override string ToString() => "Pt" + X; }
    static Pt origin;
    static int counter;
    static Pt Origin(int dx)
    {
        var moved = dx;
        return origin;
    }
    static int Inc(int by)
    {
        var old = counter;
        return counter += by;
    }
    static int Post(int by)
    {
        var note = by;
        return counter++;
    }
    static List<int> Make(int n)
    {
        var size = n;
        return new List<int>(size);
    }
    static int Call(int n)
    {
        var size = n;
        return Math.Abs(size);
    }
    static int[] arr = { 1, 2, 3 };
    static int[] Arr(int n)
    {
        var k = n;
        return arr;
    }
    static void Main()
    {
        {
            /*@a*/Origin(1).Move();
            L(origin);
        }
        {
            var p = /*@b*/Origin(2);
            p.Move();
            L(origin + " " + p);
        }
        {
            /*@c*/Inc(2);
            L(counter);
        }
        {
            /*@d*/Post(3);
            L(counter);
        }
        {
            /*@e*/Make(3);
            L("made");
        }
        {
            /*@f*/Call(-3);
            L("called");
        }
        {
            /*@g*/Arr(1)[0] = 50;
            L(arr[0]);
        }
        {
            L(/*@h*/Origin(3).ToString());
        }
    }
}
