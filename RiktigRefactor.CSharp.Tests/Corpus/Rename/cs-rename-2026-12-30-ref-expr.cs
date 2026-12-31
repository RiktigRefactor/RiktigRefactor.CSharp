// ATTACK a T1
// ATTACK b M1
// ATTACK c F1
using System;
using System.Linq.Expressions;
class C { public int /*@a*/Total => 1; public static int /*@b*/M() => 2; public int /*@c*/Fld = 3; }
class P { static void Main() { var c = Expression.Constant(new C()); var e = Expression.Add(Expression.Property(c, "Total"), Expression.Add(Expression.Call(typeof(C), "M", null), Expression.PropertyOrField(c, "fld"))); Console.WriteLine(Expression.Lambda<Func<int>>(e).Compile()()); } }
