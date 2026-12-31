// ATTACK a Horiz
using System;
class P { static void Main() { Console.WriteLine(new Point(1).Show()); } }
record Point(int /*@a*/X) { public string Show() { var b = new System.Text.StringBuilder(); PrintMembers(b); return b.ToString(); } }
