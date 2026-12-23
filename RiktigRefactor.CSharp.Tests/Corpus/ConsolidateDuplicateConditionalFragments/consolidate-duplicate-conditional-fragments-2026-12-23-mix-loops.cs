// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    class D : IDisposable { string n; public D(string n) { this.n = n; } public void Dispose() => T("dispose " + n); }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int x = 0;
        for (int i = 0; i < 5; i++)
        {
            try
            {
                switch (i % 3)
                {
                    case 0:
                        /*@a*/if (c)
                        {
                            x += 1;
                            if (x > 3) break;
                        }
                        else
                        {
                            x += 2;
                            if (x > 3) break;
                        }
                        T("after0 " + x);
                        break;
                    case 1:
                        /*@b*/if (c)
                        {
                            x += 1;
                            if (x > 3) continue;
                        }
                        else
                        {
                            x += 2;
                            if (x > 3) continue;
                        }
                        T("after1 " + x);
                        break;
                    default:
                        /*@d*/if (c)
                        {
                            if (x == 2) return;
                            x += 1;
                            continue;
                        }
                        else if (x > 4)
                        {
                            if (x == 6) throw new Exception("six");
                            x += 5;
                            continue;
                        }
                        else
                        {
                            x += 2;
                            continue;
                        }
                }
                /*@e*/if (x % 2 == 0)
                {
                    using (new D("in" + i)) { x++; }
                    T("tail " + x);
                }
                else
                {
                    foreach (var q in new[] { 1 }) { if (q == 1) break; }
                    T("tail " + x);
                }
            }
            catch (Exception e) when (e.Message == "six")
            {
                T("caught");
            }
            finally
            {
                /*@f*/if (i % 2 == 0)
                {
                    x++;
                    T("fin " + i + " " + x);
                }
                else
                {
                    x--;
                    T("fin " + i + " " + x);
                }
            }
        }
        T(x);
    }
}
