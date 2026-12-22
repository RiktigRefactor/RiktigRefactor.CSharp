// ATTACK a renamed
class P { static void Main() { int /*@a*/x = 3; var s = $"{x}{x,5}{x:D3}{{x}}" + $@"{x}""x""" + $$"""{{x}} {x} """ + $"{(x > 2 ? x : -x)}{new { x }}"; System.Console.WriteLine(s); } }
