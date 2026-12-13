
var input = File.ReadAllLines("./Day2/input.txt")
    .First();   

//roygbv
var directionMap = new Dictionary<char, int>()
{
   ['r'] = 0,
   ['o'] = 1,
   ['y'] = 2,
   ['g'] = 3,
   ['b'] = 4,
   ['v'] = 5
};

var current = 'r';
var totalSteps = 0;
foreach (var waypoint in input)  
{
    var steps = (directionMap[waypoint] - directionMap[current] + 6) % 6;
    Console.WriteLine($"Current: {current}, Waypoint: {waypoint}, Steps: {steps}");
    totalSteps += steps == 0 ? 6 : steps;
    current = waypoint;
}
Console.WriteLine($"Total steps: {totalSteps}");    