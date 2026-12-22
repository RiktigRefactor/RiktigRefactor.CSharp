// ATTACK p2_e0 Extracted
// ATTACK p2_e1 Extracted
// ATTACK p2_e2 Extracted
// ATTACK p2_e3 Extracted
// ATTACK p2_e4 Extracted
// ATTACK p2_e5 Extracted
// ATTACK p2_sA_0_0 Extracted
// ATTACK p2_sA_0_1 Extracted
// ATTACK p2_sA_0_2 Extracted
// ATTACK p2_sA_0_3 Extracted
// ATTACK p2_sA_10_10 Extracted
// ATTACK p2_sA_10_11 Extracted
// ATTACK p2_sA_10_12 Extracted
// ATTACK p2_sA_10_13 Extracted
// ATTACK p2_sA_11_11 Extracted
// ATTACK p2_sA_11_12 Extracted
// ATTACK p2_sA_11_13 Extracted
// ATTACK p2_sA_12_12 Extracted
// ATTACK p2_sA_12_13 Extracted
// ATTACK p2_sA_13_13 Extracted
// ATTACK p2_sA_1_1 Extracted
// ATTACK p2_sA_1_2 Extracted
// ATTACK p2_sA_1_3 Extracted
// ATTACK p2_sA_1_4 Extracted
// ATTACK p2_sA_2_2 Extracted
// ATTACK p2_sA_2_3 Extracted
// ATTACK p2_sA_2_4 Extracted
// ATTACK p2_sA_2_5 Extracted
// ATTACK p2_sA_3_3 Extracted
// ATTACK p2_sA_3_4 Extracted
// ATTACK p2_sA_3_5 Extracted
// ATTACK p2_sA_3_6 Extracted
// ATTACK p2_sA_4_4 Extracted
// ATTACK p2_sA_4_5 Extracted
// ATTACK p2_sA_4_6 Extracted
// ATTACK p2_sA_4_7 Extracted
// ATTACK p2_sA_5_5 Extracted
// ATTACK p2_sA_5_6 Extracted
// ATTACK p2_sA_5_7 Extracted
// ATTACK p2_sA_5_8 Extracted
// ATTACK p2_sA_6_6 Extracted
// ATTACK p2_sA_6_7 Extracted
// ATTACK p2_sA_6_8 Extracted
// ATTACK p2_sA_6_9 Extracted
// ATTACK p2_sA_7_10 Extracted
// ATTACK p2_sA_7_7 Extracted
// ATTACK p2_sA_7_8 Extracted
// ATTACK p2_sA_7_9 Extracted
// ATTACK p2_sA_8_10 Extracted
// ATTACK p2_sA_8_11 Extracted
// ATTACK p2_sA_8_8 Extracted
// ATTACK p2_sA_8_9 Extracted
// ATTACK p2_sA_9_10 Extracted
// ATTACK p2_sA_9_11 Extracted
// ATTACK p2_sA_9_12 Extracted
// ATTACK p2_sA_9_9 Extracted
// ATTACK p2_sB_0_0 Extracted
// ATTACK p2_sB_0_1 Extracted
// ATTACK p2_sB_1_1 Extracted
// ATTACK p2_sC_0_0 Extracted
// ATTACK p2_sC_0_1 Extracted
// ATTACK p2_sC_0_2 Extracted
// ATTACK p2_sC_0_3 Extracted
// ATTACK p2_sC_1_1 Extracted
// ATTACK p2_sC_1_2 Extracted
// ATTACK p2_sC_1_3 Extracted
// ATTACK p2_sC_1_4 Extracted
// ATTACK p2_sC_2_2 Extracted
// ATTACK p2_sC_2_3 Extracted
// ATTACK p2_sC_2_4 Extracted
// ATTACK p2_sC_2_5 Extracted
// ATTACK p2_sC_3_3 Extracted
// ATTACK p2_sC_3_4 Extracted
// ATTACK p2_sC_3_5 Extracted
// ATTACK p2_sC_4_4 Extracted
// ATTACK p2_sC_4_5 Extracted
// ATTACK p2_sC_5_5 Extracted
// ATTACK p2_sD_0_0 Extracted
// ATTACK p2_sD_0_1 Extracted
// ATTACK p2_sD_0_2 Extracted
// ATTACK p2_sD_0_3 Extracted
// ATTACK p2_sD_1_1 Extracted
// ATTACK p2_sD_1_2 Extracted
// ATTACK p2_sD_1_3 Extracted
// ATTACK p2_sD_2_2 Extracted
// ATTACK p2_sD_2_3 Extracted
// ATTACK p2_sD_3_3 Extracted
// ATTACK p2_sE_0_0 Extracted
// ATTACK p2_sE_0_1 Extracted
// ATTACK p2_sE_0_2 Extracted
// ATTACK p2_sE_0_3 Extracted
// ATTACK p2_sE_1_1 Extracted
// ATTACK p2_sE_1_2 Extracted
// ATTACK p2_sE_1_3 Extracted
// ATTACK p2_sE_2_2 Extracted
// ATTACK p2_sE_2_3 Extracted
// ATTACK p2_sE_3_3 Extracted
// ATTACK p2_sF_0_0 Extracted
// ATTACK p2_sF_0_1 Extracted
// ATTACK p2_sF_0_2 Extracted
// ATTACK p2_sF_0_3 Extracted
// ATTACK p2_sF_1_1 Extracted
// ATTACK p2_sF_1_2 Extracted
// ATTACK p2_sF_1_3 Extracted
// ATTACK p2_sF_2_2 Extracted
// ATTACK p2_sF_2_3 Extracted
// ATTACK p2_sF_3_3 Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
struct Stat { public int N; public double Sum; public void Push(double d) { N++; Sum += d; } public readonly double Mean => N == 0 ? 0 : Sum / N; }
class Res : IDisposable { static int next; public readonly int Id = ++next; public List<string> Log; public Res(List<string> log) { Log = log; log.Add("open" + Id); } public void Dispose() { Log.Add("close" + Id); } }
class Cache<TKey, TVal> where TKey : notnull where TVal : struct, IComparable<TVal> {
    static readonly List<string> trace = new();
    static Cache() { trace.Add("cctor<" + typeof(TKey).Name + ">"); }
    readonly Dictionary<TKey, TVal> map = new();
    Stat stat;
    public event Action<TKey>? Evicted;
    int capacity = 2;
    public TVal? Best { get; private set; }
    public async Task<string> FillAsync(IEnumerable<(TKey k, TVal v)> items, Func<TVal, double> weigh) {
        /*[p2_sA_0_3*//*[p2_sA_0_2*//*[p2_sA_0_1*//*[p2_sA_0_0*/var log = new List<string>();/*]p2_sA_0_0*/
        /*[p2_sA_1_4*//*[p2_sA_1_3*//*[p2_sA_1_2*//*[p2_sA_1_1*/int added = 0;/*]p2_sA_1_1*//*]p2_sA_0_1*/
        /*[p2_sA_2_5*//*[p2_sA_2_4*//*[p2_sA_2_3*//*[p2_sA_2_2*/TVal? max = null;/*]p2_sA_2_2*//*]p2_sA_1_2*//*]p2_sA_0_2*/
        /*[p2_sA_3_6*//*[p2_sA_3_5*//*[p2_sA_3_4*//*[p2_sA_3_3*/await Task.Yield();/*]p2_sA_3_3*//*]p2_sA_2_3*//*]p2_sA_1_3*//*]p2_sA_0_3*/
        /*[p2_sA_4_7*//*[p2_sA_4_6*//*[p2_sA_4_5*//*[p2_sA_4_4*/using (var r = new Res(log)) {
            /*[p2_sB_0_1*//*[p2_sB_0_0*/foreach (var (k, v) in items) {
                /*[p2_sC_0_3*//*[p2_sC_0_2*//*[p2_sC_0_1*//*[p2_sC_0_0*/double w = /*[p2_e0*/weigh(v)/*]p2_e0*/;/*]p2_sC_0_0*/
                /*[p2_sC_1_4*//*[p2_sC_1_3*//*[p2_sC_1_2*//*[p2_sC_1_1*/stat.Push(w);/*]p2_sC_1_1*//*]p2_sC_0_1*/
                /*[p2_sC_2_5*//*[p2_sC_2_4*//*[p2_sC_2_3*//*[p2_sC_2_2*/if (map.Count >= capacity && !map.ContainsKey(k)) {
                    /*[p2_sD_0_3*//*[p2_sD_0_2*//*[p2_sD_0_1*//*[p2_sD_0_0*/var victim = map.Keys.First();/*]p2_sD_0_0*/
                    /*[p2_sD_1_3*//*[p2_sD_1_2*//*[p2_sD_1_1*/map.Remove(victim);/*]p2_sD_1_1*//*]p2_sD_0_1*/
                    /*[p2_sD_2_3*//*[p2_sD_2_2*/Evicted?.Invoke(victim);/*]p2_sD_2_2*//*]p2_sD_1_2*//*]p2_sD_0_2*/
                    /*[p2_sD_3_3*/log.Add("evict:" + victim);/*]p2_sD_3_3*//*]p2_sD_2_3*//*]p2_sD_1_3*//*]p2_sD_0_3*/
                }/*]p2_sC_2_2*//*]p2_sC_1_2*//*]p2_sC_0_2*/
                /*[p2_sC_3_5*//*[p2_sC_3_4*//*[p2_sC_3_3*/map[k] = v;/*]p2_sC_3_3*//*]p2_sC_2_3*//*]p2_sC_1_3*//*]p2_sC_0_3*/
                /*[p2_sC_4_5*//*[p2_sC_4_4*/added++;/*]p2_sC_4_4*//*]p2_sC_3_4*//*]p2_sC_2_4*//*]p2_sC_1_4*/
                /*[p2_sC_5_5*/if (max is null || /*[p2_e1*/v.CompareTo(max.Value) > 0/*]p2_e1*/) max = v;/*]p2_sC_5_5*//*]p2_sC_4_5*//*]p2_sC_3_5*//*]p2_sC_2_5*/
            }/*]p2_sB_0_0*/
            /*[p2_sB_1_1*/log.Add("r" + r.Id);/*]p2_sB_1_1*//*]p2_sB_0_1*/
        }/*]p2_sA_4_4*//*]p2_sA_3_4*//*]p2_sA_2_4*//*]p2_sA_1_4*/
        /*[p2_sA_5_8*//*[p2_sA_5_7*//*[p2_sA_5_6*//*[p2_sA_5_5*/await Task.Delay(1);/*]p2_sA_5_5*//*]p2_sA_4_5*//*]p2_sA_3_5*//*]p2_sA_2_5*/
        /*[p2_sA_6_9*//*[p2_sA_6_8*//*[p2_sA_6_7*//*[p2_sA_6_6*/Best = max;/*]p2_sA_6_6*//*]p2_sA_5_6*//*]p2_sA_4_6*//*]p2_sA_3_6*/
        /*[p2_sA_7_10*//*[p2_sA_7_9*//*[p2_sA_7_8*//*[p2_sA_7_7*/var keys = map.Keys.Select(k => k.ToString()).OrderBy(s => s).ToList();/*]p2_sA_7_7*//*]p2_sA_6_7*//*]p2_sA_5_7*//*]p2_sA_4_7*/
        /*[p2_sA_8_11*//*[p2_sA_8_10*//*[p2_sA_8_9*//*[p2_sA_8_8*/string s1 = /*[p2_e2*/string.Join(",", keys) + "/" + added/*]p2_e2*/;/*]p2_sA_8_8*//*]p2_sA_7_8*//*]p2_sA_6_8*//*]p2_sA_5_8*/
        /*[p2_sA_9_12*//*[p2_sA_9_11*//*[p2_sA_9_10*//*[p2_sA_9_9*/TVal dflt = default;/*]p2_sA_9_9*//*]p2_sA_8_9*//*]p2_sA_7_9*//*]p2_sA_6_9*/
        /*[p2_sA_10_13*//*[p2_sA_10_12*//*[p2_sA_10_11*//*[p2_sA_10_10*/bool same = /*[p2_e3*/EqualityComparer<TVal>.Default.Equals(dflt, max ?? dflt)/*]p2_e3*/;/*]p2_sA_10_10*//*]p2_sA_9_10*//*]p2_sA_8_10*//*]p2_sA_7_10*/
        /*[p2_sA_11_13*//*[p2_sA_11_12*//*[p2_sA_11_11*/log.Add(/*[p2_e4*/typeof(TVal).Name + ":" + same/*]p2_e4*/);/*]p2_sA_11_11*//*]p2_sA_10_11*//*]p2_sA_9_11*//*]p2_sA_8_11*/
        /*[p2_sA_12_13*//*[p2_sA_12_12*/trace.Add("fill" + added);/*]p2_sA_12_12*//*]p2_sA_11_12*//*]p2_sA_10_12*//*]p2_sA_9_12*/
        /*[p2_sA_13_13*/return s1 + "|" + string.Join(";", log) + "|" + stat.N + ":" + stat.Mean.ToString("F2") + "|" + Best + "|" + string.Join(",", trace);/*]p2_sA_13_13*//*]p2_sA_12_13*//*]p2_sA_11_13*//*]p2_sA_10_13*/
    }
    public IEnumerable<string> Dump(string prefix) {
        /*[p2_sE_0_3*//*[p2_sE_0_2*//*[p2_sE_0_1*//*[p2_sE_0_0*/int i = 0;/*]p2_sE_0_0*/
        /*[p2_sE_1_3*//*[p2_sE_1_2*//*[p2_sE_1_1*/var sb = new StringBuilder(prefix);/*]p2_sE_1_1*//*]p2_sE_0_1*/
        /*[p2_sE_2_3*//*[p2_sE_2_2*/foreach (var kv in map.OrderBy(k => k.Key.ToString())) {
            /*[p2_sF_0_3*//*[p2_sF_0_2*//*[p2_sF_0_1*//*[p2_sF_0_0*/sb.Append(kv.Key).Append('=').Append(kv.Value);/*]p2_sF_0_0*/
            /*[p2_sF_1_3*//*[p2_sF_1_2*//*[p2_sF_1_1*/i++;/*]p2_sF_1_1*//*]p2_sF_0_1*/
            yield return sb.ToString() + "#" + i;
            /*[p2_sF_2_3*//*[p2_sF_2_2*/sb.Clear();/*]p2_sF_2_2*//*]p2_sF_1_2*//*]p2_sF_0_2*/
            /*[p2_sF_3_3*/sb.Append(prefix).Append(/*[p2_e5*/i * capacity/*]p2_e5*/);/*]p2_sF_3_3*//*]p2_sF_2_3*//*]p2_sF_1_3*//*]p2_sF_0_3*/
        }/*]p2_sE_2_2*//*]p2_sE_1_2*//*]p2_sE_0_2*/
        /*[p2_sE_3_3*/capacity += i;/*]p2_sE_3_3*//*]p2_sE_2_3*//*]p2_sE_1_3*//*]p2_sE_0_3*/
        yield return "cap" + capacity;
    }
}
class P { static void Main() {
    var c = new Cache<string, int>(); var ev = new List<string>(); c.Evicted += k => ev.Add(k);
    Console.WriteLine(c.FillAsync(new[] { ("x", 3), ("y", 9), ("z", 4), ("x", 1) }, v => v * 1.5).Result);
    Console.WriteLine(string.Join(" ", c.Dump(">")) + " " + string.Join(",", ev));
    Console.WriteLine(c.FillAsync(new (string, int)[0], v => v).Result);
    var d = new Cache<int, double>();
    Console.WriteLine(d.FillAsync(new[] { (1, 0.5), (2, -1.0) }, v => v).Result + string.Join(" ", d.Dump("!")));
} }
