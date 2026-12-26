// ATTACK decon v --all --allow-fewer-evaluations
// ATTACK coalesce v --all --allow-fewer-evaluations
// ATTACK concat v --all --allow-fewer-evaluations
// ATTACK interp v --all --allow-fewer-evaluations
// ATTACK getter v --all --allow-fewer-evaluations
// ATTACK pattern v --all --allow-fewer-evaluations
// ATTACK staticinit v --all --allow-fewer-evaluations
// ATTACK evt v --all --allow-fewer-evaluations
// ATTACK implconv v --all --allow-fewer-evaluations
// ATTACK useroper v --all --allow-fewer-evaluations
// ATTACK indexer v --all --allow-fewer-evaluations
// ATTACK compound v --all --allow-fewer-evaluations
// ATTACK incr v --all --allow-fewer-evaluations
// ATTACK elem v --all --allow-fewer-evaluations
// ATTACK elemincr v --all --allow-fewer-evaluations
// ATTACK arrfield v --all --allow-fewer-evaluations
// ATTACK localonly v --all --allow-fewer-evaluations
// ATTACK foreacharr v --all --allow-fewer-evaluations
// ATTACK foreachlist v --all --allow-fewer-evaluations
// ATTACK lambda v --all --allow-fewer-evaluations
// ATTACK lambdarun v --all --allow-fewer-evaluations
// ATTACK newobj v --all --allow-fewer-evaluations
// ATTACK newarr v --all --allow-fewer-evaluations
// ATTACK throwcatch v --all --allow-fewer-evaluations
// ATTACK swexpr v --all --allow-fewer-evaluations
// ATTACK nullcond v --all --allow-fewer-evaluations
// ATTACK refarg v --all --allow-fewer-evaluations
// ATTACK reflocal v --all --allow-fewer-evaluations
// ATTACK span v --all --allow-fewer-evaluations
// ATTACK lockstmt v --all --allow-fewer-evaluations
// ATTACK usingstmt v --all --allow-fewer-evaluations
// ATTACK ret v --all --allow-fewer-evaluations
// ATTACK retloop v --all --allow-fewer-evaluations
// ATTACK brk v --all --allow-fewer-evaluations
// ATTACK tryret v --all --allow-fewer-evaluations
// ATTACK spinplain v --all --allow-fewer-evaluations
// ATTACK yieldmid v --all --allow-fewer-evaluations
// ATTACK awaitmid v --all --allow-fewer-evaluations
// ATTACK loopback v --all --allow-fewer-evaluations
// ATTACK looplater v --all --allow-fewer-evaluations
// ATTACK loopvar v --all --allow-fewer-evaluations
// ATTACK dowhile v --all --allow-fewer-evaluations
// ATTACK forheader v --all --allow-fewer-evaluations
// ATTACK gotoback v --all --allow-fewer-evaluations
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    class Box { public int Total = 1; public string? Name; public int[] Items = { 1, 2 }; public event Action? Changed; public int Next { get { Total++; return Total; } } public void Fire() => Changed?.Invoke(); public override string ToString() { Total += 100; return "box"; } public static implicit operator int(Box b) { b.Total += 7; return 1; } public static Box operator +(Box b, int n) { b.Total += n; return b; } public int this[int i] { get { Total += i; return i; } } }
    class Flag { public volatile bool Stop; public bool Plain; }
    static Box? shared;
    static class Late { public static int Mark = Touch(); static int Touch() { shared!.Total += 1000; return 7; } }
    static void Reset() { }
    static void decon()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[decon*/box.Total * 2/*]decon*/;
        (alias.Total, _) = (50, 0);
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void coalesce()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[coalesce*/box.Name/*]coalesce*/;
        alias.Name ??= "set";
        var b = box.Name;
        L(a + " " + b);
    }
    static void concat()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[concat*/box.Total * 2/*]concat*/;
        var s = "x" + alias;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void interp()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[interp*/box.Total * 2/*]interp*/;
        var s = $"x{alias}";
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void getter()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[getter*/box.Total * 2/*]getter*/;
        var n = alias.Next;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void pattern()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[pattern*/box.Total * 2/*]pattern*/;
        var ok = alias is { Next: > 0 };
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void staticinit()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[staticinit*/box.Total * 2/*]staticinit*/;
        var m = Late.Mark;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void evt()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[evt*/box.Total * 2/*]evt*/;
        alias.Changed += () => { };
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void implconv()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[implconv*/box.Total * 2/*]implconv*/;
        int n = alias;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void useroper()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[useroper*/box.Total * 2/*]useroper*/;
        var n = alias + 5;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void indexer()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[indexer*/box.Total * 2/*]indexer*/;
        var n = alias[3];
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void compound()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[compound*/box.Total * 2/*]compound*/;
        alias.Total += 5;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void incr()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[incr*/box.Total * 2/*]incr*/;
        alias.Total++;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void elem()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[elem*/box.Items[0] * 2/*]elem*/;
        alias.Items[0] = 9;
        var b = box.Items[0] * 2;
        L(a + " " + b);
    }
    static void elemincr()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[elemincr*/box.Items[0] * 2/*]elemincr*/;
        alias.Items[0]++;
        var b = box.Items[0] * 2;
        L(a + " " + b);
    }
    static void arrfield()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[arrfield*/box.Items.Length/*]arrfield*/;
        alias.Items = new[] { 5 };
        var b = box.Items.Length;
        L(a + " " + b);
    }
    static void localonly()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[localonly*/box.Total * 2/*]localonly*/;
        var n = 0; for (var i = 0; i < 3; i++) n += i; if (n > 1) n--;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void foreacharr()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[foreacharr*/box.Total * 2/*]foreacharr*/;
        var n = 0; foreach (var i in alias.Items) n += i;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void foreachlist()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[foreachlist*/box.Total * 2/*]foreachlist*/;
        var n = 0; foreach (var i in new List<int> { 1 }) n += i;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void lambda()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[lambda*/box.Total * 2/*]lambda*/;
        Action act = () => alias.Total = 9;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void lambdarun()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[lambdarun*/box.Total * 2/*]lambdarun*/;
        Action act = () => alias.Total = 9; act();
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void newobj()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[newobj*/box.Total * 2/*]newobj*/;
        var other = new Box();
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void newarr()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[newarr*/box.Total * 2/*]newarr*/;
        var other = new int[3];
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void throwcatch()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[throwcatch*/box.Total * 2/*]throwcatch*/;
        try { if (alias.Total > 0) throw new Exception(); } catch { }
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void swexpr()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[swexpr*/box.Total * 2/*]swexpr*/;
        var n = alias.Total switch { 1 => 2, _ => 3 };
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void nullcond()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[nullcond*/box.Total * 2/*]nullcond*/;
        var n = alias?.Next;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void refarg()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[refarg*/box.Total * 2/*]refarg*/;
        Interlocked.Increment(ref alias.Total);
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void reflocal()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[reflocal*/box.Total * 2/*]reflocal*/;
        ref int r = ref alias.Total; r = 9;
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void span()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[span*/box.Items[0] * 2/*]span*/;
        Span<int> sp = alias.Items; sp[0] = 9;
        var b = box.Items[0] * 2;
        L(a + " " + b);
    }
    static void lockstmt()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[lockstmt*/box.Total * 2/*]lockstmt*/;
        lock (alias) { }
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void usingstmt()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[usingstmt*/box.Total * 2/*]usingstmt*/;
        using (new System.IO.MemoryStream()) { }
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void ret()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[ret*/box.Total * 2/*]ret*/;
        if (box.Total > 5) { alias.Total = 9; return; }
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void retloop()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[retloop*/box.Total * 2/*]retloop*/;
        for (var i = 0; i < 2; i++) { if (i == 5) { alias.Total = 9; return; } }
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void brk()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[brk*/box.Total * 2/*]brk*/;
        for (var i = 0; i < 2; i++) { if (i == 0) { alias.Total = 9; break; } }
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void tryret()
    {
        var box = new Box(); var alias = box; shared = box;
        var a = /*[tryret*/box.Total * 2/*]tryret*/;
        try { if (box.Total > 0) { alias.Total = 9; throw new Exception(); } } catch { }
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void spin()
    {
        var flag = new Flag();
        var t = new Thread(() => { Thread.Sleep(50); flag.Stop = true; });
        t.Start();
        var n = 0L;
        var first = /*[spin*/flag.Stop/*]spin*/;
        while (!flag.Stop) { n++; if (n > 3_000_000_000L) break; }
        t.Join();
        L(first + " " + (n > 3_000_000_000L));
    }
    static void spinplain()
    {
        var flag = new Flag();
        var t = new Thread(() => { Thread.Sleep(50); Volatile.Write(ref flag.Plain, true); });
        t.Start();
        var n = 0L;
        var first = /*[spinplain*/flag.Plain/*]spinplain*/;
        while (!flag.Plain) { n++; if (n > 3_000_000_000L) break; }
        t.Join();
        L(first + " " + (n > 3_000_000_000L));
    }
    static IEnumerable<int> yieldmid()
    {
        var box = new Box();
        var a = /*[yieldmid*/box.Total * 2/*]yieldmid*/;
        yield return a;
        var b = box.Total * 2;
        yield return b;
    }
    static async Task awaitmid()
    {
        var box = new Box();
        var a = /*[awaitmid*/box.Total * 2/*]awaitmid*/;
        await Task.Yield();
        var b = box.Total * 2;
        L(a + " " + b);
    }
    static void loopback()
    {
        var box = new Box(); var alias = box;
        var sum = 0;
        for (var i = 0; i < 3; i++)
        {
            sum += /*[loopback*/box.Total * 2/*]loopback*/;
            var n = i;
            alias.Total += n;
        }
        L(sum);
    }
    static void looplater()
    {
        var box = new Box(); var alias = box;
        var a = /*[looplater*/box.Total * 2/*]looplater*/;
        var sum = 0;
        for (var i = 0; i < 3; i++)
        {
            sum += box.Total * 2;
            if (i == 1) alias.Total = 9;
        }
        L(a + " " + sum);
    }
    static void loopvar()
    {
        var k = 1;
        var a = /*[loopvar*/k * 2/*]loopvar*/;
        var sum = 0;
        for (var i = 0; i < 3; i++)
        {
            sum += k * 2;
            k++;
        }
        L(a + " " + sum);
    }
    static void dowhile()
    {
        var k = 5;
        var n = 0;
        do { k--; n++; } while (/*[dowhile*/k * 2/*]dowhile*/ > 0 && k * 2 < 100);
        L(n);
    }
    static void forheader()
    {
        var k = 3;
        var n = 0;
        for (var i = 0; i < /*[forheader*/k * 2/*]forheader*/; i++) { n++; if (i == 0) k = 1; }
        L(n + " " + k * 2);
    }
    static void gotoback()
    {
        var k = 1;
        var n = 0;
        again:
        var a = /*[gotoback*/k * 2/*]gotoback*/;
        n += a;
        var b = k * 2;
        k++;
        if (k < 4) goto again;
        L(n + " " + b);
    }
    static void Main()
    {
        Reset(); L("== decon"); try { decon(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== coalesce"); try { coalesce(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== concat"); try { concat(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== interp"); try { interp(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== getter"); try { getter(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== pattern"); try { pattern(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== staticinit"); try { staticinit(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== evt"); try { evt(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== implconv"); try { implconv(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== useroper"); try { useroper(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== indexer"); try { indexer(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== compound"); try { compound(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== incr"); try { incr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== elem"); try { elem(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== elemincr"); try { elemincr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== arrfield"); try { arrfield(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== localonly"); try { localonly(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== foreacharr"); try { foreacharr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== foreachlist"); try { foreachlist(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== lambda"); try { lambda(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== lambdarun"); try { lambdarun(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== newobj"); try { newobj(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== newarr"); try { newarr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== throwcatch"); try { throwcatch(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== swexpr"); try { swexpr(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== nullcond"); try { nullcond(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== refarg"); try { refarg(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== reflocal"); try { reflocal(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== span"); try { span(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== lockstmt"); try { lockstmt(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== usingstmt"); try { usingstmt(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== ret"); try { ret(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== retloop"); try { retloop(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== brk"); try { brk(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== tryret"); try { tryret(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== spin"); try { spin(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== spinplain"); try { spinplain(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== yieldmid"); try { L(string.Join(",", yieldmid())); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== awaitmid"); try { awaitmid().GetAwaiter().GetResult(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== loopback"); try { loopback(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== looplater"); try { looplater(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== loopvar"); try { loopvar(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== dowhile"); try { dowhile(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== forheader"); try { forheader(); } catch (Exception e) { L("threw " + e.GetType().Name); }
        Reset(); L("== gotoback"); try { gotoback(); } catch (Exception e) { L("threw " + e.GetType().Name); }
    }
}
