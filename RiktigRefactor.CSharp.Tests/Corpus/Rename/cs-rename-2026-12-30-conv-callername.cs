// ATTACK a Tot
using System;
using System.Runtime.CompilerServices;
class P { static void N([CallerMemberName] string s = "") => Console.WriteLine(s); static int /*@a*/T { set => N(); } static void /*@b*/U() => N(); static void Main() { T = 1; U(); } }
