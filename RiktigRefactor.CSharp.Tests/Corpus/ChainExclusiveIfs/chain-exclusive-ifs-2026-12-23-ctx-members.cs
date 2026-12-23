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
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
// ATTACK y -
using System;
using System.Collections.Generic;
class C
{
    static int sv = Init(1);
    int iv = Init(2);
    static int Init(int v)
    {
        /*@a*/if (v == 1)
        {
            Console.WriteLine("Init first");
        }
        if (v == 2)
        {
            Console.WriteLine("Init second");
        }
        return v;
    }
    static C()
    {
        var v = sv;
        /*@b*/if (v == 1)
        {
            Console.WriteLine("cctor first");
        }
        if (v == 2)
        {
            Console.WriteLine("cctor second");
        }
    }
    public C(int v)
    {
        /*@c*/if (v == 1)
        {
            Console.WriteLine("ctor first");
        }
        if (v == 2)
        {
            Console.WriteLine("ctor second");
        }
    }
    ~C() { }
    public int Prop
    {
        get
        {
            var v = iv;
            /*@d*/if (v == 1)
        {
            Console.WriteLine("get first");
        }
        if (v == 2)
        {
            Console.WriteLine("get second");
        }
            return v;
        }
        set
        {
            var v = value;
            /*@e*/if (v == 1)
        {
            Console.WriteLine("set first");
        }
        if (v == 2)
        {
            Console.WriteLine("set second");
        }
            /*@f*/if (value == 1)
            {
                Console.WriteLine("value first");
            }
            if (value == 2)
            {
                Console.WriteLine("value second");
            }
        }
    }
    public event Action Ev
    {
        add
        {
            var v = iv;
            /*@g*/if (v == 1)
        {
            Console.WriteLine("add first");
        }
        if (v == 2)
        {
            Console.WriteLine("add second");
        }
        }
        remove { }
    }
    public static explicit operator int(C c)
    {
        var v = c.iv;
        /*@h*/if (v == 1)
        {
            Console.WriteLine("conv first");
        }
        if (v == 2)
        {
            Console.WriteLine("conv second");
        }
        return v;
    }
    Func<int, int> f = v =>
    {
        /*@i*/if (v == 1)
        {
            Console.WriteLine("fieldlambda first");
        }
        if (v == 2)
        {
            Console.WriteLine("fieldlambda second");
        }
        return v;
    };
    public void Run()
    {
        f(1); f(2);
        Func<int, int> g = delegate (int v)
        {
            /*@j*/if (v == 1)
        {
            Console.WriteLine("anon first");
        }
        if (v == 2)
        {
            Console.WriteLine("anon second");
        }
            return v;
        };
        g(1); g(2);
        int L(int v)
        {
            /*@k*/if (v == 1)
        {
            Console.WriteLine("localfn first");
        }
        if (v == 2)
        {
            Console.WriteLine("localfn second");
        }
            return v;
        }
        L(1); L(2);
        static int SL(int v)
        {
            /*@l*/if (v == 1)
        {
            Console.WriteLine("staticlocal first");
        }
        if (v == 2)
        {
            Console.WriteLine("staticlocal second");
        }
            return v;
        }
        SL(1); SL(2);
        var h = static (int v) =>
        {
            /*@m*/if (v == 1)
        {
            Console.WriteLine("staticlambda first");
        }
        if (v == 2)
        {
            Console.WriteLine("staticlambda second");
        }
        };
        h(1); h(2);
        unsafe
        {
            checked
            {
                var v = iv;
                /*@n*/if (v == 1)
        {
            Console.WriteLine("unsafe-checked first");
        }
        if (v == 2)
        {
            Console.WriteLine("unsafe-checked second");
        }
            }
        }
        lock (this)
        {
            var v = iv;
            /*@o*/if (v == 1)
        {
            Console.WriteLine("lock first");
        }
        if (v == 2)
        {
            Console.WriteLine("lock second");
        }
        }
        try { var v = iv;
            /*@p*/if (v == 1)
        {
            Console.WriteLine("try first");
        }
        if (v == 2)
        {
            Console.WriteLine("try second");
        }
        }
        finally { var v = iv;
            /*@q*/if (v == 1)
        {
            Console.WriteLine("finally first");
        }
        if (v == 2)
        {
            Console.WriteLine("finally second");
        }
        }
        for (var v = 0; v < 3; v++)
        {
            /*@r*/if (v == 1)
        {
            Console.WriteLine("for first");
        }
        if (v == 2)
        {
            Console.WriteLine("for second");
        }
        }
        using (var d = new System.IO.MemoryStream())
        {
            var v = iv;
            /*@s*/if (v == 1)
        {
            Console.WriteLine("using first");
        }
        if (v == 2)
        {
            Console.WriteLine("using second");
        }
        }
        var v2 = iv;
        var r = v2 switch { _ => new Func<int, int>(v =>
        {
            /*@t*/if (v == 1)
        {
            Console.WriteLine("switchexpr first");
        }
        if (v == 2)
        {
            Console.WriteLine("switchexpr second");
        }
            return v;
        })(v2) };
    }
}
struct St
{
    public int F;
    public void M(int v)
    {
        /*@u*/if (v == 1)
        {
            Console.WriteLine("struct first");
        }
        if (v == 2)
        {
            Console.WriteLine("struct second");
        }
    }
}
record R(int X)
{
    public void M(int v)
    {
        /*@v*/if (v == 1)
        {
            Console.WriteLine("record first");
        }
        if (v == 2)
        {
            Console.WriteLine("record second");
        }
    }
}
interface I
{
    void M(int v)
    {
        /*@w*/if (v == 1)
        {
            Console.WriteLine("dim first");
        }
        if (v == 2)
        {
            Console.WriteLine("dim second");
        }
    }
    static void S(int v)
    {
        /*@x*/if (v == 1)
        {
            Console.WriteLine("static-iface first");
        }
        if (v == 2)
        {
            Console.WriteLine("static-iface second");
        }
    }
}
class Impl : I { }
class G<T>
{
    public static void M<U>(int v)
    {
        /*@y*/if (v == 1)
        {
            Console.WriteLine("generic first");
        }
        if (v == 2)
        {
            Console.WriteLine("generic second");
        }
    }
}
class P
{
    static void Main()
    {
        var c = new C(1); new C(2); _ = c.Prop; c.Prop = 1; c.Prop = 2; c.Ev += () => { }; _ = (int)c; c.Run();
        new St().M(1); new St().M(2); new R(1).M(1); new R(1).M(2); ((I)new Impl()).M(1); ((I)new Impl()).M(2); I.S(1); I.S(2); G<int>.M<string>(1); G<int>.M<string>(2);
    }
}
