// ATTACK array InArray2
// ATTACK dict InDictionary2
// ATTACK field InField2
// ATTACK local InLocal2
// ATTACK nested Inner2
// ATTACK member Twice2
// ATTACK joined Joined2
// ATTACK shown Shown2
using System;
using System.Collections.Generic;
namespace App
{
    class /*@array*/InArray { }
    class /*@dict*/InDictionary { }
    class /*@field*/InField { }
    class /*@local*/InLocal { }
    class Outer<T> { public class /*@nested*/Inner { } }
    class Members { public static int /*@member*/Twice(int number) => number * 2; }
    class /*@joined*/Joined { }
    class /*@shown*/Shown { }
    static class Program
    {
        const string Space = "App";
        static readonly string kept = "App.InField";
        static void Show(string name) => Console.WriteLine(Type.GetType(name) is null ? "not found" : "found");
        static void Main()
        {
            string[] names = { "App.InArray", "App.Outer`1+Inner", "App.Members", "Twice" };
            var map = new Dictionary<string, string> { ["o"] = @"App.InDictionary" };
            var local = """App.InLocal""";
            Show(names[0]);
            Show(names[1]);
            Show(map["o"]);
            Show(kept);
            Show(local);
            Show(Space + ".Joined");
            Console.WriteLine(Type.GetType(names[2]).GetMethod(names[3])?.Invoke(null, new object[] { 3 }));
            Console.WriteLine("App.Shown is only shown.");
        }
    }
}
