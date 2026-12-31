// ATTACK a Slice
// ATTACK b Count
// ATTACK c Ll
using System;
class A { public int /*@c*/Length => 3; public int /*@b*/N => 9; public int this[int i] => i; public string this[Range r] => "r"; public string /*@a*/S(int a, int b) => "s"; }
class P { static void Main() { var a = new A(); Console.WriteLine(a[^1]); Console.WriteLine(a[1..]); Console.WriteLine(a is [0, ..]); } }
