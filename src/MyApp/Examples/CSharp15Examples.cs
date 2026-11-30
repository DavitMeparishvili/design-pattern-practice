namespace MyApp.Examples;

/// <summary>
/// C# 15 features, which ship with .NET 11.
/// The memory-safety preview is intentionally excluded: it requires
/// LangVersion=preview, which this repo forbids.
/// </summary>
public static class CSharp15Examples
{
    public static void Run()
    {
        CollectionExpressionArguments();
        UnionTypes();
        ClosedHierarchies();
        ExtensionIndexers();
        LabeledJumps();
        StaticInterfaceMembers();
    }

    private static void CollectionExpressionArguments()
    {
        string[] values = ["one", "two", "three"];
        List<string> names = [with(capacity: values.Length * 2), .. values];
        HashSet<string> set = [with(StringComparer.OrdinalIgnoreCase), "Hello", "HELLO", "hello"];
        Console.WriteLine($"[15] collection expression arguments: names={names.Count}, distinct set={set.Count}");
    }

    private static void UnionTypes()
    {
        Pet pet = new Dog("Rex");
        var description = pet switch
        {
            Dog dog => $"dog {dog.Name}",
            Cat cat => $"cat {cat.Name}",
            Bird bird => $"bird {bird.Name}",
        };
        Console.WriteLine($"[15] union type exhaustive switch: {description}");
    }

    private static void ClosedHierarchies()
    {
        GateState gate = new Open(50);
        var description = gate switch
        {
            Closed => "closed",
            Open(var percent) => $"{percent}% open",
        };
        Console.WriteLine($"[15] closed hierarchy exhaustive switch: {description}");
    }

    private static void ExtensionIndexers()
    {
        IEnumerable<int> numbers = Enumerable.Range(1, 10);
        Console.WriteLine($"[15] extension indexer: numbers[2]={numbers[2]}");
    }

    private static void LabeledJumps()
    {
        List<string> visited = [];
    outer:
        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                if (column == 1)
                {
                    continue outer;
                }

                if (row == 2)
                {
                    break outer;
                }

                visited.Add($"{row}{column}");
            }
        }

        Console.WriteLine($"[15] labeled break/continue visited: {string.Join(',', visited)}");
    }

    private static void StaticInterfaceMembers()
    {
        Console.WriteLine($"[15] static interface member: 250 cm = {IMeasurement.ToMeters(250)} m");
    }
}

public record class Cat(string Name);

public record class Dog(string Name);

public record class Bird(string Name);

public readonly union Pet(Cat, Dog, Bird);

public closed record class GateState;

public record class Closed : GateState;

public record class Open(float Percent) : GateState;

public static class SequenceIndexer
{
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index);
    }
}

public interface IMeasurement
{
    public static double ToMeters(double centimeters) => centimeters / 100;
}
