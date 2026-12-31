// ATTACK a Q
// ATTACK b Q2
// ATTACK c Q3
// ATTACK d Q4
using System; using System.Runtime.InteropServices; using System.Diagnostics; using System.Diagnostics.CodeAnalysis;
class P { public static int /*@a*/F() => 1; public static int /*@b*/G() => 1; public static int /*@c*/H() => 1; public static int /*@d*/I() => 1; static void Main() => Console.WriteLine(F() + G() + H() + I()); }
[BestFitMapping(false, ThrowOnUnmappableChar = true)] class Q { }
[StackTraceHidden] class Q2 { }
[Obsolete] class Q3 { }
[DebuggerNonUserCode, ExcludeFromCodeCoverage, ComVisible(false)] class Q4 { }
