// ATTACK a IgnoresAccessChecksToAttribute
using System;
[assembly: System.Runtime.CompilerServices.Ign("System.Private.CoreLib")]
namespace System.Runtime.CompilerServices { [AttributeUsage(AttributeTargets.Assembly)] class /*@a*/IgnAttribute(string s) : Attribute { } }
class P { static void Main() { var d = new System.Reflection.Emit.DynamicMethod("x", typeof(int), null, typeof(P).Module, false); Console.WriteLine(d.Name.Length); } }
