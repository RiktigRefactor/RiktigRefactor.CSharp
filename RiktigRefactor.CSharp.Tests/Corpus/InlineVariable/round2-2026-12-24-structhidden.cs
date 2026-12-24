// ATTACK prop -
// ATTACK idx -
// ATTACK hat -
// ATTACK pat -
// ATTACK spread -
// ATTACK concat -
// ATTACK interp -
// ATTACK tostr -
// ATTACK patprop -
// ATTACK listpat -
// ATTACK aw -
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
        {
            var s = new S();
            var /*@prop*/r = s.Next;
            Use(s, r);
        }
        {
            var s = new S();
            var /*@idx*/r = s[1];
            Use(s, r);
        }
        {
            var s = new S();
            var /*@hat*/r = s[^1];
            Use(s, r);
        }
        {
            var s = new S();
            var /*@pat*/r = s is (var a, _) ? a : 0;
            Use(s, r);
        }
        {
            var s = new S();
            var /*@spread*/r = First([.. s]);
            Use(s, r);
        }
        {
            var s = new S();
            var /*@concat*/r = s + "";
            Use(s, r);
        }
        {
            var s = new S();
            var /*@interp*/r = $"{s}";
            Use(s, r);
        }
        {
            var s = new S();
            var /*@tostr*/r = s.ToString();
            Use(s, r);
        }
        {
            var s = new S();
            var /*@patprop*/r = s is { Next: > 0 };
            Use(s, r);
        }
        {
            var s = new S();
            var /*@listpat*/r = s is [_, ..];
            Use(s, r);
        }
        Aw().Wait();
    }
    static async Task Aw() {
            var s = new S();
            var /*@aw*/r = await s;
            Use(s, r);
        }
}
