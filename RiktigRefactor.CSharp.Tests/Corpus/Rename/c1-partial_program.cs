// ATTACK a Program
System.Console.WriteLine("main");
partial class /*@a*/Foo { static int X = Init(); static int Init() { System.Console.WriteLine("Foo init"); return 1; } static Foo() { System.Console.WriteLine("Foo cctor"); } }
