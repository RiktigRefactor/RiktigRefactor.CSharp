// ATTACK a B.Ext2
// ATTACK b B.Ext2
using System; using A; using B;
namespace A { public static class Ext { public static string /*@a*/Hi(this object o) => "A.obj"; public static string /*@b*/Yo(this int o) => "A.int"; } }
namespace B { public static class Ext2 { public static string Hi(this string s) => "B.str"; public static string Yo(this long o) => "B.long"; } }
class P { static void Main() { Console.WriteLine("s".Hi()); Console.WriteLine(1.Hi()); Console.WriteLine(1.Yo()); Console.WriteLine(1L.Yo()); } }
