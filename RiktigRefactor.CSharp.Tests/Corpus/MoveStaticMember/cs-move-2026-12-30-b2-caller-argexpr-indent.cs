// ATTACK a N.Q
// ATTACK b N.Q
using System; using System.Runtime.CompilerServices;
class P
{
    static public string Ex(int x, [CallerArgumentExpression("x")] string f = "") => f;
    public static string /*@a*/F(int y) => Ex(y
        + 1);
    public static string /*@b*/G(int y)
    {
        return Ex(y /*c*/
              * 2);
    }
    static void Main() { Console.WriteLine(F(1).Replace(" ", ".") + G(2).Replace(" ", ".")); }
}
namespace N
{
    class Q
    {
    }
}
