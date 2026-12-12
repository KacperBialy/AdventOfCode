// PART 1
var resultPart1 = File.ReadAllLines("Day1.txt")
    .Select(int.Parse)
    .CountBy(number => number)
    .OrderByDescending(keyValuePair => keyValuePair.Value)
    .Take(3)
    .Aggregate(1, (acc, keyValuePair) => acc * keyValuePair.Key);

Console.WriteLine(resultPart1);

// PART 2

var resultPart2 = File.ReadAllLines("Day1.txt")
    .Select(int.Parse)
    .CountBy(number => number)
    .OrderBy(keyValuePair => keyValuePair.Value)
    .Take(3)
    .Aggregate(1, (acc, keyValuePair) => acc * keyValuePair.Key);

Console.WriteLine(resultPart2);
