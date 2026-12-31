// ATTACK a Total
using System;
using System.Runtime.CompilerServices;
class C { public int /*@a*/Count => 3; }
class P { static void Main() { var b = Microsoft.CSharp.RuntimeBinder.Binder.GetMember(0, "Count", typeof(P), new[] { Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo.Create(0, null) }); var s = CallSite<Func<CallSite, object, object>>.Create(b); Console.WriteLine(s.Target(s, new C())); } }
