// ATTACK a Q
using System; using System.Runtime.CompilerServices;
class TagAttribute : Attribute { public string N; public TagAttribute([CallerFilePath] string f = "", [CallerMemberName] string m = "") { N = f.Contains("Q.cs") + m; } }
class P
{
    [Tag] public static void /*@a*/F() { }
    static void Main() { Console.WriteLine(((TagAttribute)((Action)F).Method.GetCustomAttributes(typeof(TagAttribute), false)[0]).N); }
}
//// FILE Q.cs
class Q { }
