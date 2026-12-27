// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
#define TRACE
using System; using System.Diagnostics; using System.Runtime.CompilerServices;
class P { [Conditional("TRACE")] static void Tr(string s, [CallerArgumentExpression("s")] string e = "") => Console.WriteLine(s + e); [Conditional("NOPE")] static void No(int i) => Console.WriteLine("no" + i);
 static void Main() { int i = 1; /*[a*/Tr("a" + i); No(i++); i += 2;/*]a*/ Console.WriteLine(i); /*[b*/No(i++);/*]b*/ Console.WriteLine(i); /*[c*/Tr($"{i}"); Debug.Assert(i > 0, "x");/*]c*/ } }
