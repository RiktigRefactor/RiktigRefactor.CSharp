// ATTACK a Q --widen-accessibility
using System;
class B { public virtual string H(object i) => "B"; } class P : B { string H(int i) => "P"; public static string /*@a*/F(P p) => p.H(1); }
class Q { }
class M { static void Main() { object o = new P(); Console.WriteLine(((dynamic)o).H(1)); Console.WriteLine(((dynamic)o).H("s")); Console.WriteLine(P.F((P)o)); } }
