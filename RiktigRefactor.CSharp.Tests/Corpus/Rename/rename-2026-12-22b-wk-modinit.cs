// ATTACK a MI
// ATTACK b ModuleInitializerAttribute
// ATTACK c CallerMemberNameAttribute
// ATTACK d CMN
// ATTACK e OverloadResolutionPriorityAttribute
// ATTACK f ORP
using System;
namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Method)] class /*@a*/ModuleInitializerAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method)] class /*@b*/Mi2 : Attribute { }
    [AttributeUsage(AttributeTargets.Parameter)] class /*@c*/Cmn2 : Attribute { }
    [AttributeUsage(AttributeTargets.Parameter)] class /*@d*/CallerLineNumberAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.All)] class /*@e*/Orp2 : Attribute { public Orp2(int p) { } }
    [AttributeUsage(AttributeTargets.All)] class /*@f*/OverloadResolutionPriorityAttribute : Attribute { public OverloadResolutionPriorityAttribute(int p) { } }
}
class P
{
    static int n;
    [System.Runtime.CompilerServices.ModuleInitializer] internal static void Init() { n += 1; }
    [System.Runtime.CompilerServices.Mi2] internal static void Init2() { n += 10; }
    static string Who([System.Runtime.CompilerServices.Cmn2] string s = "none") => s;
    static int Line([System.Runtime.CompilerServices.CallerLineNumber] int l = -1) => l > 0 ? 1 : 0;
    [System.Runtime.CompilerServices.Orp2(1)] static string O(object o) => "object";
    static string O(int o) => "int";
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)] static string O2(object o) => "object";
    static string O2(int o) => "int";
    static void Main()
    {
        Console.WriteLine(n);
        Console.WriteLine(Who());
        Console.WriteLine(Line());
        Console.WriteLine(O(1));
        Console.WriteLine(O2(1));
    }
}
