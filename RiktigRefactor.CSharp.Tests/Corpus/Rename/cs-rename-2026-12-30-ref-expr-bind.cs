// ATTACK a T1
using System;
using System.Linq.Expressions;
class C { public int /*@a*/Total => 1; }
class P { static void Main() { var p = Expression.Parameter(typeof(C)); var e = Expression.Lambda<Func<C, int>>(Expression.PropertyOrField(p, "total"), p); Console.WriteLine(e.Compile()(new C())); } }
