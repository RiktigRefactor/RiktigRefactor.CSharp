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
// ATTACK a39 -
// ATTACK a40 -
// ATTACK a41 -
// ATTACK a42 -
// ATTACK a43 -
// ATTACK a44 -
// ATTACK a45 -
// ATTACK a46 -
// ATTACK a47 -
// ATTACK a48 -
// ATTACK a49 -
// ATTACK a50 -
// ATTACK a51 -
// ATTACK a52 -
// ATTACK a53 -
// ATTACK a54 -
// ATTACK a55 -
// ATTACK a56 -
// ATTACK a57 -
// ATTACK a58 -
// ATTACK a59 -
// ATTACK a60 -
// ATTACK a61 -
// ATTACK a62 -
// ATTACK a63 -
// ATTACK a64 -
// ATTACK a65 -
// ATTACK a66 -
// ATTACK a67 -
// ATTACK a68 -
// ATTACK a69 -
// ATTACK a70 -
// ATTACK a71 -
// ATTACK a72 -
// ATTACK a73 -
// ATTACK a74 -
// ATTACK a75 -
// ATTACK a76 -
// ATTACK a77 -
// ATTACK a78 -
// ATTACK a79 -
// ATTACK a80 -
// ATTACK a81 -
// ATTACK a82 -
// ATTACK a83 -
// ATTACK a84 -
// ATTACK a85 -
// ATTACK a86 -
// ATTACK a87 -
// ATTACK a88 -
// ATTACK a89 -
// ATTACK a90 -
// ATTACK a91 -
// ATTACK a92 -
// ATTACK a93 -
// ATTACK a94 -
// ATTACK a95 -
// ATTACK a96 -
// ATTACK a97 -
// ATTACK a98 -
// ATTACK a99 -
// ATTACK a100 -
// ATTACK a101 -
// ATTACK a102 -
// ATTACK a103 -
// ATTACK a104 -
// ATTACK a105 -
// ATTACK a106 -
// ATTACK a107 -
// ATTACK a108 -
// ATTACK a109 -
// ATTACK a110 -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
struct S { public int F; public int Bump() => ++F; }
class C { public int P, Q; public int Add(int a) => a + 1; public int Sum() => P * 100 + Q; public static C Of(int i) { Console.WriteLine("of" + i); return new C(); } }
class D : IDisposable { public D() { P.sf += 10; } public void Dispose() { P.sf += 100; } }
class Imp { public static int Count; public static implicit operator long(Imp i) => ++Count; }
class P
{
    public static int sf = 1;
    static int[] arr = { 1 };
    static S st;
    static readonly S ro;
    static object obj = new object();
    static C nul = null;
    int inst = 2;
    static int _prop;
    static int Prop { get { Console.WriteLine("get" + sf); return _prop; } set { Console.WriteLine("set" + sf); _prop = value; } }
    static int Bump() => ++sf;
    int BumpInst() => ++inst;
    static int M2(int a, int b) => a * 100 + b;
    static int Throw() => throw new Exception();
    static int Log(string s) { Console.WriteLine(s + sf); return 0; }
    static int Out(out int o) { o = 33; return 0; }
    static int Call(Func<int> f) => f() * 0;
    static int K(int x) => 1; static int K(long x) => 2; static int K(object x) => 3; static int K(string x) => 4; static int K(int? x) => 5; static int K(byte x) => 6; static int K(char x) => 7;
    static IEnumerable<int> Gen() { yield return sf; sf += 5; yield return sf; }
    int T0(int p)
    {
        var /*@a0*/v = sf;
        Bump();
        return v;
    }
    int T1(int p)
    {
        var /*@a1*/v = sf;
        return Bump() + v;
    }
    int T2(int p)
    {
        var /*@a2*/v = sf;
        return v + Bump();
    }
    int T3(int p)
    {
        var /*@a3*/v = sf;
        return M2(Bump(), v);
    }
    int T4(int p)
    {
        var /*@a4*/v = sf;
        return M2(v, Bump());
    }
    int T5(int p)
    {
        var /*@a5*/v = arr[0];
        arr[0]++;
        return v;
    }
    int T6(int p)
    {
        var /*@a6*/v = arr[0];
        return arr[0]++ + v;
    }
    int T7(int p)
    {
        var /*@a7*/v = st;
        st.F++;
        return v.F;
    }
    int T8(int p)
    {
        var /*@a8*/v = st;
        return v.Bump() + st.F;
    }
    int T9(int p)
    {
        var /*@a9*/v = st;
        v.F = 5;
        return st.F;
    }
    int T10(int p)
    {
        var /*@a10*/v = st.F;
        return st.Bump() * 10 + v;
    }
    int T11(int p)
    {
        var /*@a11*/v = ro;
        return v.Bump() + ro.F;
    }
    int T12(int p)
    {
        var /*@a12*/v = ro.Bump();
        return v + ro.F;
    }
    int T13(int p)
    {
        var /*@a13*/v = new S();
        return v.Bump();
    }
    int T14(int p)
    {
        var /*@a14*/v = new S();
        v.F = 3;
        return v.F;
    }
    int T15(int p)
    {
        var /*@a15*/v = Bump();
        return v + v;
    }
    int T16(int p)
    {
        var /*@a16*/v = Bump();
        return v;
    }
    int T17(int p)
    {
        var /*@a17*/v = Bump();
        return sf + v;
    }
    int T18(int p)
    {
        var /*@a18*/v = Bump();
        return sf * 0 + v;
    }
    int T19(int p)
    {
        var /*@a19*/v = Bump();
        return true ? v : 0;
    }
    int T20(int p)
    {
        var /*@a20*/v = Bump();
        return sf > 100 ? v : 0;
    }
    int T21(int p)
    {
        var /*@a21*/v = Bump();
        return sf > 100 && v > 0 ? 1 : 0;
    }
    int T22(int p)
    {
        var /*@a22*/v = Bump();
        Func<int> f = () => v;
        return f() + sf;
    }
    int T23(int p)
    {
        var /*@a23*/v = Bump();
        int r = 0; for (int i = 0; i < 2; i++) r += v; return r;
    }
    int T24(int p)
    {
        var /*@a24*/v = Bump();
        return obj?.GetHashCode() * 0 + v ?? -1;
    }
    int T25(int p)
    {
        var /*@a25*/v = Bump();
        return nul?.Add(v) ?? -1;
    }
    int T26(int p)
    {
        var /*@a26*/v = Bump();
        return (nul ?? new C()).Add(v);
    }
    int T27(int p)
    {
        var /*@a27*/v = Bump();
        return M2(sf, v);
    }
    int T28(int p)
    {
        var /*@a28*/v = Bump();
        return M2(Bump(), v);
    }
    int T29(int p)
    {
        var /*@a29*/v = Bump();
        return arr[Bump() * 0] + v;
    }
    int T30(int p)
    {
        var /*@a30*/v = Bump();
        return new C { P = sf, Q = v }.Sum();
    }
    int T31(int p)
    {
        var /*@a31*/v = Bump();
        return new[] { sf, v }[1] * 100 + new[] { sf, v }[0];
    }
    int T32(int p)
    {
        var /*@a32*/v = Bump();
        return (sf, v).Item1 * 100 + v;
    }
    int T33(int p)
    {
        var /*@a33*/v = Bump();
        return $"{sf}{v}".Length * 0 + int.Parse($"{sf}{v}");
    }
    int T34(int p)
    {
        var /*@a34*/v = Bump();
        try { return Throw() + v; } catch { return sf; }
    }
    int T35(int p)
    {
        var /*@a35*/v = Bump();
        return checked(v + sf);
    }
    int T36(int p)
    {
        var /*@a36*/v = Bump();
        return sf switch { > 100 => 0, _ => v };
    }
    int T37(int p)
    {
        var /*@a37*/v = Bump();
        lock (obj) { return v + sf; }
    }
    int T38(int p)
    {
        var /*@a38*/v = Bump();
        using (new D()) { return v + sf; }
    }
    int T39(int p)
    {
        var /*@a39*/v = Bump();
        return nameof(v).Length + sf;
    }
    int T40(int p)
    {
        var /*@a40*/v = Bump();
        ref int r = ref arr[0];
        r += v;
        return arr[0] + sf;
    }
    int T41(int p)
    {
        var /*@a41*/v = Bump();
        arr[0] += v;
        return arr[0] + sf;
    }
    int T42(int p)
    {
        var /*@a42*/v = Bump();
        sf += v;
        return sf;
    }
    int T43(int p)
    {
        var /*@a43*/v = Bump();
        sf = sf + v;
        return sf;
    }
    int T44(int p)
    {
        var /*@a44*/v = Bump();
        arr[sf % 1] = v;
        return arr[0] * 100 + sf;
    }
    int T45(int p)
    {
        var /*@a45*/v = Bump();
        C.Of(sf).P = v;
        return 0;
    }
    int T46(int p)
    {
        var /*@a46*/v = Bump();
        Prop = v;
        return sf;
    }
    int T47(int p)
    {
        var /*@a47*/v = Bump();
        Prop += v;
        return sf;
    }
    int T48(int p)
    {
        var /*@a48*/v = Bump();
        return Log("a") + v;
    }
    int T49(int p)
    {
        var /*@a49*/v = Bump();
        return (int)(object)v;
    }
    int T50(int p)
    {
        var /*@a50*/v = 1;
        return K(v);
    }
    int T51(int p)
    {
        var /*@a51*/v = 1;
        long l = v;
        return K(l) + K(v + 1L);
    }
    int T52(int p)
    {
        long /*@a52*/v = 1;
        return K(v);
    }
    int T53(int p)
    {
        object /*@a53*/v = 1;
        return K(v);
    }
    int T54(int p)
    {
        int? /*@a54*/v = 1;
        return K(v);
    }
    int T55(int p)
    {
        var /*@a55*/v = 'a';
        return K(v) + K(v + 1);
    }
    int T56(int p)
    {
        double /*@a56*/v = 1 / 2;
        return (int)(v * 10);
    }
    int T57(int p)
    {
        var /*@a57*/v = 1 / 2.0;
        return (int)(v * 10);
    }
    int T58(int p)
    {
        float /*@a58*/v = 0.1f + 0.2f;
        return v == 0.1f + 0.2f ? 1 : 0;
    }
    int T59(int p)
    {
        double /*@a59*/v = 0.1f;
        return v == 0.1 ? 1 : 0;
    }
    int T60(int p)
    {
        byte /*@a60*/v = 200;
        return K(v + v);
    }
    int T61(int p)
    {
        var /*@a61*/v = (byte)200;
        return unchecked((byte)(v + v));
    }
    int T62(int p)
    {
        int /*@a62*/v = int.MaxValue;
        return unchecked(v + 1) < 0 ? 1 : 0;
    }
    int T63(int p)
    {
        const int /*@a63*/v = int.MaxValue;
        return unchecked(v + 1) < 0 ? 1 : 0;
    }
    int T64(int p)
    {
        string /*@a64*/v = null;
        return K(v);
    }
    int T65(int p)
    {
        var /*@a65*/v = (string)null;
        return K(v);
    }
    int T66(int p)
    {
        var /*@a66*/v = default(int?);
        return K(v);
    }
    int T67(int p)
    {
        IEnumerable<int> /*@a67*/v = new[] { Bump() };
        int r = 0; foreach (var q in v) r += q; foreach (var q in v) r += q; return r;
    }
    int T68(int p)
    {
        var /*@a68*/v = Gen();
        int r = 0; foreach (var q in v) r += q; return r + sf;
    }
    int T69(int p)
    {
        var /*@a69*/v = Gen().GetEnumerator();
        v.MoveNext();
        return v.Current + sf;
    }
    int T70(int p)
    {
        var /*@a70*/v = new List<int> { 1, 2 }.GetEnumerator();
        v.MoveNext();
        return v.Current;
    }
    int T71(int p)
    {
        var /*@a71*/v = new C();
        v.P = 5;
        return v.P;
    }
    int T72(int p)
    {
        var /*@a72*/v = new C();
        return v.Add(1);
    }
    int T73(int p)
    {
        var /*@a73*/v = new C();
        return ReferenceEquals(v, v) ? 1 : 0;
    }
    int T74(int p)
    {
        var /*@a74*/v = new { A = Bump() };
        return v.A;
    }
    int T75(int p)
    {
        var /*@a75*/v = (Bump(), 2);
        return v.Item1;
    }
    int T76(int p)
    {
        var /*@a76*/v = (a: Bump(), b: 2);
        return v.a + v.b;
    }
    int T77(int p)
    {
        Func<int> /*@a77*/v = Bump;
        return sf * 100 + v();
    }
    int T78(int p)
    {
        Func<int> /*@a78*/v = () => sf;
        sf = 50;
        return v();
    }
    int T79(int p)
    {
        var /*@a79*/v = () => sf;
        sf = 50;
        return v();
    }
    int T80(int p)
    {
        Action /*@a80*/v = () => sf++;
        v();
        return sf;
    }
    int T81(int p)
    {
        var /*@a81*/v = sf++;
        return v;
    }
    int T82(int p)
    {
        var /*@a82*/v = sf = 9;
        return v + sf;
    }
    int T83(int p)
    {
        var /*@a83*/v = arr;
        arr = new int[] { 7 };
        return v[0];
    }
    int T84(int p)
    {
        var /*@a84*/v = obj;
        obj = new object();
        return ReferenceEquals(v, obj) ? 1 : 0;
    }
    int T85(int p)
    {
        var /*@a85*/v = this;
        return v.inst;
    }
    int T86(int p)
    {
        var /*@a86*/v = inst;
        inst++;
        return v;
    }
    int T87(int p)
    {
        var /*@a87*/v = inst;
        return BumpInst() * 10 + v;
    }
    int T88(int p)
    {
        var /*@a88*/v = p;
        p++;
        return v;
    }
    int T89(int p)
    {
        var /*@a89*/v = p;
        return Out(out p) + v;
    }
    int T90(int p)
    {
        var /*@a90*/v = p;
        return Call(() => p = 44) + v;
    }
    int T91(int p)
    {
        var /*@a91*/v = p + 1;
        p = 10;
        return v;
    }
    int T92(int p)
    {
        var /*@a92*/v = arr.Length;
        arr = new int[5];
        return v;
    }
    int T93(int p)
    {
        var /*@a93*/v = DateTime.MinValue.Year;
        return v;
    }
    int T94(int p)
    {
        var /*@a94*/v = typeof(int);
        return v.Name.Length;
    }
    int T95(int p)
    {
        Span<int> /*@a95*/v = stackalloc int[2];
        v[0] = 3;
        return v[0];
    }
    int T96(int p)
    {
        Span<int> /*@a96*/v = arr;
        v[0] = 3;
        return arr[0];
    }
    int T97(int p)
    {
        ReadOnlySpan<char> /*@a97*/v = "abc";
        return v.Length;
    }
    int T98(int p)
    {
        ref var /*@a98*/v = ref arr[0];
        v = 5;
        return arr[0];
    }
    int T99(int p)
    {
        ref var /*@a99*/v = ref arr[sf % 1];
        sf = 0;
        v = 5;
        return arr[0];
    }
    int T100(int p)
    {
        var /*@a100*/v = Throw();
        return 1;
    }
    int T101(int p)
    {
        var /*@a101*/v = Bump();
        return 1;
    }
    int T102(int p)
    {
        var /*@a102*/v = Bump();
        { } return sf;
    }
    int T103(int p)
    {
        int /*@a103*/v = Bump();
        goto L;
        L: return v + sf;
    }
    async Task<int> T104(int p)
    {
        var /*@a104*/v = await Task.FromResult(Bump());
        return v + sf;
    }
    async Task<int> T105(int p)
    {
        var /*@a105*/v = Bump();
        return await Task.FromResult(sf) + v;
    }
    async Task<int> T106(int p)
    {
        var /*@a106*/v = Bump();
        await Task.Yield();
        return v;
    }
    int T107(int p)
    {
        dynamic /*@a107*/v = 1;
        return K(v);
    }
    int T108(int p)
    {
        var /*@a108*/v = (dynamic)1;
        return K(v);
    }
    int T109(int p)
    {
        var /*@a109*/v = new Imp();
        long l = v;
        return (int)l + Imp.Count;
    }
    int T110(int p)
    {
        long /*@a110*/v = new Imp();
        return (int)v + (int)v + Imp.Count;
    }
    static void Reset() { sf = 1; arr = new[] { 1 }; st = default; _prop = 0; Imp.Count = 0; }
    static void Main()
    {
        Reset(); try { Console.WriteLine("0 " + new P().T0(1) + " " + sf); } catch (Exception e) { Console.WriteLine("0 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("1 " + new P().T1(1) + " " + sf); } catch (Exception e) { Console.WriteLine("1 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("2 " + new P().T2(1) + " " + sf); } catch (Exception e) { Console.WriteLine("2 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("3 " + new P().T3(1) + " " + sf); } catch (Exception e) { Console.WriteLine("3 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("4 " + new P().T4(1) + " " + sf); } catch (Exception e) { Console.WriteLine("4 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("5 " + new P().T5(1) + " " + sf); } catch (Exception e) { Console.WriteLine("5 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("6 " + new P().T6(1) + " " + sf); } catch (Exception e) { Console.WriteLine("6 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("7 " + new P().T7(1) + " " + sf); } catch (Exception e) { Console.WriteLine("7 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("8 " + new P().T8(1) + " " + sf); } catch (Exception e) { Console.WriteLine("8 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("9 " + new P().T9(1) + " " + sf); } catch (Exception e) { Console.WriteLine("9 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("10 " + new P().T10(1) + " " + sf); } catch (Exception e) { Console.WriteLine("10 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("11 " + new P().T11(1) + " " + sf); } catch (Exception e) { Console.WriteLine("11 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("12 " + new P().T12(1) + " " + sf); } catch (Exception e) { Console.WriteLine("12 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("13 " + new P().T13(1) + " " + sf); } catch (Exception e) { Console.WriteLine("13 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("14 " + new P().T14(1) + " " + sf); } catch (Exception e) { Console.WriteLine("14 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("15 " + new P().T15(1) + " " + sf); } catch (Exception e) { Console.WriteLine("15 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("16 " + new P().T16(1) + " " + sf); } catch (Exception e) { Console.WriteLine("16 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("17 " + new P().T17(1) + " " + sf); } catch (Exception e) { Console.WriteLine("17 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("18 " + new P().T18(1) + " " + sf); } catch (Exception e) { Console.WriteLine("18 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("19 " + new P().T19(1) + " " + sf); } catch (Exception e) { Console.WriteLine("19 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("20 " + new P().T20(1) + " " + sf); } catch (Exception e) { Console.WriteLine("20 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("21 " + new P().T21(1) + " " + sf); } catch (Exception e) { Console.WriteLine("21 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("22 " + new P().T22(1) + " " + sf); } catch (Exception e) { Console.WriteLine("22 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("23 " + new P().T23(1) + " " + sf); } catch (Exception e) { Console.WriteLine("23 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("24 " + new P().T24(1) + " " + sf); } catch (Exception e) { Console.WriteLine("24 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("25 " + new P().T25(1) + " " + sf); } catch (Exception e) { Console.WriteLine("25 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("26 " + new P().T26(1) + " " + sf); } catch (Exception e) { Console.WriteLine("26 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("27 " + new P().T27(1) + " " + sf); } catch (Exception e) { Console.WriteLine("27 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("28 " + new P().T28(1) + " " + sf); } catch (Exception e) { Console.WriteLine("28 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("29 " + new P().T29(1) + " " + sf); } catch (Exception e) { Console.WriteLine("29 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("30 " + new P().T30(1) + " " + sf); } catch (Exception e) { Console.WriteLine("30 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("31 " + new P().T31(1) + " " + sf); } catch (Exception e) { Console.WriteLine("31 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("32 " + new P().T32(1) + " " + sf); } catch (Exception e) { Console.WriteLine("32 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("33 " + new P().T33(1) + " " + sf); } catch (Exception e) { Console.WriteLine("33 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("34 " + new P().T34(1) + " " + sf); } catch (Exception e) { Console.WriteLine("34 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("35 " + new P().T35(1) + " " + sf); } catch (Exception e) { Console.WriteLine("35 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("36 " + new P().T36(1) + " " + sf); } catch (Exception e) { Console.WriteLine("36 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("37 " + new P().T37(1) + " " + sf); } catch (Exception e) { Console.WriteLine("37 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("38 " + new P().T38(1) + " " + sf); } catch (Exception e) { Console.WriteLine("38 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("39 " + new P().T39(1) + " " + sf); } catch (Exception e) { Console.WriteLine("39 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("40 " + new P().T40(1) + " " + sf); } catch (Exception e) { Console.WriteLine("40 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("41 " + new P().T41(1) + " " + sf); } catch (Exception e) { Console.WriteLine("41 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("42 " + new P().T42(1) + " " + sf); } catch (Exception e) { Console.WriteLine("42 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("43 " + new P().T43(1) + " " + sf); } catch (Exception e) { Console.WriteLine("43 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("44 " + new P().T44(1) + " " + sf); } catch (Exception e) { Console.WriteLine("44 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("45 " + new P().T45(1) + " " + sf); } catch (Exception e) { Console.WriteLine("45 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("46 " + new P().T46(1) + " " + sf); } catch (Exception e) { Console.WriteLine("46 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("47 " + new P().T47(1) + " " + sf); } catch (Exception e) { Console.WriteLine("47 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("48 " + new P().T48(1) + " " + sf); } catch (Exception e) { Console.WriteLine("48 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("49 " + new P().T49(1) + " " + sf); } catch (Exception e) { Console.WriteLine("49 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("50 " + new P().T50(1) + " " + sf); } catch (Exception e) { Console.WriteLine("50 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("51 " + new P().T51(1) + " " + sf); } catch (Exception e) { Console.WriteLine("51 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("52 " + new P().T52(1) + " " + sf); } catch (Exception e) { Console.WriteLine("52 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("53 " + new P().T53(1) + " " + sf); } catch (Exception e) { Console.WriteLine("53 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("54 " + new P().T54(1) + " " + sf); } catch (Exception e) { Console.WriteLine("54 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("55 " + new P().T55(1) + " " + sf); } catch (Exception e) { Console.WriteLine("55 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("56 " + new P().T56(1) + " " + sf); } catch (Exception e) { Console.WriteLine("56 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("57 " + new P().T57(1) + " " + sf); } catch (Exception e) { Console.WriteLine("57 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("58 " + new P().T58(1) + " " + sf); } catch (Exception e) { Console.WriteLine("58 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("59 " + new P().T59(1) + " " + sf); } catch (Exception e) { Console.WriteLine("59 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("60 " + new P().T60(1) + " " + sf); } catch (Exception e) { Console.WriteLine("60 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("61 " + new P().T61(1) + " " + sf); } catch (Exception e) { Console.WriteLine("61 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("62 " + new P().T62(1) + " " + sf); } catch (Exception e) { Console.WriteLine("62 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("63 " + new P().T63(1) + " " + sf); } catch (Exception e) { Console.WriteLine("63 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("64 " + new P().T64(1) + " " + sf); } catch (Exception e) { Console.WriteLine("64 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("65 " + new P().T65(1) + " " + sf); } catch (Exception e) { Console.WriteLine("65 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("66 " + new P().T66(1) + " " + sf); } catch (Exception e) { Console.WriteLine("66 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("67 " + new P().T67(1) + " " + sf); } catch (Exception e) { Console.WriteLine("67 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("68 " + new P().T68(1) + " " + sf); } catch (Exception e) { Console.WriteLine("68 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("69 " + new P().T69(1) + " " + sf); } catch (Exception e) { Console.WriteLine("69 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("70 " + new P().T70(1) + " " + sf); } catch (Exception e) { Console.WriteLine("70 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("71 " + new P().T71(1) + " " + sf); } catch (Exception e) { Console.WriteLine("71 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("72 " + new P().T72(1) + " " + sf); } catch (Exception e) { Console.WriteLine("72 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("73 " + new P().T73(1) + " " + sf); } catch (Exception e) { Console.WriteLine("73 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("74 " + new P().T74(1) + " " + sf); } catch (Exception e) { Console.WriteLine("74 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("75 " + new P().T75(1) + " " + sf); } catch (Exception e) { Console.WriteLine("75 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("76 " + new P().T76(1) + " " + sf); } catch (Exception e) { Console.WriteLine("76 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("77 " + new P().T77(1) + " " + sf); } catch (Exception e) { Console.WriteLine("77 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("78 " + new P().T78(1) + " " + sf); } catch (Exception e) { Console.WriteLine("78 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("79 " + new P().T79(1) + " " + sf); } catch (Exception e) { Console.WriteLine("79 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("80 " + new P().T80(1) + " " + sf); } catch (Exception e) { Console.WriteLine("80 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("81 " + new P().T81(1) + " " + sf); } catch (Exception e) { Console.WriteLine("81 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("82 " + new P().T82(1) + " " + sf); } catch (Exception e) { Console.WriteLine("82 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("83 " + new P().T83(1) + " " + sf); } catch (Exception e) { Console.WriteLine("83 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("84 " + new P().T84(1) + " " + sf); } catch (Exception e) { Console.WriteLine("84 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("85 " + new P().T85(1) + " " + sf); } catch (Exception e) { Console.WriteLine("85 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("86 " + new P().T86(1) + " " + sf); } catch (Exception e) { Console.WriteLine("86 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("87 " + new P().T87(1) + " " + sf); } catch (Exception e) { Console.WriteLine("87 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("88 " + new P().T88(1) + " " + sf); } catch (Exception e) { Console.WriteLine("88 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("89 " + new P().T89(1) + " " + sf); } catch (Exception e) { Console.WriteLine("89 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("90 " + new P().T90(1) + " " + sf); } catch (Exception e) { Console.WriteLine("90 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("91 " + new P().T91(1) + " " + sf); } catch (Exception e) { Console.WriteLine("91 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("92 " + new P().T92(1) + " " + sf); } catch (Exception e) { Console.WriteLine("92 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("93 " + new P().T93(1) + " " + sf); } catch (Exception e) { Console.WriteLine("93 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("94 " + new P().T94(1) + " " + sf); } catch (Exception e) { Console.WriteLine("94 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("95 " + new P().T95(1) + " " + sf); } catch (Exception e) { Console.WriteLine("95 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("96 " + new P().T96(1) + " " + sf); } catch (Exception e) { Console.WriteLine("96 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("97 " + new P().T97(1) + " " + sf); } catch (Exception e) { Console.WriteLine("97 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("98 " + new P().T98(1) + " " + sf); } catch (Exception e) { Console.WriteLine("98 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("99 " + new P().T99(1) + " " + sf); } catch (Exception e) { Console.WriteLine("99 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("100 " + new P().T100(1) + " " + sf); } catch (Exception e) { Console.WriteLine("100 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("101 " + new P().T101(1) + " " + sf); } catch (Exception e) { Console.WriteLine("101 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("102 " + new P().T102(1) + " " + sf); } catch (Exception e) { Console.WriteLine("102 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("103 " + new P().T103(1) + " " + sf); } catch (Exception e) { Console.WriteLine("103 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("104 " + new P().T104(1).Result + " " + sf); } catch (Exception e) { Console.WriteLine("104 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("105 " + new P().T105(1).Result + " " + sf); } catch (Exception e) { Console.WriteLine("105 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("106 " + new P().T106(1).Result + " " + sf); } catch (Exception e) { Console.WriteLine("106 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("107 " + new P().T107(1) + " " + sf); } catch (Exception e) { Console.WriteLine("107 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("108 " + new P().T108(1) + " " + sf); } catch (Exception e) { Console.WriteLine("108 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("109 " + new P().T109(1) + " " + sf); } catch (Exception e) { Console.WriteLine("109 " + e.GetType().Name + sf); }
        Reset(); try { Console.WriteLine("110 " + new P().T110(1) + " " + sf); } catch (Exception e) { Console.WriteLine("110 " + e.GetType().Name + sf); }
    }
}
