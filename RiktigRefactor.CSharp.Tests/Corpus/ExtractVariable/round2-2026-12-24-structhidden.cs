// ATTACK prop V
// ATTACK idx V
// ATTACK hat V
// ATTACK pat V
// ATTACK spread V
// ATTACK concat V
// ATTACK interp V
// ATTACK tostr V
// ATTACK patprop V
// ATTACK listpat V
// ATTACK aw V
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
struct S
{
    public int N;
    public int Next { get { N++; return N * 10; } }
    public int this[int i] { get { N++; return N * 10 + i; } }
    public int Length { get { N++; return 3; } }
    public void Deconstruct(out int a, out int b) { N++; a = N; b = 0; }
    public TaskAwaiter<int> GetAwaiter() { N++; return Task.FromResult(N).GetAwaiter(); }
    public IEnumerator<int> GetEnumerator() { N++; yield return N; }
    public override string ToString() { N++; return "S" + N; }
}
static class Program
{
    static void Use(S s, object r) { Console.WriteLine(s.N + " " + r); }
    static int First(List<int> l) => l[0];
    static void Main()
    {
        { var s = new S(); Use(s, /*[prop*/s.Next/*]prop*/); }
        { var s = new S(); Use(s, /*[idx*/s[1]/*]idx*/); }
        { var s = new S(); Use(s, /*[hat*/s[^1]/*]hat*/); }
        { var s = new S(); Use(s, /*[pat*/s is (var a, _) ? a : 0/*]pat*/); }
        { var s = new S(); Use(s, /*[spread*/First([.. s])/*]spread*/); }
        { var s = new S(); Use(s, /*[concat*/s + ""/*]concat*/); }
        { var s = new S(); Use(s, /*[interp*/$"{s}"/*]interp*/); }
        { var s = new S(); Use(s, /*[tostr*/s.ToString()/*]tostr*/); }
        { var s = new S(); Use(s, /*[patprop*/s is { Next: > 0 }/*]patprop*/); }
        { var s = new S(); Use(s, /*[listpat*/s is [_, ..]/*]listpat*/); }
        Aw().Wait();
    }
    static async Task Aw() { var s = new S(); Use(s, /*[aw*/await s/*]aw*/); }
}
