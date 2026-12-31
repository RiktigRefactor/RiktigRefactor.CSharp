// ATTACK a Q
using System; using System.Runtime.CompilerServices;
class TagAttribute : Attribute { public string N; public TagAttribute([CallerFilePath] string f = "") { N = f.Contains("Q.cs") + ""; } }
class P
{
    public static void /*@a*/F([Tag] int x) { }
    static void Main() { Console.WriteLine(((TagAttribute)((Action<int>)F).Method.GetParameters()[0].GetCustomAttributes(typeof(TagAttribute), false)[0]).N); }
}
//// FILE Q.cs
class Q { }
