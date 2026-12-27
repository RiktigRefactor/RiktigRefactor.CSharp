// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
using System; using System.Linq; using System.Linq.Expressions;
class P { static int n = 1; static void Main() { int k = 2; Expression<Func<int, int>> e = x => /*[a*/x + k/*]a*/; Console.WriteLine(e.Body.NodeType); var q = new[] { 1, 2 }.AsQueryable().Where(x => /*[b*/x > k - 1/*]b*/); Console.WriteLine(q.Expression.ToString().Contains("Invoke")); Expression<Func<Func<int>>> n2 = () => () => /*[c*/n + 1/*]c*/; Console.WriteLine(((LambdaExpression)n2.Body).Body.NodeType); } }
