// ATTACK verbatim Fresh
// ATTACK raw Fresh
// ATTACK comments Fresh
// ATTACK interp Fresh
// ATTACK oneline Fresh
using System;
using System.Collections.Generic;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    class Inner
    {
        public static string A(int i)
        {
            if (i >= 0)
            {
                return /*[verbatim*/new[]
                {
                    @"first
                    second line
  third",
                    "plain",
                }/*]verbatim*/[i];
            }
            return "";
        }
        public static string B(int i)
        {
            if (i >= 0)
            {
                return /*[raw*/new[]
                {
                    """
                    raw one
                      indented
                    """,
                    "x",
                }/*]raw*/[i];
            }
            return "";
        }
        public static int C(int i)
        {
            if (i >= 0)
            {
                return /*[comments*/new[]
                {
                    1, // one
                    /* two
                       spans lines */ 2,
                }/*]comments*/[i];
            }
            return 0;
        }
        const string K = "k";
        public static string D(int i)
        {
            if (i >= 0)
            {
                return /*[interp*/new[]
                {
                    $@"{K}
                  tail",
                    $"{K}!",
                }/*]interp*/[i];
            }
            return "";
        }
        public static int E(string key) => /*[oneline*/new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 }/*]oneline*/.GetValueOrDefault(key, -1);
    }
    static void Main()
    {
        L(Inner.A(0).Replace(" ", "_")); L(Inner.B(0).Replace(" ", "_")); L(Inner.C(1)); L(Inner.D(0).Replace(" ", "_")); L(Inner.E("b")); L(Inner.E("z"));
    }
}
