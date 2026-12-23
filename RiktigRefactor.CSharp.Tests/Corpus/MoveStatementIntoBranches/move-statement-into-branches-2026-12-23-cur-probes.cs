// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Log("t");
        }
        /*@b*/else
        {
            Log("e");
        /*@c*/}
        /*@a*/if (k > 1)
        {
            Log("big");
        }
        else
        {
            Log("small");
        }
        Log(/*@d*/"s" + k);
        /*@e*/
    /*@g*/
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { Run(k); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}
/*@h*/class Z { /*@i*/int q; }
/*@j*/
