// ATTACK a0 -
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
        /*@a0*/if (c)
        {
            x += 1;
            if (x > 4)
            {
                if (x > 3)
                {
                    if (x > 2)
                    {
                        if (x > 1)
                        {
                            if (x > 0)
                            {
                                if (x > -1)
                                {
                                    if (x > -2)
                                    {
                                        if (x > -3)
                                        {
                                            if (x > -4)
                                            {
                                                if (x > -5)
                                                {
                                                    if (x > -6)
                                                    {
                                                        if (x > -7)
                                                        {
                                                            if (x > -8)
                                                            {
                                                                if (x > -9)
                                                                {
                                                                    if (x > -10)
                                                                    {
                                                                        if (x > -11)
                                                                        {
                                                                            if (x > -12)
                                                                            {
                                                                                if (x > -13)
                                                                                {
                                                                                    if (x > -14)
                                                                                    {
                                                                                        if (x > -15)
                                                                                        {
                                                                                            if (x > -16)
                                                                                            {
                                                                                                if (x > -17)
                                                                                                {
                                                                                                    if (x > -18)
                                                                                                    {
                                                                                                        if (x > -19)
                                                                                                        {
                                                                                                            if (x > -20)
                                                                                                            {
                                                                                                                T(x);
                                                                                                            }
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        else
        {
            x -= 2;
            if (x > 4)
            {
                if (x > 3)
                {
                    if (x > 2)
                    {
                        if (x > 1)
                        {
                            if (x > 0)
                            {
                                if (x > -1)
                                {
                                    if (x > -2)
                                    {
                                        if (x > -3)
                                        {
                                            if (x > -4)
                                            {
                                                if (x > -5)
                                                {
                                                    if (x > -6)
                                                    {
                                                        if (x > -7)
                                                        {
                                                            if (x > -8)
                                                            {
                                                                if (x > -9)
                                                                {
                                                                    if (x > -10)
                                                                    {
                                                                        if (x > -11)
                                                                        {
                                                                            if (x > -12)
                                                                            {
                                                                                if (x > -13)
                                                                                {
                                                                                    if (x > -14)
                                                                                    {
                                                                                        if (x > -15)
                                                                                        {
                                                                                            if (x > -16)
                                                                                            {
                                                                                                if (x > -17)
                                                                                                {
                                                                                                    if (x > -18)
                                                                                                    {
                                                                                                        if (x > -19)
                                                                                                        {
                                                                                                            if (x > -20)
                                                                                                            {
                                                                                                                T(x);
                                                                                                            }
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        T("end " + x);
    }
}
