// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
using System; using System.Diagnostics; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
class P { [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.Synchronized)] static int A(int x) { /*[a*/x += 2; Console.WriteLine(System.Threading.Monitor.IsEntered(typeof(P)));/*]a*/ return x; }
 [UnmanagedCallersOnly] static int B(int x) { return /*[b*/x * 2/*]b*/; } [return: NotNullIfNotNull2] static string C(string s) => /*[c*/s + "x"/*]c*/; [DebuggerStepThrough] static int D(int a) => /*[d*/a - 1/*]d*/; [Obsolete] static int E(int a) => /*[e*/a - 3/*]e*/;
 static unsafe void Main() { Console.WriteLine(A(1)); delegate* unmanaged<int, int> f = &B; Console.WriteLine(f(4)); Console.WriteLine(C("s")); Console.WriteLine(D(1)); } } class NotNullIfNotNull2Attribute : Attribute { }
