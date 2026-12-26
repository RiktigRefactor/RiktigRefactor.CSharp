using System;

var number = 1;
Console.Write(number);
var second = 2;
if (second != 2)
{
    throw new Exception($"Expected 2 but got {second}.");
}
