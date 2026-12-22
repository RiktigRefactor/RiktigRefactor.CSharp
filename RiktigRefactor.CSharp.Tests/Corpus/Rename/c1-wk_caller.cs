// ATTACK a CallerMemberNameAttribute
// ATTACK b CompilerServices
namespace System.Runtime.CompilerServices { [System.AttributeUsage(System.AttributeTargets.Parameter)] class /*@a*/MyMarkAttribute : System.Attribute { } }
namespace System.Runtime./*@b*/CompilerServices2 { [System.AttributeUsage(System.AttributeTargets.Parameter)] class CallerFilePathAttribute : System.Attribute { } }
class P { static void F([System.Runtime.CompilerServices.MyMark] string s = "dflt", [System.Runtime.CompilerServices2.CallerFilePath] string t = "dflt2") => System.Console.WriteLine(s + (t == "dflt2")); static void Main() { F(); } }
