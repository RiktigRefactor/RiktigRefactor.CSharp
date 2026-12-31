// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System; using System.Runtime.CompilerServices;
class TagAttribute : Attribute { public string N; public TagAttribute([CallerFilePath] string f = "") { N = f.Contains("Q.cs") + ""; } }
class P
{
    [Tag] public static int /*@a*/F => 1;
    [Tag] public static int /*@b*/G;
    public static int /*@c*/H { [Tag] [return: Tag] get => 1; }
    static void Main() { foreach (var t in new[] { typeof(P), typeof(Q) }) foreach (var m in t.GetMembers()) foreach (var a in m.GetCustomAttributes(false)) if (a is TagAttribute x) Console.WriteLine(m.Name + x.N); }
}
//// FILE Q.cs
class Q { }
