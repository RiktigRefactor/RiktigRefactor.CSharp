// ATTACK a Q
using System;
using System.Linq;
using System.Diagnostics;
[Conditional("FOO")] class TagAttribute : Attribute { }
class P
{
    static void Main() { Delegate d = (Action)R.F; Console.WriteLine(d.Method.GetCustomAttributes(false).Length); }
}
//// FILE R.cs
#define FOO
using System;
class R { [Tag] public static void /*@a*/F() { } }
//// FILE Q.cs
class Q { }
