// ATTACK a Q
using System;
using System.ComponentModel.DataAnnotations;
public class P { public static string /*@a*/Title => "t"; }
class Q { }
class M
{
    [Display(Name = "Title", ResourceType = typeof(P))] public int A { get; set; }
    static void Main()
    {
        var d = (DisplayAttribute)typeof(M).GetProperty("A")!.GetCustomAttributes(typeof(DisplayAttribute), false)[0];
        try { Console.WriteLine(d.GetName()); } catch (Exception e) { Console.WriteLine(e.GetType()); }
    }
}
