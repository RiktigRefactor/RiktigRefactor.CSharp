// ATTACK a clib
// ATTACK b hidden
// ATTACK c X2
// ATTACK e FLAG2
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
class /*@a*/libc { }
class Other { public static int /*@b*/secret = 0; public const string /*@e*/FLAG = "x"; }
class T { private int secret() => 1; }
class /*@c*/MS : ICustomMarshaler
{
    public static ICustomMarshaler GetInstance(string cookie) => new MS();
    public void CleanUpManagedData(object o) { }
    public void CleanUpNativeData(IntPtr p) { }
    public int GetNativeDataSize() => -1;
    public IntPtr MarshalManagedToNative(object o) => new IntPtr(-6);
    public object MarshalNativeToManaged(IntPtr p) => "x";
}
class P
{
    [DllImport(nameof(libc), EntryPoint = "abs")] static extern int A(int x);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = nameof(Other.secret))] static extern int Acc(T t);
    [DllImport("libc", EntryPoint = "labs")] static extern nint A2([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = nameof(MS))] object o);
    [Conditional(nameof(Other.FLAG))] static void Cond() => Console.WriteLine("cond");
    static void Main()
    {
        try { Console.WriteLine(A(-4)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { Console.WriteLine(Acc(new T())); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { Console.WriteLine(A2("a")); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        Cond();
    }
}
