// PART 1

var input = File.ReadAllText("Day2.txt").Trim();

int pos = 0, sum = 0;
var pattern = "roygbv";

foreach (var current in input)
{
    var indexOfCurrent = pattern.IndexOf(current);
    var distance = (indexOfCurrent - pos + pattern.Length) % pattern.Length;

    if (distance == 0)
        distance = pattern.Length;

    sum += distance;
    pos = indexOfCurrent;
}

Console.WriteLine(sum);

// PART 2
var remaining = new int[pattern.Length];
foreach (var current in input)
    remaining[pattern.IndexOf(current)]++;

pos = 0;
sum = 0;

for (var instruction = 0; instruction < input.Length; instruction++)
{
    for (var distance = 6; distance > 0; distance--)
    {
        var next = (pos + distance) % pattern.Length;
        if (remaining[next] == 0)
            continue;

        sum += distance;
        pos = next;
        remaining[next]--;
        break;
    }
}

Console.WriteLine(sum);