// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
abstract class B { public abstract string M<T>(T x) where T : struct, IComparable<T>; }
class D : B { static string Pick<U>(U u) where U : struct => "struct"; static string Pick(object o) => "obj";
  public override string M<T>(T x) { T? n = x; /*[sel*/string s = Pick(x) + (n.HasValue ? n.Value.CompareTo(x) : -1);/*]sel*/ return s; } }
class P { static void Main() { Console.WriteLine(new D().M(5)); } }
