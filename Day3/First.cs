
char[][] input = File.ReadAllLines("./Day3/input.txt")
    .Select(line => line.ToCharArray())
    .ToArray();

int totalSquares = 0;
for (int l = 0; l < input.Length; l++)
{
    var treeIndexesOnTheline = input[l].Index().Where(a => a.Item == '#').Select(a => a.Index).ToList();

    foreach (var currentTreeIndex in treeIndexesOnTheline)
    {
        foreach (var nextTreeIndex in treeIndexesOnTheline.Where(a => a > currentTreeIndex))
        {
            if (nextTreeIndex == 0) continue;
            var spacing = nextTreeIndex - currentTreeIndex;
            if (l + spacing >= input.Length) continue;
            
            if (input[l+spacing][nextTreeIndex] == '#')
            {
                if(input[l+spacing][nextTreeIndex-spacing] == '#')
                {
                    totalSquares++;
                }
            }
        }
    }
}

Console.WriteLine($"Total squares: {totalSquares}");