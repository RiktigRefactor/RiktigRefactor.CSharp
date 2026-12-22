// ATTACK a Make
using System; using System.Runtime.InteropServices;
class M : ICustomMarshaler { public static ICustomMarshaler /*@a*/GetInstance(string c) => new M(); public void CleanUpManagedData(object o) { } public void CleanUpNativeData(IntPtr p) { Marshal.FreeCoTaskMem(p); } public int GetNativeDataSize() => -1; public IntPtr MarshalManagedToNative(object o) => Marshal.StringToCoTaskMemUTF8((string)o); public object MarshalNativeToManaged(IntPtr p) => ""; }
class P { [DllImport("libc")] static extern nint strlen([MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(M))] string s);
  static void Main() { Console.WriteLine(strlen("abc")); } }
