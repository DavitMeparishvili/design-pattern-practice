using MyApp.Decorator;
using MyApp.Examples;
using MyApp.Observer;
using MyApp.Strategy;

(string Key, string Label, Action Run)[] options =
[
    ("1", "C# 13 features", CSharp13Examples.Run),
    ("2", "C# 14 features", CSharp14Examples.Run),
    ("3", "C# 15 features", CSharp15Examples.Run),
    ("4", "Modern idioms", ModernIdioms.Run),
    ("5", "String exercises", StringExercises.Run),
    ("6", "Strategy pattern (ch. 1)", StrategyExample.Run),
    ("7", "Observer pattern (ch. 2)", ObserverExample.Run),
    ("8", "Decorator pattern (ch. 3)", DecoratorExample.Run),
    ("0", "Run all", RunAll),
];

PrintMenu(options);

Console.Write("Choose: ");
var input = Console.ReadLine()?.Trim();

var selected = options.FirstOrDefault(option => option.Key == input);
if (selected.Run is null)
{
    Console.WriteLine("Unknown option.");
    Console.WriteLine();
    PrintMenu(options);
    return;
}

Console.WriteLine();
selected.Run();
Console.WriteLine();

static void PrintMenu((string Key, string Label, Action Run)[] menu)
{
    Console.WriteLine("MyApp — C# 13/14/15 examples");
    foreach (var option in menu)
    {
        Console.WriteLine($"{option.Key}  {option.Label}");
    }
}

static void RunGroup(string title, Action run)
{
    Console.WriteLine($"--- {title} ---");
    run();
    Console.WriteLine();
}

static void RunAll()
{
    RunGroup("C# 13", CSharp13Examples.Run);
    RunGroup("C# 14", CSharp14Examples.Run);
    RunGroup("C# 15", CSharp15Examples.Run);
    RunGroup("Modern idioms", ModernIdioms.Run);
    RunGroup("String exercises", StringExercises.Run);
    RunGroup("Strategy pattern (ch. 1)", StrategyExample.Run);
    RunGroup("Observer pattern (ch. 2)", ObserverExample.Run);
    RunGroup("Decorator pattern (ch. 3)", DecoratorExample.Run);
}
