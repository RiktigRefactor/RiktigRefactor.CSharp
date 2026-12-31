// ATTACK a V
// ATTACK b Tt
using System;
record Box<T>(T /*@a*/Value) where T : struct { public T Get() => Value; } class P { static T F</*@b*/T>(Box<T> b) where T : struct => b.Get(); static void Main() { Console.WriteLine(F(new Box<int>(2) with { Value = 5 })); } }
