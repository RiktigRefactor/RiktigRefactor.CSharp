using System;

var points = 0;
/*|*/if (1 != 1)
{
    points = 9;
}
else
{
    points++;
    points++;
}

if (points != 2)
{
    throw new Exception($"Expected 2 but got {points}.");
}
