// ATTACK a Color
// ATTACK b var
// ATTACK c dynamic
// ATTACK d nint
// ATTACK e record
// ATTACK f field
// ATTACK g scoped
// ATTACK h extension
// ATTACK i allows
using System;
class /*@a*/Paint { public static string Red = "type"; }
class /*@b*/V { public static implicit operator V(int x) => new V(); public override string ToString() => "V"; }
class /*@c*/Dy { public override string ToString() => "Dy"; }
class /*@d*/Ni { } class /*@e*/Rec { } class /*@g*/Sc { public int x; } class /*@h*/Ex { } class /*@i*/Al { }
class H { public string Red = "prop"; }
class P { H Color => new H(); int /*@f*/g = 3; int Prop { get => g + 1; } string M() => Color.Red + Paint.Red; static void Main() { Console.WriteLine(new P().M()); V v = 5; Console.WriteLine(v); var w = 6; Console.WriteLine(w.GetType() == typeof(int)); Console.WriteLine(new P().Prop); } }
