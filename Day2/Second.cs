

//roygbv
var directionMap = new Dictionary<char, int>()
{
   ['o'] = 1,
   ['y'] = 2,
   ['g'] = 3,
   ['b'] = 4,
   ['v'] = 5,
   ['r'] = 6,
};

var input = File.ReadAllLines("./Day2/input.txt")
    .First()
    .OrderByDescending(c => directionMap[c]);

var current = 'r';
var totalSteps = 0;
foreach (var waypoint in input)  
{
    var steps = (directionMap[waypoint] - directionMap[current] + 6) % 6;
    totalSteps += steps == 0 ? 6 : steps;
    current = waypoint;
}
Console.WriteLine($"Total steps: {totalSteps}");    