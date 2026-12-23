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
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
// ATTACK q -
using System;
static class X
{
    public static int fld = 1;
    extension(ref int v)
    {
        public void E0()
        {
            /*@a*/if (v == 1) {
            Console.WriteLine("E0 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("E0 second");
        }
        }
    }
    extension(in int v)
    {
        public void E1()
        {
            /*@b*/if (v == 1) {
            Console.WriteLine("E1 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("E1 second");
        }
        }
    }
    extension(int v)
    {
        public void E2()
        {
            /*@c*/if (v == 1) {
            Console.WriteLine("E2 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("E2 second");
        }
        }
    }
    public static void E3(this ref int v)
    {
        /*@d*/if (v == 1) {
            Console.WriteLine("E3 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("E3 second");
        }
    }
    public static void E4(this in int v)
    {
        /*@e*/if (v == 1) {
            Console.WriteLine("E4 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("E4 second");
        }
    }
}
class C(int v)
{
    public void M0()
    {
        /*@f*/if (v == 1) {
            Console.WriteLine("C.M0 first");
            Chg();
        }
        if (v == 2)
        {
            Console.WriteLine("C.M0 second");
        }
    }
    void Chg() => v = 2;
}
class C2(int v)
{
    public int Other = F(() => { 
        /*@g*/if (v == 1) {
            Console.WriteLine("C2 first");
            G();
        }
        if (v == 2)
        {
            Console.WriteLine("C2 second");
        }
        return 0; });
    static int F(Func<int> f) => f();
    static void G() { }
}
struct S3(int v)
{
    public void M0()
    {
        /*@h*/if (v == 1) {
            Console.WriteLine("S3.M0 first");
            Chg();
        }
        if (v == 2)
        {
            Console.WriteLine("S3.M0 second");
        }
    }
    void Chg() => v = 2;
}
class Prop
{
    public int V { get; set { 
        field = value;
        /*@i*/if (field == 1)
        {
            Console.WriteLine("field first");
            Chg();
        }
        if (field == 2)
        {
            Console.WriteLine("field second");
        }
    } }
    void Chg() => V2 = 2;
    public int V2 { get => V; set => Raw(value); }
    void Raw(int x) { if (x == 2) { depth++; if (depth < 2) V = 2; depth--; } }
    int depth;
    public int W { get; set { 
        /*@j*/if (value == 1)
        {
            Console.WriteLine("value first");
            field = 2;
        }
        if (value == 2)
        {
            Console.WriteLine("value second");
        }
    } }
    int v = 1;
    static int sv = 1;
    public void F0()
    {
        v = 1;
        /*@k*/if (v == 1) {
            Console.WriteLine("F0 first");
            ChgF();
        }
        if (v == 2)
        {
            Console.WriteLine("F0 second");
        }
    }
    public void F1()
    {
        sv = 1;
        /*@l*/if (sv == 1)
        {
            Console.WriteLine("F1 first");
            sv = 2;
        }
        if (sv == 2)
        {
            Console.WriteLine("F1 second");
        }
    }
    public void F2()
    {
        v = 1;
        /*@m*/if (this.v == 1)
        {
            Console.WriteLine("F2 first");
            ChgF();
        }
        if (this.v == 2)
        {
            Console.WriteLine("F2 second");
        }
    }
    public void F3()
    {
        var t = (v: 1, w: 2);
        /*@n*/if (t.v == 1)
        {
            Console.WriteLine("F3 first");
            t = (2, 2);
        }
        if (t.v == 2)
        {
            Console.WriteLine("F3 second");
        }
    }
    int Pv { get { Console.WriteLine("get Pv"); return 1; } }
    public void F4()
    {
        /*@o*/if (Pv == 1)
        {
            Console.WriteLine("F4 first");
        }
        if (Pv == 2)
        {
            Console.WriteLine("F4 second");
        }
    }
    void ChgF() => v = 2;
    public event Action Ev { add { } remove { } }
    public int this[int v]
    {
        get
        {
            /*@p*/if (v == 1) {
            Console.WriteLine("idx first");
            ChgF();
        }
        if (v == 2)
        {
            Console.WriteLine("idx second");
        }
            return 0;
        }
    }
    public static int operator +(Prop p, int v)
    {
        /*@q*/if (v == 1) {
            Console.WriteLine("op first");
            p.ChgF();
        }
        if (v == 2)
        {
            Console.WriteLine("op second");
        }
        return 0;
    }
}
class P
{
    static void Main()
    {
        int a = 1; a.E0(); X.fld = 1; X.fld.E0(); X.fld = 1; X.fld.E1(); a.E2(); X.fld = 1; X.fld.E3(); X.fld = 1; X.fld.E4();
        new C(1).M0(); new C2(1); new S3(1).M0();
        var p = new Prop(); p.V = 1; p.W = 1; p.F0(); p.F1(); p.F2(); p.F3(); p.F4(); _ = p[1]; _ = p + 1;
    }
}
