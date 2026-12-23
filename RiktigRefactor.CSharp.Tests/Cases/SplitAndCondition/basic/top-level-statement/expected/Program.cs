using System;

object value = args.Length == 0 ? "text" : 1;
var result = "none";
if (value != null)
{
    if (value is string text)
    {
        result = text;
    }
}

if (result != "text")
{
    throw new Exception(result);
}
