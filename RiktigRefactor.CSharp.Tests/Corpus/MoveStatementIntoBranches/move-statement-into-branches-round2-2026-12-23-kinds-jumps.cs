// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
class P
{
    static void T(object s) => Console.WriteLine(s);
    static int[] store = { 1, 2 };
    static ref int A(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
            return ref store[1];
        }
        /*@a*/return ref store[0];
    }
    static void B(bool c, int k)
    {
        int n = 0;
    again:
        n++;
        if (c)
        {
            T("t" + n);
        }
        else
        {
            T("e" + n);
        }
        /*@b*/if (n < k) goto again;
        T("done");
    }
    static void C(bool c, int k)
    {
        switch (k)
        {
            case 1:
                if (c)
                {
                    T("t");
                }
                else
                {
                    T("e");
                }
                /*@c*/goto case 2;
            case 2:
                T("two");
                if (c)
                {
                    T("t2");
                }
                else
                {
                    T("e2");
                }
                /*@d*/break;
            default:
                if (c)
                {
                    T("dt");
                }
                else
                {
                    T("de");
                    break;
                }
                /*@e*/goto case 1;
        }
    }
    static void F(bool c, int k)
    {
        try
        {
            try { throw new InvalidOperationException("inner"); }
            catch (Exception)
            {
                if (c)
                {
                    T("t");
                }
                else
                {
                    T("e");
                }
                /*@f*/throw;
            }
        }
        catch (Exception e) { T(e.Message); }
    }
    static void G(bool c, int k)
    {
        for (int i = 0; i < 3; i++)
        {
            foreach (var j in new[] { 1, 2 })
            {
                if (c ^ (j == 1))
                {
                    T("t" + i + j);
                }
                else
                {
                    T("e" + i + j);
                }
                /*@g*/continue;
            }
            if (i == k)
            {
                T("k");
            }
            else
            {
                T("not k");
                continue;
            }
            /*@h*/break;
        }
    }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            A(c)++; T(store[0] + "," + store[1]);
            B(c, 2); C(c, 1); C(c, 2); C(c, 3); F(c, 1); G(c, 1);
        }
    }
}
