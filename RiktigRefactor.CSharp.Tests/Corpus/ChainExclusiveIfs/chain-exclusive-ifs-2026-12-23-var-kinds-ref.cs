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
// ATTACK m -
// ATTACK n -
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
class P
{
    static int[] arr = { 1, 1, 1 };
    static int fld = 1;
    static void M0()
    {
        arr[0] = 1;
        foreach (ref var v in arr.AsSpan())
        {
            /*@a*/if (v == 1) {
            Console.WriteLine("M0 first");
            arr[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        }
    }
    static void M1()
    {
        arr[0] = 1;
        foreach (ref readonly var v in arr.AsSpan())
        {
            /*@b*/if (v == 1) {
            Console.WriteLine("M1 first");
            arr[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        }
    }
    static void M2()
    {
        arr[0] = 1;
        ref int v = ref arr[0];
        /*@c*/if (v == 1) {
            Console.WriteLine("M2 first");
            arr[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3()
    {
        arr[0] = 1;
        ref readonly int v = ref arr[0];
        /*@d*/if (v == 1) {
            Console.WriteLine("M3 first");
            arr[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void M4(ref int v)
    {
        /*@e*/if (v == 1) {
            Console.WriteLine("M4 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
    }
    static void M5(in int v)
    {
        /*@f*/if (v == 1) {
            Console.WriteLine("M5 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
    }
    static void M6(ref readonly int v)
    {
        /*@g*/if (v == 1) {
            Console.WriteLine("M6 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
    }
    static void M7(out int v)
    {
        v = 1;
        /*@h*/if (v == 1) {
            Console.WriteLine("M7 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
    }
    static void M8(scoped ref int v)
    {
        /*@i*/if (v == 1) {
            Console.WriteLine("M8 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
    }
    delegate void DR(ref int v);
    static void M9()
    {
        DR d = (ref int v) =>
        {
            /*@j*/if (v == 1) {
            Console.WriteLine("M9 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
        };
        fld = 1; d(ref fld);
        void L(in int v)
        {
            /*@k*/if (v == 1) {
            Console.WriteLine("M9L first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M9L second");
        }
        }
        fld = 1; L(fld);
    }
    static void M10()
    {
        arr[0] = 1;
        scoped ref int v = ref arr[0];
        /*@l*/if (v == 1) {
            Console.WriteLine("M10 first");
            arr[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M10 second");
        }
    }
    static void M11()
    {
        var list = new List<int> { 1 };
        foreach (ref var v in CollectionsMarshal.AsSpan(list))
        {
            /*@m*/if (v == 1) {
            Console.WriteLine("M11 first");
            list[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M11 second");
        }
        }
    }
    static void M12(params ReadOnlySpan<int> vs)
    {
        foreach (ref readonly var v in vs)
        {
            /*@n*/if (v == 1) {
            Console.WriteLine("M12 first");
            arr[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M12 second");
        }
        }
    }
    static void Main()
    {
        M0(); M1(); M2(); M3(); fld = 1; M4(ref fld); fld = 1; M5(fld); fld = 1; M6(in fld); M7(out fld); fld = 1; M8(ref fld); M9(); M10(); M11(); arr[0] = 1; M12(arr);
    }
}
