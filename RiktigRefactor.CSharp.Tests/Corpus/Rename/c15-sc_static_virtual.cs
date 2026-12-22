// ATTACK a Make
// ATTACK b Create
// ATTACK c Name
// ATTACK d Zero
using System;
interface IFac<T> where T : IFac<T> { static abstract T /*@a*/Create(); static virtual string /*@c*/Label => "I"; static abstract T Zero { get; } }
struct A : IFac<A> { public static A Create() => new A(); public static A /*@b*/Build() => new A(); public static string Name => "A.Name"; public static A /*@d*/Nil => default; public static A Zero => default; }
class P { static string Use<T>() where T : IFac<T> => T.Create().GetType().Name + T.Label + T.Zero; static void Main() { Console.WriteLine(Use<A>() + A.Build() + A.Name + A.Nil); } }
