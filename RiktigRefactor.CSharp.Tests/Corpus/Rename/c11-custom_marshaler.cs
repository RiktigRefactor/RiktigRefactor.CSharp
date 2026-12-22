// ATTACK a Make
// ATTACK b GetInstance
using System; using System.Runtime.InteropServices;
class M : ICustomMarshaler { public static ICustomMarshaler /*@a*/GetInstance(string c) { Console.WriteLine("GetInstance"); return new M(); } public void CleanUpManagedData(object o) { } public void CleanUpNativeData(IntPtr p) { Marshal.FreeCoTaskMem(p); } public int GetNativeDataSize() => -1; public IntPtr MarshalManagedToNative(object o) => Marshal.StringToCoTaskMemUTF8((string)o); public object MarshalNativeToManaged(IntPtr p) => ""; }
class M2 : ICustomMarshaler { public static ICustomMarshaler /*@b*/Create(string c) { Console.WriteLine("Create"); return new M2(); } public void CleanUpManagedData(object o) { } public void CleanUpNativeData(IntPtr p) { Marshal.FreeCoTaskMem(p); } public int GetNativeDataSize() => -1; public IntPtr MarshalManagedToNative(object o) => Marshal.StringToCoTaskMemUTF8((string)o); public object MarshalNativeToManaged(IntPtr p) => ""; }
class P { [DllImport("libc")] static extern nint strlen([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(M))] string s);
  [DllImport("libc", EntryPoint = "strlen")] static extern nint strlen2([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(M2))] string s);
  static void Main() { try { Console.WriteLine(strlen("abc")); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } try { Console.WriteLine(strlen2("abcd")); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } M2.Create(""); } }
