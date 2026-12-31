// ATTACK a Acc
using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
class P { [UnsafeAccessor(UnsafeAccessorKind.Field)] static extern ref int /*@a*/_size(List<int> c); static void Main() { Console.WriteLine(_size(new List<int> { 1, 2 })); } }
