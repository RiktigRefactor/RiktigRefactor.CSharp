// ATTACK a Helper
// ATTACK b args
// ATTACK c Main
// ATTACK d Count
// ATTACK e Util
using System; using static Util;
int /*@a*/count = 1; int /*@b*/n = args.Length; Console.WriteLine(count + n + Helper.V + Count());
int /*@c*/Local() => 5; Console.WriteLine(Local() + Tool.Count);
static class Helper { public static int V = 10; }
static class Util { public static int /*@d*/Num() => 7; public static int Count() => 8; }
static class /*@e*/Tool { public static int Count = 9; }
