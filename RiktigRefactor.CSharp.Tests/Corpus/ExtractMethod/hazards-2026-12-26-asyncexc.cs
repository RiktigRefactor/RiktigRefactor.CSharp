// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
using System; using System.Threading; using System.Threading.Tasks;
class P { static AsyncLocal<int> al = new();
 static async Task<int> F(int k) { int x = 0; try { /*[a*/await Task.Yield(); if (k == 1) throw new OperationCanceledException("c"); if (k == 2) throw new AggregateException(new Exception("i")); x = 5;/*]a*/ } catch (OperationCanceledException e) { return -1; } catch (AggregateException e) { return -e.InnerExceptions.Count - 5; } return x; }
 static async Task<string> G(CancellationToken t) { try { return /*[b*/await H(t) + "b"/*]b*/; } catch (Exception e) { return e.GetType().Name + (e is TaskCanceledException c && c.Task != null); } }
 static async Task<string> H(CancellationToken t) { await Task.Delay(1000, t); return "h"; }
 static async Task Main() { for (int i = 0; i < 3; i++) Console.WriteLine(await F(i)); Console.WriteLine(await G(new CancellationToken(true))); /*[c*/await Task.Yield(); al.Value = 4;/*]c*/ Console.WriteLine(al.Value); } }
