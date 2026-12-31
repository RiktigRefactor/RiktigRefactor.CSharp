// ATTACK a GetIt
// ATTACK b MM
using System;
using System.Runtime.InteropServices;
class /*@b*/M : ICustomMarshaler { public static ICustomMarshaler /*@a*/GetInstance(string s) => new M(); public object MarshalNativeToManaged(nint p) => ""; public nint MarshalManagedToNative(object o) => Marshal.StringToHGlobalAnsi(o + "abc"); public void CleanUpNativeData(nint p) => Marshal.FreeHGlobal(p); public void CleanUpManagedData(object o) { } public int GetNativeDataSize() => -1; }
class P { [DllImport("libc")] static extern nint strlen([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(M))] string s); static void Main() { try { Console.WriteLine(strlen("x")); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
