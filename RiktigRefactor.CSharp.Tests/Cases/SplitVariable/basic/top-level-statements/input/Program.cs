using System;

var number = 1;
Console.Write(number);
/*|*/number = 2;
if (number != 2)
{
    throw new Exception($"Expected 2 but got {number}.");
}
