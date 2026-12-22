// ATTACK a MyTS
namespace System { class /*@a*/ThreadStaticAttribute : System.Attribute { } }
class P { [System.ThreadStatic] static int v; static void Main() { v = 5; int seen = -1; var t = new System.Threading.Thread(() => seen = v); t.Start(); t.Join(); System.Console.WriteLine(seen); } }
