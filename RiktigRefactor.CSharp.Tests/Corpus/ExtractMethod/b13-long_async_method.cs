// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { static async Task<string> Run(string[] urls, CancellationToken ct) {
    var results = new Dictionary<string, int>(); int failures = 0; var sw = new System.Text.StringBuilder();
    foreach (var u in urls) {
        ct.ThrowIfCancellationRequested();
        int len;
        try { await Task.Delay(1, ct); if (u.Length == 0) throw new ArgumentException("empty"); len = u.Length * 2; }
        catch (ArgumentException ex) { failures++; sw.Append(ex.Message[0]); continue; }
        /*[sel*/if (!results.TryGetValue(u, out var prev)) prev = 0;
        results[u] = prev + len;
        string key = u.ToUpperInvariant();
        sw.Append(key).Append(results[u]).Append(failures > 0 ? '!' : '.');/*]sel*/
        await Task.Yield();
        sw.Append(key.Length);
    }
    return sw + "|" + failures + "|" + results.Count; }
  static void Main() { Console.WriteLine(Run(new[] { "a", "", "bb", "a" }, default).Result); } }
