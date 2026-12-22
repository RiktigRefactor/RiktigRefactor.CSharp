// ATTACK a len
// ATTACK b len2
// ATTACK c len3
// ATTACK d len4
// ATTACK e len5
using System.Runtime.InteropServices; using DI = System.Runtime.InteropServices.DllImportAttribute;
unsafe class P { [DllImport("libc")] static extern nint /*@a*/strlen(byte* s);
  class A { [DI("libc"), SuppressGCTransition] public static extern nint /*@b*/strlen(byte* s); }
  class B { [method: global::System.Runtime.InteropServices.DllImportAttribute("libc", SetLastError = false)] public static extern nint /*@c*/@strlen(byte* s); }
  class C { [DllImport("libc", EntryPoint = "strlen")] public static extern nint /*@d*/mylen(byte* s); }
  static void Main() { byte* s = stackalloc byte[] { 65, 66, 0 }; System.Console.WriteLine(strlen(s) + A.strlen(s) + B.strlen(s) + C.mylen(s)); 
    [DllImport("libc")] static extern nint /*@e*/strlen2(byte* s); try { strlen2(s); } catch (System.EntryPointNotFoundException) { System.Console.WriteLine("EPNF"); } } }
