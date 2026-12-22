// ATTACK a System
namespace /*@a*/Sys.Runtime.CompilerServices { [System.AttributeUsage(System.AttributeTargets.Parameter)] class CallerMemberNameAttribute : System.Attribute { } }
class P { static void F([Sys.Runtime.CompilerServices.CallerMemberName] string s = "dflt") => System.Console.WriteLine(s); static void Main() { F(); } }
