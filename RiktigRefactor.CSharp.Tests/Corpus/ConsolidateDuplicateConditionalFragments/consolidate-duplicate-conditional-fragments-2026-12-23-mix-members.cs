// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    struct S
    {
        public int A; public readonly int B;
        public S(bool c)
        {
            /*@a*/if (c)
            {
                A = 1;
                B = 5;
            }
            else
            {
                A = 2;
                B = 5;
            }
        }
    }
    class G<X>
    {
        X? last;
        public string M(bool c, X v)
        {
            /*@b*/if (c)
            {
                last = v;
                return typeof(X).Name + last;
            }
            else
            {
                last = default;
                return typeof(X).Name + last;
            }
        }
    }
    class Bas { public virtual string V(bool c) => "base"; }
    class Der : Bas
    {
        public override string V(bool c)
        {
            string r = "";
            /*@d*/if (c)
            {
                r = "t";
                return r + base.V(c) + this.GetType().Name;
            }
            else
            {
                r = "f";
                return r + base.V(c) + this.GetType().Name;
            }
        }
    }
    static void M(bool c, out int r)
    {
        /*@e*/if (c)
        {
            T("t");
            r = 1;
        }
        else
        {
            T("f");
            r = 1;
        }
    }
    static int Rec(bool c, int n)
    {
        if (n == 0) return 0;
        /*@f*/if (c)
        {
            T("t" + n);
            return 1 + Rec(!c, n - 1);
        }
        else
        {
            T("f" + n);
            return 1 + Rec(!c, n - 1);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        var s = new S(c);
        T(s.A + " " + s.B);
        T(new G<int>().M(c, 5) + new G<string>().M(c, "q"));
        T(new Der().V(c));
        M(c, out var r); T(r);
        T(Rec(c, 3));
        var lam = (bool z) =>
        {
            int k = 0;
            /*@g*/if (z)
            {
                k++;
                return k + 0.5;
            }
            else
            {
                k--;
                return k + 0.5;
            }
        };
        T(lam(c));
    }
}
