// ATTACK a W
// ATTACK b X2
// ATTACK c Value2
using System;
record class /*@a*/Cat(int N); record class /*@b*/Dog(int N); union Pet(Cat, Dog) { public int /*@c*/K => this switch { Cat c => c.N, Dog d => -d.N }; }
class P { static void Main() { Pet p = new Dog(3); Console.WriteLine(p.K); Console.WriteLine(p is Dog { N: 3 }); } }
