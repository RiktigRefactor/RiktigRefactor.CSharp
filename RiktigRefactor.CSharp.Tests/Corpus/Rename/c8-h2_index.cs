// ATTACK a Size
// ATTACK b Length
// ATTACK c Cut
// ATTACK d Slice
class C { public int /*@a*/Length { get { System.Console.WriteLine("Length"); return 3; } } public int Count { get { System.Console.WriteLine("Count"); return 3; } } public int this[int i] => i; public int /*@c*/Slice(int a, int b) => a * 10 + b; }
class C2 { public int /*@b*/Len { get { System.Console.WriteLine("Len"); return 3; } } public int Count { get { System.Console.WriteLine("Count"); return 3; } } public int this[int i] => i; public string this[System.Range r] => "range"; public string /*@d*/Sub(int a, int b) => "sub"; }
class P { static void Main() { var c = new C(); System.Console.WriteLine(c[^1] + " " + c[1..2] + " " + (c is [0, .., 2])); var d = new C2(); System.Console.WriteLine(d[^1] + d[1..] + (d is [0, ..]) + d.Len + d.Sub(1, 2)); } }
