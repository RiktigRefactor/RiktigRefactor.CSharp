// ATTACK a @class.@event
// ATTACK b class.event
using System;
class P { public static int /*@a*/@int() => 1; public static int /*@b*/@return = 3; static void Main() => Console.WriteLine(@int() + P.@return + @nameof()); static int @nameof() => 1; }
namespace @class { class @event { } }
