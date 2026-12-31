using System;
using System.ComponentModel.DataAnnotations;

public class Texts
{
    public static string /*|*/Title => "Order";
}

class Target
{
}

class Order
{
    [Display(Name = "Title", ResourceType = typeof(Texts))]
    public int Count { get; set; }
}

class Program
{
    static void Main()
    {
        var display = (DisplayAttribute)typeof(Order).GetProperty(nameof(Order.Count))!.GetCustomAttributes(typeof(DisplayAttribute), false)[0];
        if (display.GetName() != "Order")
        {
            throw new Exception("The attribute finds the text by the name of the property.");
        }
    }
}
