// ATTACK a0 -
// ATTACK a1 -
// ATTACK a2 -
// ATTACK a3 -
using System;
using System.Runtime.InteropServices;
[StructLayout(LayoutKind.Explicit)]
struct U { [FieldOffset(0)] public byte B; [FieldOffset(0)] public bool Flag; public static bool Of(byte v) => new U { B = v }.Flag; }
class P
{
    static bool sf, sa; bool f; static readonly bool RO = U.Of(1);
    static bool Pr => sf;
    static bool Id(bool v) => v;
    static void Go(byte va, byte vb, bool pb, in bool ib, P self)
    {
        bool a = U.Of(va), b = U.Of(vb), nb = false; sf = b; sa = a; self.f = b; var arr = new[] { b }; ref bool rb = ref b; var t = (b, 1); var u = new U { B = vb }; bool cap = b; Func<bool> fn = () => cap;
        /*@a0*/if (a)
        {
            if ((bool)(object)b)
            {
                Console.Write("local ");
            }
        }
        /*@a1*/if (Id(a))
        {
            if ((bool)(object)b)
            {
                Console.Write("call ");
            }
        }
        /*@a2*/if (pb && a)
        {
            if ((bool)(object)b)
            {
                Console.Write("and ");
            }
        }
        /*@a3*/if (sa)
        {
            if ((bool)(object)b)
            {
                Console.Write("field ");
            }
        }
        Console.WriteLine();
    }
    static void Main()
    {
        foreach (byte va in new byte[] { 0, 1, 2, 3 })
            foreach (byte vb in new byte[] { 0, 1, 4 })
                Go(va, vb, U.Of(vb), U.Of(vb), new P());
    }
}
