// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
namespace System2 { }
class System1 { }
namespace App { class Console { public static void WriteLine(string s) { global::System.Console.WriteLine("app:" + s); } }
  class P { static void Main() { var sb = new global::System.Text.StringBuilder("x"); /*[sel*/sb.Append("y"); var sb2 = sb; Console.WriteLine(sb.ToString());/*]sel*/ global::System.Console.WriteLine(sb2.Length); } } }
