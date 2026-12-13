

var input = File.ReadAllLines("./Day1/input.txt");
var numbers = input.Select(int.Parse)
    .CountBy(n => n)
    .OrderByDescending(kv => kv.Value)
    .Take(3)
    .Aggregate(1, (acc, kv) => acc * kv.Key);

Console.WriteLine($"Top 3 numbers multiplied: {numbers}");