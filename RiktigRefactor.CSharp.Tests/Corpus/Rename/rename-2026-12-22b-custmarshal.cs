// ATTACK a Make
// ATTACK b M2
// ATTACK c GetInstance
// ATTACK d M3
using System;
using System.Runtime.InteropServices;
class /*@b*/M : ICustomMarshaler
{
    public static ICustomMarshaler /*@a*/GetInstance(string cookie) => new M();
    public void CleanUpManagedData(object o) { }
    public void CleanUpNativeData(IntPtr p) { }
    public int GetNativeDataSize() => -1;
    public IntPtr MarshalManagedToNative(object o) => new IntPtr(-5);
    public object MarshalNativeToManaged(IntPtr p) => "x";
}
class /*@d*/MS : ICustomMarshaler
{
    public static ICustomMarshaler GetInstance(string cookie) => new MS();
    public void CleanUpManagedData(object o) { }
    public void CleanUpNativeData(IntPtr p) { }
    public int GetNativeDataSize() => -1;
    public IntPtr MarshalManagedToNative(object o) => new IntPtr(-6);
    public object MarshalNativeToManaged(IntPtr p) => "x";
}
class N : ICustomMarshaler
{
    public static ICustomMarshaler /*@c*/Create(string cookie) => new N();
    public void CleanUpManagedData(object o) { }
    public void CleanUpNativeData(IntPtr p) { }
    public int GetNativeDataSize() => -1;
    public IntPtr MarshalManagedToNative(object o) => new IntPtr(-7);
    public object MarshalNativeToManaged(IntPtr p) => "x";
}
class P
{
    [DllImport("libc", EntryPoint = "labs")] static extern nint A1([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(M))] object o);
    [DllImport("libc", EntryPoint = "labs")] static extern nint A2([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "MS")] object o);
    [DllImport("libc", EntryPoint = "labs")] static extern nint A3([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(N))] object o);
    static void Main()
    {
        try { Console.WriteLine(A1("a")); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { Console.WriteLine(A2("a")); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { Console.WriteLine(A3("a")); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
