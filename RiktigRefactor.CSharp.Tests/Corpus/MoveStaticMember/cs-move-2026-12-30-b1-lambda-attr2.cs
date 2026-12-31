// ATTACK a Q
using System;
class TagAttribute : Attribute { public string? N; public TagAttribute(string n) { N = n; } }
class P
{
    internal const string Name = "P";
    public static Func<int,int> /*@a*/F() => [Tag(Name)] (int x) => x;
    static void Main() { Console.WriteLine(((TagAttribute)F().Method.GetCustomAttributes(typeof(TagAttribute), false)[0]).N); }
}
class Q { const string Name = "Q"; class TagAttribute : Attribute { public string N = "bad"; } }
