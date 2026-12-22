// ATTACK a CompilerServices
// ATTACK b Runtime
// ATTACK c CallerMemberNameAttribute
namespace System.Run.Compiler { class X { } }
namespace Mine./*@b*/Run./*@a*/Services { [System.AttributeUsage(System.AttributeTargets.Parameter)] class /*@c*/CallerNameAttribute : System.Attribute { } }
class P { static void F([Mine.Run.Services.CallerName] string s = "dflt") => System.Console.WriteLine(s); static void Main() { F(); } }
