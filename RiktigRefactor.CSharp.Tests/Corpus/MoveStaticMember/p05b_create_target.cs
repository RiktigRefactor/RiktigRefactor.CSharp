// ATTACK 1 New1 --create-target
// ATTACK 1_2 Sub.New2 --create-target
// ATTACK 1_3 Console --create-target
// ATTACK 1_4 Lib.Helper --create-target
// ATTACK 1_5 Helper --create-target
// ATTACK 1_6 Exists --create-target
// ATTACK 1_7 Outer.New3 --create-target
// ATTACK 1_8 Home.Mm --create-target
// ATTACK 2 Home.NewExt --create-target
// ATTACK 2_2 Far.NewExt --create-target
// ATTACK 3 New4 --create-target
// ATTACK 4 New5 --create-target
// ATTACK 1_9 System --create-target
// ATTACK 1_10 Home.System --create-target
// ATTACK 1_11 Home --create-target
// ATTACK 1_12 New6<T> --create-target
// ATTACK 1_13 @class --create-target
// ATTACK 1_14 Home.Use.New7 --create-target
// ATTACK 5 New8 --create-target
// ATTACK 1_15 Home.Lib --create-target
using System;
using System.Linq;
using System.Collections.Generic;
using Lib;
using W = System.Text.StringBuilder;
namespace Lib { public static class Helper { public static string Mm() => "Lib.Helper.Mm"; } }
namespace Home {
    public static class S {
        public static string /*@1_2*//*@1_3*//*@1_4*//*@1_5*//*@1_6*//*@1_7*//*@1_8*//*@1_9*//*@1_10*//*@1_11*//*@1_12*//*@1_13*//*@1_14*//*@1_15*//*@1*/Mm() => "S.Mm";
        public static string /*@2_2*//*@2*/Ext(this string s) => "Ext";
        public static string /*@3*/Body(IEnumerable<int> xs) => new W().Append(xs.Select(x => x + 1).Sum()).ToString() + Helper.Mm();
        private static string Priv() => "priv";
        internal static string /*@4*/UsesPriv() => Priv();
        public static string /*@5*/NeedsNs() => new Use().Go().Length.ToString();
    }
    class Use { public string Go() => Helper.Mm() + S.Mm() + "x".Ext(); }
}
class Outer { }
static class Program { static void Main() { Console.WriteLine(new Home.Use().Go() + Home.S.Body(new[] { 1 }) + Home.S.UsesPriv() + Home.S.NeedsNs()); } }
//// FILE Exists.cs
// nothing here
