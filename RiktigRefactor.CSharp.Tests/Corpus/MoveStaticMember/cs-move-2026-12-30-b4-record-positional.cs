// ATTACK a R
// ATTACK b R
// ATTACK c R
// ATTACK d R
using System; using System.Text;
class P { public static int /*@a*/X = 5; public static int /*@b*/Y = 6; public static void /*@c*/Deconstruct(int a) { } public static bool /*@d*/PrintMembers(StringBuilder b, int i) => false;
 static void Main() { Console.WriteLine(new R(1)); Console.WriteLine(X + Y); Deconstruct(1); PrintMembers(null!, 1); } }
record R(int X);
