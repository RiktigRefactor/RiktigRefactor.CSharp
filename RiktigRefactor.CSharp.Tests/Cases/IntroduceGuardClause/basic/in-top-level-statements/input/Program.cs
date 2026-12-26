using System;

var points = 0;
foreach (var number in new[] { 1, -2, 3 })
{
    /*|*/if (number > 0)
    {
        Func<int> twice = () => number * 2;
        points += twice();
    }
    else
    {
        continue;
    }

    points++;
}

if (points != 10)
{
    throw new Exception($"Expected 10 but got {points}.");
}
