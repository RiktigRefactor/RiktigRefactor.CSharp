// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
// ATTACK f Pulled
using System;
class P { static int F(int k) { int r = 0; try { /*[a*/if (k == 0) throw new InvalidOperationException(); int d = 10 / k; Console.WriteLine(d);/*]a*/ r = 1; } catch (InvalidOperationException) when (k == 0) { r = 2; } catch (DivideByZeroException) { r = 3; } finally { /*[b*/Console.WriteLine("fin" + r);/*]b*/ } int u; /*[c*/if (k > 0) u = 1; else u = 2;/*]c*/ /*[d*/int[] ar = new int[k]; ar[k - 1] = u;/*]d*/ return r + u + ar.Length; }
 static void G(object o) { try { try { /*[e*/_ = o.ToString();/*]e*/ } catch (NullReferenceException e) when (Log("filter")) { /*[f*/Console.WriteLine("c"); throw;/*]f*/ } finally { Console.WriteLine("inner"); } } catch (Exception x) { Console.WriteLine(x.GetType()); } } static bool Log(string s) { Console.WriteLine(s); return true; }
 static void Main() { Console.WriteLine(F(2)); try { F(0); } catch (Exception e) { Console.WriteLine(e.GetType()); } G(null); G(1); } }
