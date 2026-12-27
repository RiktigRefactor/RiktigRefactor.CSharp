// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
// ATTACK f Pulled
// ATTACK g Pulled
using System;
class P { static int[] A = { 1, 2 }; static ref int At(int i) => ref A[i]; static void Inc(ref int x) => x++; static int Two(int a, ref int b) { b += 5; return a + b; }
 static void Main() { int v = 1; /*[a*/Inc(ref v); int w = v;/*]a*/ Console.WriteLine(v + w); /*[b*/At(0) = 9;/*]b*/ Console.WriteLine(A[0]); Console.WriteLine(/*[c*/Two(v, ref v)/*]c*/ + v); Console.WriteLine(Two(v, ref /*[d*/v/*]d*/)); ref int r = ref v; Console.WriteLine(/*[e*/r + v/*]e*/); r = 77; Console.WriteLine(v); Console.WriteLine(v + /*[f*/(v = 3)/*]f*/ + v); Console.WriteLine(v++ + /*[g*/v++ * 2/*]g*/ + v); } }
