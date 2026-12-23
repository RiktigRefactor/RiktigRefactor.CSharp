// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int x = 0;
        switch (c ? 1 : 2)
        {
            case 1:
                /*@a*/if (x == 0)
                {
                    x++;
                    break;
                }
                else
                {
                    x--;
                    break;
                }
            case 2:
                /*@b*/if (x == 0)
                {
                    x += 5;
                    T(x);
                }
                else
                {
                    x -= 5;
                    T(x);
                }
                goto case 1;
            default:
                /*@d*/if (x == 0)
                {
                    x += 5;
                    goto case 1;
                }
                else
                {
                    x -= 5;
                    goto case 1;
                }
        }
        T(x);
        L:
        /*@e*/if (x < 3)
        {
            x += 2;
            T(x);
        }
        else
        {
            x += 3;
            T(x);
        }
        if (x < 9) goto L;
        Action act = () =>
        {
            /*@f*/if (x < 3)
            {
                x += 2;
                T(x);
            }
            else
            {
                x += 3;
                T(x);
            }
        };
        act();
        Func<int> fn = delegate
        {
            /*@g*/if (x < 3)
            {
                x += 2;
                return x;
            }
            else
            {
                x += 3;
                return x;
            }
        };
        T(fn());
        checked
        {
            /*@h*/if (c)
            {
                x += 2;
                T(x + 1);
            }
            else
            {
                x += 3;
                T(x + 1);
            }
        }
        try
        {
            /*@i*/if (c)
            {
                x += 2;
                throw new Exception("e" + x);
            }
            else
            {
                x += 3;
                throw new Exception("e" + x);
            }
        }
        catch (Exception e) when (e.Message.Length > 0)
        {
            /*@j*/if (c)
            {
                x += 2;
                T(e.Message);
            }
            else
            {
                x += 3;
                T(e.Message);
            }
        }
        finally
        {
            /*@k*/if (c)
            {
                x += 2;
                T(x);
            }
            else
            {
                x += 3;
                T(x);
            }
        }
        try
        {
            try { throw new Exception("in"); }
            catch
            {
                /*@l*/if (c)
                {
                    x += 2;
                    throw;
                }
                else
                {
                    x += 3;
                    throw;
                }
            }
        }
        catch (Exception e) { T(e.Message + x); }
        unsafe
        {
            int z = x; int* p = &z;
            /*@m*/if (c)
            {
                x += 2;
                T(*p);
            }
            else
            {
                x += 3;
                T(*p);
            }
        }
        lock (act)
        {
            /*@n*/if (c)
            {
                x += 2;
                T(x);
            }
            else
            {
                x += 3;
                T(x);
            }
        }
        {
            /*@o*/if (c)
            {
                x += 2;
                T(x);
            }
            else
            {
                x += 3;
                T(x);
            }
            int y = x;
            T(y);
        }
    }
}
