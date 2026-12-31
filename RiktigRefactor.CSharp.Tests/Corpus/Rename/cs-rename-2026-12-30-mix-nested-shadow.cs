// ATTACK a T
using System;
class A<T> { public class /*@a*/B { public Type G() => typeof(T); } } class P { static void Main() { Console.WriteLine(new A<int>.B().G()); } }
