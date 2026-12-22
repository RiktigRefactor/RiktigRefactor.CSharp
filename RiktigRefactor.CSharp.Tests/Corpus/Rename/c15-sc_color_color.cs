// ATTACK a Color
// ATTACK b Shade
// ATTACK c Color
enum Color { Red, Green }
class Paint { public Color /*@a*/Tint = Color.Green; public static Color /*@c*/Default = Color.Red; public string Show() => Tint + " " + Color.Red + " " + Default; }
class /*@b*/Pal { public static string Red = "pal-red"; }
class P { static void Main() { System.Console.WriteLine(new Paint().Show() + Pal.Red); } }
