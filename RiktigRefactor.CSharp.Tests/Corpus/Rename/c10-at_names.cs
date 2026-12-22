// ATTACK a evt
// ATTACK b class
// ATTACK c @int
// ATTACK d await
class P { static async System.Threading.Tasks.Task Main() { int /*@a*/@event = 1; int /*@b*/k = 2; int /*@c*/m = 3; int /*@d*/w = 4; System.Console.WriteLine(new { @event, k, m, w } + nameof(@event) + nameof(k)); await System.Threading.Tasks.Task.Yield(); System.Func<int> f = () => w + 1; System.Console.WriteLine(f() + w); } }
