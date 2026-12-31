// ATTACK a String
using System;
class A</*@a*/T> { public Type G() => typeof(String); public Type H() => typeof(T); } class P { static void Main() { Console.WriteLine(new A<int>().G()); } }
