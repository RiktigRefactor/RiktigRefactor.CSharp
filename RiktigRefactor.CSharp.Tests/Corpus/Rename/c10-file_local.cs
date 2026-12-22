// ATTACK a Helper
// ATTACK b Util
class /*@a*/G { public static string Id() => "global"; }
class P { static void Main() { System.Console.WriteLine(G.Id() + Other.Go()); } }
//// FILE Other.cs
file class /*@b*/Helper { public static string Id() => "file"; }
class Util { public static string Id() => "util"; }
static class Other { public static string Go() => G.Id() + Helper.Id() + Util.Id(); }

