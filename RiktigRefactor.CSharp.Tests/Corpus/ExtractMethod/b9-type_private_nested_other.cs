// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class Q { public class Pub { public int v = 1; } public static object Make() => new Pub(); }
class P<T> { public class Inner { public T v = default!; } public static void M() { var i = new Inner(); var j = new P<string>.Inner(); var k = (Q.Pub)Q.Make(); /*[sel*/string s = "" + i.v + j.v + k.v; var i2 = i; var j2 = j;/*]sel*/ Console.WriteLine(s + i2.v + j2.v); } }
class R { static void Main() { P<int>.M(); } }
