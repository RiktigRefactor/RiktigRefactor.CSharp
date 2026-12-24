// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string T(Func<string> f) { try { return f(); } catch (Exception e) { return e.GetType().Name; } }
    static string /*@kept*/A() { try { throw new Exception(); } catch (Exception e) when (e.Message != null) { return "w"; } }
    static string /*@a*/B() { try { throw new Exception(); } catch (Exception e) when (e.Message == null) { return "w"; } }
    static void Main()
    {
        Console.WriteLine(T(B) + A());
    }
}
