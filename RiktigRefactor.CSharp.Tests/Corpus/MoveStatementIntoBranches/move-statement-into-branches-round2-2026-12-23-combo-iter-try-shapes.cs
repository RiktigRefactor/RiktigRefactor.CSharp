// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
using System;
using System.Collections.Generic;
class P
{
    static readonly object gate = new object();
    static void T(object s) => Console.WriteLine(s);
    static IEnumerable<int> M_a(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@a*/acc += k;
            yield return acc;
        }
        yield return acc + 1000;
    }
    static IEnumerable<int> M_b(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@b*/T(acc);
            yield return acc;
        }
        yield return acc + 1000;
    }
    static IEnumerable<int> M_c(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@c*/yield break;
            yield return acc;
        }
        yield return acc + 1000;
    }
    static IEnumerable<int> M_d(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@d*/if (k > 1) { acc++; } else { acc--; }
            yield return acc;
        }
        yield return acc + 1000;
    }
    static IEnumerable<int> M_e(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@e*/for (int i = 0; i < k; i++) acc += i;
            yield return acc;
        }
        yield return acc + 1000;
    }
    static IEnumerable<int> M_f(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@f*/try { if (k == 2) throw new Exception("x"); acc++; } catch (Exception e) { T(e.Message); }
            yield return acc;
        }
        yield return acc + 1000;
    }
    static IEnumerable<int> M_g(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@g*/acc = acc > 2 ? checked(acc * 2) : acc switch { 0 => 1, _ => -acc };
            yield return acc;
        }
        yield return acc + 1000;
    }
    static IEnumerable<int> M_h(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@h*/yield return acc * 100;
            yield return acc;
        }
        yield return acc + 1000;
    }
    static IEnumerable<int> M_i(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@i*/continue;
            yield return acc;
        }
        yield return acc + 1000;
    }
    static IEnumerable<int> M_j(bool c, int k)
    {
        int acc = 0;
        foreach (var it in new[] { 1, 2 })
        {
            c = !c;
            if (c)
            {
                try { acc++; if (k == 1) continue; } finally { T("fin"); }
            }
            else
            {
                try { if (k == 2) throw new Exception("c"); } catch (Exception ex) when (ex.Message == "c") { T("caught"); }
            }
            /*@j*/throw new InvalidOperationException("S" + acc);
            yield return acc;
        }
        yield return acc + 1000;
    }
    static void Run(Func<bool, int, IEnumerable<int>> m)
    {
        foreach (var c in new[] { true, false })
            foreach (var k in new[] { 1, 2, 3 })
            {
                try { foreach (var v in m(c, k)) T(v); } catch (Exception e) { T("ex " + e.Message); }
            }
    }
    static void Main()
    {
        T("== a"); Run(M_a);
        T("== b"); Run(M_b);
        T("== c"); Run(M_c);
        T("== d"); Run(M_d);
        T("== e"); Run(M_e);
        T("== f"); Run(M_f);
        T("== g"); Run(M_g);
        T("== h"); Run(M_h);
        T("== i"); Run(M_i);
        T("== j"); Run(M_j);
    }
}
