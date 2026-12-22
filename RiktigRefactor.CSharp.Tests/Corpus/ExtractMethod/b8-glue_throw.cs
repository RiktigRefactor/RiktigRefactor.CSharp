// ATTACK sel Foo
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static void throwFoo(string m) { Console.WriteLine("hijack"); } static void M(string m) { throw/*[sel*/(new Exception(m + "!"))/*]sel*/; } static void Main() { try { M("a"); } catch (Exception e) { Console.WriteLine(e.Message); } } }
