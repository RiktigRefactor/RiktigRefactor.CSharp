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
class P
{
    static void T(string s) => Console.WriteLine(s);
    static void A(bool c, int k)
    {
        if (c)
        {
            while (true) { switch (k) { case 1: break; default: return; } if (k == 1) goto Out; }
            Out: ;
        }
        else
        {
            for (;;) { foreach (var q in new[] { 1 }) { break; } break; }
        }
        /*@a*/T("A");
    }
    static void B(bool c, int k)
    {
        if (c)
        {
            do { if (k == 1) continue; return; } while (false);
        }
        else
        {
            while (true) { try { break; } finally { T("fin"); } }
        }
        /*@b*/T("B");
    }
    static void C(bool c, int k)
    {
        if (c)
        {
            try { if (k == 1) throw new Exception(); return; } catch { }
        }
        else
        {
            try { return; } finally { T("fin"); }
        }
        /*@c*/T("C");
    }
    static void D(bool c, int k)
    {
        if (c)
        {
            switch (k) { case 1: return; case 2: return; }
        }
        else
        {
            switch (c) { case true: return; case false: break; }
        }
        /*@d*/T("D");
    }
    static void E(bool c, int k)
    {
        if (c)
        {
            const bool no = false;
            while (!no) { if (k == 1) break; return; }
        }
        else
        {
            for (int i = 0; ; i++) { if (i > k) goto done; }
            done:
            T("done");
        }
        /*@e*/T("E");
    }
    static void F(bool c, int k)
    {
        if (c)
        {
            lock (typeof(P)) { if (k == 1) return; }
        }
        else
        {
            using (null) { return; }
        }
        /*@f*/T("F");
    }
    static void G(bool c, int k)
    {
        if (c)
        {
            return;
            void L() { }
        }
        else
        {
            Action r = () => { return; };
            r();
        }
        /*@g*/T("G");
    }
    static void H(bool c, int k)
    {
        if (c)
        {
            _ = k == 1 ? 0 : throw new InvalidOperationException("thrown");
        }
        else
        {
            try { throw new Exception(); } catch (Exception) when (k == 1) { }
        }
        /*@h*/T("H");
    }
    static void I(bool c, int k)
    {
        if (c)
        {
            if (k == 1) { return; } else if (k == 2) { throw new Exception("x"); } else { }
        }
        else
        {
            checked { unchecked { if (k == 1) { return; } } }
        }
        /*@i*/T("I");
    }
    static void J(bool c, int k)
    {
        for (int n = 0; n < 2; n++)
        {
            if (c)
            {
                switch (k) { case 1: continue; default: break; }
            }
            else
            {
                do { break; } while (true);
            }
            /*@j*/T("J" + n);
        }
    }
    static void Try(Action a) { try { a(); } catch (Exception e) { T("ex " + e.Message); } }
    static void Main()
    {
        foreach (var c in new[] { true, false })
            foreach (var k in new[] { 1, 2, 3 })
            {
                T(c + " " + k);
                Try(() => A(c, k)); Try(() => B(c, k)); Try(() => C(c, k)); Try(() => D(c, k)); Try(() => E(c, k));
                Try(() => F(c, k)); Try(() => G(c, k)); Try(() => H(c, k)); Try(() => I(c, k)); Try(() => J(c, k));
            }
    }
}
