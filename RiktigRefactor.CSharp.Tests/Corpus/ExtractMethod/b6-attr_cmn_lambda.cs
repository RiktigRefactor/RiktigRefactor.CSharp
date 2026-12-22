// ATTACK sel Extracted --allow-delegate-identity-changes
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
class My : Attribute { public string N; public My([CallerMemberName] string n = "") { N = n; } }
class P { static void Main() { /*[sel*/Action a = [My] () => { };/*]sel*/ Console.WriteLine(((My)a.Method.GetCustomAttributes(typeof(My), false)[0]).N); } }
