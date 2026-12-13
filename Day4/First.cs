
var input = File.ReadAllLines("./Day4/input.txt")
    .Select(barcode =>
        new Barcode([.. barcode.Select(c => c == '?' ? new Incognit(0, []) : new Color(c))]));
int answer = 0;

foreach (var barcode in input)
{
    Barcode candidateIntrutions = new([]);
    foreach (var color in barcode.Colors)
    {
        candidateIntrutions = candidateIntrutions with
        {
            Colors = [ ..candidateIntrutions.Colors.Append(color switch
            {
                char c => c,
                Incognit i => i with { Type = candidateIntrutions.Colors.Count(c => c is Incognit) },
            })]
        };

        var print = printInstructions(candidateIntrutions.Colors, barcode.Colors.Length);

        var hasMismatchColors = print.Colors
            .Select((color, index) => (color, index) switch
            {
                (char c, int i) when barcode.Colors[i] is char bc && c != bc => 0,
                _ => 1
            })
            .Any(v => v == 0);

        if (hasMismatchColors) continue;

        var printAjusted = print with
        {
            Colors = [.. print.Colors.Select((color,index) => (color,index) switch
            {
                (char c, int i) when barcode.Colors[i] is char => c,
                (char c, int i) when barcode.Colors[i] is not char => c,
                (Incognit c, int i) when barcode.Colors[i] is char v =>
                    c with {Posibilities = [.. c.Posibilities.Append(v)]},
                (Incognit c, int i) when barcode.Colors[i] is Incognit => c,
                _ => color
            })]
        };

        var possibilities = printAjusted.Colors
            .Where(c => c is Incognit)
            .Select(c => c.Value as Incognit)
            .GroupBy(c => c!.Type)
            .Select(g => new Incognit(g.Key, [.. g.SelectMany(c => c!.Posibilities).Distinct()]))
            .ToArray();

        if (possibilities.All(p => p.Posibilities.Length == 1 || p.Posibilities.Length == 0))
        {
            var finalInstructions = candidateIntrutions with
            {
                Colors = [.. candidateIntrutions.Colors.Select(c => c switch
                {
                    Incognit i when possibilities.FirstOrDefault(p => p.Type == i.Type)?.Posibilities.Length == 1
                        => possibilities.FirstOrDefault(p => p.Type == i.Type)?.Posibilities[0] ?? '?',
                    _ => c
                })]
            };
            var printFinal = printInstructions(finalInstructions.Colors, barcode.Colors.Length);
            answer+= finalInstructions.Colors.Length;
            break;
        } 
    }
}

Console.WriteLine($"Answer: {answer}");

static Barcode printInstructions(Color[] instructions, int lineLength)
{
    List<Color> result = [];
    for (int i = 0; i < lineLength; i += instructions.Length)
    {
        result.AddRange(instructions);
    }
    return new Barcode([.. result.Take(lineLength)]);
}

public record Incognit(int Type, char[] Posibilities);

public union Color(char, Incognit);
public record Barcode(Color[] Colors)
{
    public override string ToString() =>
        string.Join("", Colors.Select(static color => color switch
        {
            char c => c,
            Incognit(var type, var posibilities) => '?'
        }));
};