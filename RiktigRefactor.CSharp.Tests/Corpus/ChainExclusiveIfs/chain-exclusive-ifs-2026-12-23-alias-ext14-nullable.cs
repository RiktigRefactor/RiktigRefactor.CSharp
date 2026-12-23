// ATTACK m0 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
enum E { Z, A, B }
static class X
{
    extension(ref int x)
    {
        public void Bump() { x = 2; }
        public int P { get { x = 2; return 0; } set { x = 2; } }
    }
    extension(ref E x)
    {
        public void Bump() { x = E.B; }
        public int P { get { x = E.B; return 0; } set { x = E.B; } }
    }
    extension(in int x)
    {
        public void BumpIn() { Unsafe.AsRef(in x) = 2; }
        public int PIn { get { Unsafe.AsRef(in x) = 2; return 0; } }
    }
    extension(ref int? x)
    {
        public void BumpN() { x = 2; }
    }
    public static void Deconstruct(this in int x, out int a, out int b) { Unsafe.AsRef(in x) = 2; a = b = 0; }
    public static void Old(this ref E x) { x = E.B; }
    public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this in int x) { Unsafe.AsRef(in x) = 2; return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); }
    public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this in int x) { Unsafe.AsRef(in x) = 2; return System.Linq.Enumerable.Empty<int>().GetEnumerator(); }
}
class P
{
    static void M0(int? v)
    {
        
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            v.BumpN();
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new int?[] { 0, 1, 2, null }) M0(x);
    }
}
