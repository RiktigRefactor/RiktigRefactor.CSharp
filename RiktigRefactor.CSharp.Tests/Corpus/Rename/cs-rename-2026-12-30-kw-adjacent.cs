// ATTACK a bb
// ATTACK b return2
// ATTACK c c1
using System;
class P { static int /*@a*/a/**/=/**/1; static int F(int/**/ /*@b*/b)/**/{return/**/b;} static void Main() { int/*x*/ /*@c*/c=a+F(2);Console.WriteLine(c+a);} }
