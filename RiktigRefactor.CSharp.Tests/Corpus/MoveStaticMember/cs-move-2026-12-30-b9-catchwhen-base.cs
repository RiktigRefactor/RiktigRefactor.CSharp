// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { try { throw new Exception("abc"); } catch (Exception e) when (e.Message.Length == P.K) { Console.WriteLine("caught"); } catch (Exception) { Console.WriteLine("other"); }; } }
class Q { }
