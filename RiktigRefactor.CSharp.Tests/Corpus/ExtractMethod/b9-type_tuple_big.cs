// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { var t = (1, 2, 3, 4, 5, 6, 7, 8, 9); int a = 1, b = 2, c = 3, d = 4, e = 5, f = 6, g = 7, h = 8, i = 9; /*[sel*/a++; b++; c++; d++; e++; f++; g++; h++; i++; var t2 = t; t2.Item9 = a;/*]sel*/ Console.WriteLine(a + b + c + d + e + f + g + h + i + t2.Item9 + t2.Rest.Item2); } }
