// ATTACK a Zero
using System;
enum E { A = 1, /*@a*/B = 2, Zero = 0 } class P { static void Main() { Console.WriteLine((int)E.B); } }
