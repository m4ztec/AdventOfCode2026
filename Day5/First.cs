
using System.IO.Pipelines;

var input = File.ReadAllLines("./Day4/input.txt");

int answer = 0;

static int Execute(int input, Button button) => button switch
{
    MultiplyButton a => input * a.Multiplier,
    DivideButton a => input / a.Dividor,
    NumberButton a => input * 10 + a.Number,
    OtalButton => 1,
    ReplaceButton a =>
        int.TryParse($"{input}".Replace($"{a.From}", $"{a.To}"), out var result) ? result : -1,
    BackButton => int.TryParse($"{input}"[..^1], out var result) ? result : -1 
};

public record MultiplyButton(int Multiplier);
public record DivideButton(int Dividor);
public record NumberButton(int Number);
public record OtalButton();
public record ReplaceButton(int From, int To);
public record BackButton();

public union Button(
    MultiplyButton,
    DivideButton,
    NumberButton,
    OtalButton,
    ReplaceButton,
    BackButton
);
