// ATTACK a GetInstance
using System;
using System.Runtime.InteropServices;
class B : ICustomMarshaler { public static ICustomMarshaler GetInstance(string s) => new B(); public object MarshalNativeToManaged(nint p) => ""; public virtual nint MarshalManagedToNative(object o) => Marshal.StringToHGlobalAnsi(o + "abc"); public void CleanUpNativeData(nint p) => Marshal.FreeHGlobal(p); public void CleanUpManagedData(object o) { } public int GetNativeDataSize() => -1; }
class M : B { public static ICustomMarshaler /*@a*/G(string s) => new M(); public override nint MarshalManagedToNative(object o) => Marshal.StringToHGlobalAnsi(""); }
class P { [DllImport("libc")] static extern nint strlen([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(M))] string s); static void Main() { try { Console.WriteLine(strlen("x")); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
