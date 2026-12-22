// ATTACK a renamed
class P { static void Main() {
#line 100 "Other.cs"
 int a = 1;
#line (1, 1) - (1, 30) 5 "Third.cs"
 int /*@a*/b = 2; int a2 = a;
#line hidden
 int c = b + a;
#line default
 System.Console.WriteLine(a + b + c + a2); } }
