using System;

var points = 0;
points++;
points++;

if (points != 2)
{
    throw new Exception($"Expected 2 but got {points}.");
}
