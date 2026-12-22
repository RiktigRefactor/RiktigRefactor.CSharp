// ATTACK sel Extracted
using System;
class P { int f = 2; int M(int a) => /*[sel*/a * f/*]sel*/; static void Main() { Console.WriteLine(new P().M(3)); } }
