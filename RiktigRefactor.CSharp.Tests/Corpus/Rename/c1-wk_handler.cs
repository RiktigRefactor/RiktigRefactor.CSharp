// ATTACK a AppendLit
// ATTACK b DISH
namespace System.Runtime.CompilerServices { ref struct /*@b*/DefaultInterpolatedStringHandler { string s = ""; public DefaultInterpolatedStringHandler(int a, int b) { } public void /*@a*/AppendLiteral(string x) { s += "[" + x + "]"; } public void AppendFormatted<T>(T t) { s += "<" + t + ">"; } public string ToStringAndClear() => s; } }
class P { static void Main() { int x = 1; string s = $"a{x}b"; System.Console.WriteLine(s); } }
