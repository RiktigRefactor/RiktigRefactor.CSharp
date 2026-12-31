// ATTACK c Value
// ATTACK d HasValue
// ATTACK e TryGetValue
using System;
record class Cat(int N); record class Dog(int N); union Pet(Cat, Dog) { public int /*@c*/K => 4; public bool /*@d*/H() => false; public bool /*@e*/T(out Cat? c) { c = null; return false; } }
class P { static void Main() { Pet p = new Cat(3); Console.WriteLine(p switch { Cat c => c.N, Dog d => -d.N, null => 0 }); } }
