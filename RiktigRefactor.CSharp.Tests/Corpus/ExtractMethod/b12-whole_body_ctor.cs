// ATTACK sel Extracted
using System;
class P { int f; P(int a) { /*[sel*/f = a * 2; Console.WriteLine(f);/*]sel*/ } static void Main() { new P(3); } }
