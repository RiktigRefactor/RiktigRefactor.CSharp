// ATTACK a M1
// ATTACK b B1
// ATTACK c D1
// ATTACK d G1
using System;
using System.Reflection;
namespace /*@a*/N { class /*@b*/B { public class /*@c*/D { } } class /*@d*/G<T> { } }
class P { static void Main() { Console.WriteLine(Type.GetType("N.B+D") != null); Console.WriteLine(Type.GetType("N.G`1[[N.B]]") != null); } }
