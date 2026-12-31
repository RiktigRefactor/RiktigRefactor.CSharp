using System;
using System.ComponentModel.DataAnnotations;

public class Limits
{
    public static ValidationResult? /*|*/Check(object value) => value is 1 ? new ValidationResult("too small") : ValidationResult.Success;
}

class Order
{
    [CustomValidation(typeof(Limits), "Check")]
    public int Count { get; set; } = 1;
}

class Program
{
    static void Main()
    {
        var order = new Order();
        if (Validator.TryValidateObject(order, new ValidationContext(order), null, true))
        {
            throw new Exception("The attribute names the method that finds the order not valid.");
        }
    }
}
