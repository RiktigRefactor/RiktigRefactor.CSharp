// ATTACK a Q
#define FOO
using System;
using System.Diagnostics;
using System.Reflection;
class P
{
    [Mark] public static int /*@a*/Work(int x) => x + 1;
    static void Main() { Console.WriteLine(Work(1)); }
}
//// FILE L.cs
using System;
using System.Diagnostics;
[Conditional("FOO")] class MarkAttribute : Attribute { public MarkAttribute() { } }
//// FILE Q.cs
class Q { }
