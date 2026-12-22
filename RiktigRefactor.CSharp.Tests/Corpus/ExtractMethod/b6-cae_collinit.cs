// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
class Q : System.Collections.IEnumerable { public List<string> es = new(); public void Add(int v, [CallerArgumentExpression("v")] string e = "") { es.Add(e); } public System.Collections.IEnumerator GetEnumerator() => es.GetEnumerator(); }
class P { static void Main() { int a = 1, b = 2;
                        if (a < b) {
                                /*[sel*/var q = new Q { a +
                                    b, a
                        - b };/*]sel*/
                                Console.WriteLine(string.Join("|", q.es));
                        }
} }
