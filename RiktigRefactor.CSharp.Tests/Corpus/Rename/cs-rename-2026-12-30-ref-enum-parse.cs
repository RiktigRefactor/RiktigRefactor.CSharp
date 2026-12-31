// ATTACK a Blue
using System;
enum E { /*@a*/Red = 4 } class P { static void Main() { Console.WriteLine((int)Enum.Parse<E>("Red")); } }
