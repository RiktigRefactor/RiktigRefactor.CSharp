// ATTACK a Message
// ATTACK b StackTrace
// ATTACK c Data
using System;
class A : Exception { public virtual string /*@a*/M => "m"; public string /*@b*/S => "s"; public int /*@c*/D => 1; }
class P { static void Main() { Exception e = new A(); Console.WriteLine(e.Message.Length); Console.WriteLine(((A)e).M + ((A)e).S + ((A)e).D); } }
