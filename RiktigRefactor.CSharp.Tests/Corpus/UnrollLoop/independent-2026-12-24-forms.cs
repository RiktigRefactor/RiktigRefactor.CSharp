// ATTACK a0 -
// ATTACK a1 -
// ATTACK a2 -
// ATTACK a3 -
// ATTACK a4 -
// ATTACK a5 -
// ATTACK a6 -
// ATTACK a7 -
// ATTACK a8 -
// ATTACK a9 -
// ATTACK a10 -
// ATTACK a11 -
// ATTACK a12 -
// ATTACK a13 -
// ATTACK a14 -
// ATTACK a15 -
// ATTACK a16 -
// ATTACK a17 -
// ATTACK a18 -
// ATTACK a19 -
// ATTACK a20 -
// ATTACK a21 -
// ATTACK a22 -
// ATTACK a23 -
// ATTACK a24 -
// ATTACK a25 -
// ATTACK a26 -
// ATTACK a27 -
// ATTACK a28 -
// ATTACK a29 -
// ATTACK a30 -
// ATTACK a31 -
// ATTACK a32 -
// ATTACK a33 -
// ATTACK a34 -
// ATTACK a35 -
// ATTACK a36 -
// ATTACK a37 -
// ATTACK a38 -
using System;
using System.Collections.Generic;
using System.Linq;
enum E { A, B }
class P
{
    public static int sf = 1;
    static int[] arr = { 9 };
    static Action keep;
    static int Bump() => ++sf;
    static int K(int x) => 1; static int K(long x) => 20; static int K(object x) => 300; static int K(byte x) => 4000; static int K(double x) => 50000; static int K(char x) => 7; static int K(int? x) => 600000; static int K(E x) => 8; static int K(string x) => 9; static int K(uint x) => 11;
    static int T0()
    {
        var set = new HashSet<Action>();
        /*@a0*/foreach (var x in new[] { 1, 2 })
        {
            set.Add(() => Console.Write(""));
        }
        return set.Count;
    }
    static int T1()
    {
        var set = new HashSet<Action>();
        /*@a1*/for (int i = 0; i < 2; i++)
        {
            set.Add(() => Console.Write(""));
        }
        return set.Count;
    }
    static int T2()
    {
        var set = new HashSet<Delegate>();
        /*@a2*/foreach (var x in new[] { 1, 2 })
        {
            set.Add(Bump);
            set.Add(static (int q) => q);
        }
        return set.Count;
    }
    static int T3()
    {
        int r = 0;
        /*@a3*/foreach (byte b in new[] { 300, 2 })
        {
            r += b;
        }
        return r;
    }
    static int T4()
    {
        int r = 0;
        /*@a4*/foreach (long b in new[] { 1, 2 })
        {
            r += K(b);
        }
        return r;
    }
    static int T5()
    {
        int r = 0;
        /*@a5*/foreach (var b in new long[] { 1, 2 })
        {
            r += K(b);
        }
        return r;
    }
    static int T6()
    {
        int r = 0;
        /*@a6*/foreach (var b in new[] { 1, 2L })
        {
            r += K(b);
        }
        return r;
    }
    static int T7()
    {
        int r = 0;
        /*@a7*/foreach (var b in new object[] { 1, "a" })
        {
            r += K(b);
        }
        return r;
    }
    static int T8()
    {
        int r = 0;
        /*@a8*/foreach (var b in new[] { 1, 2, 3 })
        {
            if (b == 2) continue;
            if (b == 3) break;
            r += b;
        }
        return r;
    }
    static int T9()
    {
        int r = 0;
        /*@a9*/for (int i = 0; i < 4; i++)
        {
            if (i == 1) continue;
            if (i == 3) break;
            r += i;
        }
        return r;
    }
    static int T10()
    {
        int r = 0;
        /*@a10*/for (int i = 0; i < 4; i++)
        {
            r += i;
            i++;
        }
        return r;
    }
    static int T11()
    {
        int r = 0;
        /*@a11*/for (int i = 0; i < 3; i++)
        {
            r += Bump();
            if (sf > 2) return r;
        }
        return -r;
    }
    static int T12()
    {
        var fs = new List<Func<int>>();
        /*@a12*/for (int i = 0; i < 2; i++)
        {
            fs.Add(() => i);
        }
        return fs[0]() * 10 + fs[1]();
    }
    static int T13()
    {
        var fs = new List<Func<int>>();
        /*@a13*/foreach (var i in new[] { 1, 2 })
        {
            fs.Add(() => i);
        }
        return fs[0]() * 10 + fs[1]();
    }
    static int T14()
    {
        int r = 0;
        /*@a14*/foreach (var i in new[] { Bump(), Bump() })
        {
            r += i + sf;
        }
        return r;
    }
    static int T15()
    {
        int r = 0;
        /*@a15*/foreach (var i in new[] { 1, 2 })
        {
            int once = 0;
            once++;
            r += once;
            static int Sq(int v) => v * v;
            r += Sq(i);
        }
        return r;
    }
    static int T16()
    {
        int r = 0;
        /*@a16*/for (int i = 0; i < 2; i++)
        {
            Span<int> s = stackalloc int[1];
            r += s[0] + i;
        }
        return r;
    }
    static int T17()
    {
        int r = 0;
        /*@a17*/for (int i = 0; i < 2; i++)
            r += i;
        return r;
    }
    static int T18()
    {
        int r = 0;
        /*@a18*/for (int i = 2; i > 0; i--)
        {
            r = r * 10 + i;
        }
        return r;
    }
    static int T19()
    {
        int r = 0;
        /*@a19*/for (int i = 0; i <= 2; i += 2)
        {
            r = r * 10 + i;
        }
        return r;
    }
    static int T20()
    {
        int r = 0;
        /*@a20*/for (int i = 0, j = 5; i < 2; i++, j--)
        {
            r += j;
        }
        return r;
    }
    static int T21()
    {
        int r = 0;
        /*@a21*/for (byte i = 0; i < 2; i++)
        {
            r += K(i);
        }
        return r;
    }
    static int T22()
    {
        int r = 0;
        /*@a22*/for (var i = 0; i < 2; i++)
        {
            L: r += i;
            if (r == 0) goto L2;
        }
        L2: return r;
    }
    static int T23()
    {
        int r = 0;
        /*@a23*/foreach (var c in "ab")
        {
            r += c;
        }
        return r;
    }
    static int T24()
    {
        int r = 0;
        /*@a24*/foreach (var (a, b) in new[] { (1, 2), (3, 4) })
        {
            r += a * b;
        }
        return r;
    }
    static int T25()
    {
        int r = 0;
        /*@a25*/foreach (ref var q in arr.AsSpan())
        {
            q++;
        }
        return arr[0];
    }
    static int T26()
    {
        int r = 0;
        /*@a26*/foreach (var i in new[] { 1, 2 })
        {
            r += i;
            arr[0] += r;
            if (arr[0] > 100) throw new Exception();
        }
        return r;
    }
    static int T27()
    {
        int r = 0;
        /*@a27*/for (int i = int.MaxValue - 1; i < int.MaxValue; i++)
        {
            r++;
        }
        return r;
    }
    static int T28()
    {
        int r = 0;
        checked
        {
            /*@a28*/for (int i = 0; i < 2; i++)
            {
                r += i;
            }
        }
        return r;
    }
    static async System.Threading.Tasks.Task<int> T29()
    {
        int r = 0;
        /*@a29*/foreach (var i in new[] { 1, 2 })
        {
            r += await System.Threading.Tasks.Task.FromResult(i);
        }
        return r;
    }
    static IEnumerable<int> T30()
    {
        int r = 0;
        /*@a30*/foreach (var i in new[] { 1, 2 })
        {
            yield return i;
        }
        yield return r;
    }
    static int T31()
    {
        int r = 0;
        /*@a31*/foreach (int? i in new int?[] { 1, null })
        {
            r += K(i);
        }
        return r;
    }
    static int T32()
    {
        int r = 0;
        /*@a32*/foreach (var i in new[] { 1.0, 2 })
        {
            r += K(i);
        }
        return r;
    }
    static int T33()
    {
        int r = 0;
        /*@a33*/foreach (var i in new[] { 'a', 'b' })
        {
            r += K(i);
        }
        return r;
    }
    static int T34()
    {
        int r = 0;
        /*@a34*/foreach (var i in new[] { E.A, E.B })
        {
            r += K(i);
        }
        return r;
    }
    static int T35()
    {
        int r = 0;
        /*@a35*/foreach (var i in new[] { null, "a" })
        {
            r += K(i);
        }
        return r;
    }
    static int T36()
    {
        int r = 0;
        /*@a36*/foreach (var i in new[] { 1, 2 })
        {
            int i2 = i;
            keep += () => r += i2;
        }
        keep();
        return r;
    }
    static int T37()
    {
        int r = 0;
        /*@a37*/foreach (var i in (int[])[1, 2])
        {
            r += i;
        }
        return r;
    }
    static int T38()
    {
        int r = 0;
        /*@a38*/foreach (uint i in new uint[] { 1, 2 })
        {
            r += K(i - 2);
        }
        return r;
    }
    static void Main()
    {
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("0 " + T0() + " " + sf); } catch (Exception e) { Console.WriteLine("0 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("1 " + T1() + " " + sf); } catch (Exception e) { Console.WriteLine("1 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("2 " + T2() + " " + sf); } catch (Exception e) { Console.WriteLine("2 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("3 " + T3() + " " + sf); } catch (Exception e) { Console.WriteLine("3 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("4 " + T4() + " " + sf); } catch (Exception e) { Console.WriteLine("4 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("5 " + T5() + " " + sf); } catch (Exception e) { Console.WriteLine("5 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("6 " + T6() + " " + sf); } catch (Exception e) { Console.WriteLine("6 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("7 " + T7() + " " + sf); } catch (Exception e) { Console.WriteLine("7 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("8 " + T8() + " " + sf); } catch (Exception e) { Console.WriteLine("8 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("9 " + T9() + " " + sf); } catch (Exception e) { Console.WriteLine("9 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("10 " + T10() + " " + sf); } catch (Exception e) { Console.WriteLine("10 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("11 " + T11() + " " + sf); } catch (Exception e) { Console.WriteLine("11 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("12 " + T12() + " " + sf); } catch (Exception e) { Console.WriteLine("12 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("13 " + T13() + " " + sf); } catch (Exception e) { Console.WriteLine("13 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("14 " + T14() + " " + sf); } catch (Exception e) { Console.WriteLine("14 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("15 " + T15() + " " + sf); } catch (Exception e) { Console.WriteLine("15 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("16 " + T16() + " " + sf); } catch (Exception e) { Console.WriteLine("16 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("17 " + T17() + " " + sf); } catch (Exception e) { Console.WriteLine("17 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("18 " + T18() + " " + sf); } catch (Exception e) { Console.WriteLine("18 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("19 " + T19() + " " + sf); } catch (Exception e) { Console.WriteLine("19 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("20 " + T20() + " " + sf); } catch (Exception e) { Console.WriteLine("20 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("21 " + T21() + " " + sf); } catch (Exception e) { Console.WriteLine("21 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("22 " + T22() + " " + sf); } catch (Exception e) { Console.WriteLine("22 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("23 " + T23() + " " + sf); } catch (Exception e) { Console.WriteLine("23 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("24 " + T24() + " " + sf); } catch (Exception e) { Console.WriteLine("24 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("25 " + T25() + " " + sf); } catch (Exception e) { Console.WriteLine("25 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("26 " + T26() + " " + sf); } catch (Exception e) { Console.WriteLine("26 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("27 " + T27() + " " + sf); } catch (Exception e) { Console.WriteLine("27 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("28 " + T28() + " " + sf); } catch (Exception e) { Console.WriteLine("28 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("29 " + T29().Result + " " + sf); } catch (Exception e) { Console.WriteLine("29 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("30 " + T30().Sum() + " " + sf); } catch (Exception e) { Console.WriteLine("30 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("31 " + T31() + " " + sf); } catch (Exception e) { Console.WriteLine("31 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("32 " + T32() + " " + sf); } catch (Exception e) { Console.WriteLine("32 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("33 " + T33() + " " + sf); } catch (Exception e) { Console.WriteLine("33 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("34 " + T34() + " " + sf); } catch (Exception e) { Console.WriteLine("34 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("35 " + T35() + " " + sf); } catch (Exception e) { Console.WriteLine("35 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("36 " + T36() + " " + sf); } catch (Exception e) { Console.WriteLine("36 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("37 " + T37() + " " + sf); } catch (Exception e) { Console.WriteLine("37 " + e.GetType().Name + sf); }
        sf = 1; arr = new[] { 9 }; keep = null; try { Console.WriteLine("38 " + T38() + " " + sf); } catch (Exception e) { Console.WriteLine("38 " + e.GetType().Name + sf); }
    }
}
