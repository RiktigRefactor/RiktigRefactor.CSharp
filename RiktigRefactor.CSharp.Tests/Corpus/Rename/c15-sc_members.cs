// ATTACK a Name
// ATTACK b Name
// ATTACK c T
// ATTACK d Inner
// ATTACK e P
// ATTACK f Value
using System;
class Base { protected string Name = "base-name"; public static string Value = "base-val"; }
class Outer { static string Name = "outer"; static string /*@f*/Val = "outer-val"; class /*@d*/Nested : Base { public string Get() { string /*@a*/local = "local"; return local + Name + Outer.Name + Val + Value; } public string /*@b*/Other => "other" + Name; }
  class Inner { } class G</*@c*/U> { public U? x; public string F() => typeof(U).Name + typeof(T).Name; } class T { }
  public static void Run() { Console.WriteLine(new Nested().Get() + new Nested().Other + new G<int>().F()); } }
class /*@e*/Q { public static string P = "QP"; static void Main() { Outer.Run(); Console.WriteLine(P + Q.P); } }
