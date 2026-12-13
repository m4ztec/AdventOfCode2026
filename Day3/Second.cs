
var input = File.ReadAllLines("./Day3/input.txt")
    .SelectMany((line, y) =>
        line.Select((c, x) => new
        {
            Value = c == '#' ? 1 : 0,
            X = x,
            Y = y
        }));

var maxX = input.Max(a => a.X);
var maxY = input.Max(a => a.Y);
int totalSquares = 0;

var treePositions = input.Where(a => a.Value == 1).ToList();
foreach (var currentTree in treePositions)
{
    var canditateSecondTrees = treePositions
        .Where(a =>
            a.X >= currentTree.X && a.Y >= currentTree.Y
            && (a.X != currentTree.X || a.Y != currentTree.Y))
        .ToArray();

    foreach (var secondTree in canditateSecondTrees)
    {
        var spacingX = secondTree.X - currentTree.X;
        var spacingY = secondTree.Y - currentTree.Y;

        var thirdTree = treePositions.FirstOrDefault(a => a.X == secondTree.X - spacingY && a.Y == secondTree.Y + spacingX);
        if (thirdTree == null) continue;
        var fourthTree = treePositions.FirstOrDefault(a => a.X == thirdTree.X - spacingX && a.Y == thirdTree.Y - spacingY);
        if (fourthTree == null || fourthTree.Y == currentTree.Y) continue;

        totalSquares++;
    }
}
  
Console.WriteLine($"Total squares: {totalSquares}");