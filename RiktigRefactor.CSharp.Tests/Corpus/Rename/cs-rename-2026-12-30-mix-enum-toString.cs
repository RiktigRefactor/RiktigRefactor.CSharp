// ATTACK a A2
using System;
enum E { A = 1, /*@a*/B = 1 } class P { static void Main() { Console.WriteLine((int)Enum.Parse<E>("A")); Console.WriteLine(Enum.GetNames<E>().Length); } }
