namespace MyApp.Examples;

/// <summary>
/// The patterns a model most often writes the old way. The old form appears
/// only in comments; every compiled line uses the current idiom.
/// The file-scoped namespace pair is comments-only too: the old form was
/// <c>namespace MyApp.Examples { ... }</c>; every file here is file-scoped.
/// </summary>
public static class ModernIdioms
{
    public static void Run()
    {
        CollectionExpressions();
        ArrayInitializers();
        FieldBackedProperty();
        PrimaryConstructors();
        NullConditionalAssignment();
        PatternMatching();
        ExtensionMembers();
    }

    private static void CollectionExpressions()
    {
        // Old: var names = new List<string>(); names.Add("Ada"); names.Add("Grace");
        List<string> names = ["Ada", "Grace"];
        Console.WriteLine($"[idioms] collection expression: {string.Join(", ", names)}");
    }

    private static void ArrayInitializers()
    {
        // Old: var numbers = new[] { 1, 2, 3 };
        int[] numbers = [1, 2, 3];
        Console.WriteLine($"[idioms] array initializer: {string.Join(", ", numbers)}");
    }

    private static void FieldBackedProperty()
    {
        // Old: private string _name; public string Name { get => _name; set => _name = value ?? ""; }
        var profile = new Profile { Name = " Ada " };
        Console.WriteLine($"[idioms] field keyword: \"{profile.Name}\"");
    }

    private static void PrimaryConstructors()
    {
        // Old: a class with a constructor that assigns two fields.
        var point = new Point(3, 4);
        Console.WriteLine($"[idioms] primary constructor: ({point.X}, {point.Y})");
    }

    private static void NullConditionalAssignment()
    {
        // Old: if (purchase is not null) { purchase.Value = 42; }
        Purchase? purchase = new();
        purchase?.Value = 42;
        Console.WriteLine($"[idioms] ?. assignment: {purchase?.Value}");
    }

    private static void PatternMatching()
    {
        // Old: if/else if/else with `is` checks and casts.
        object value = 42;
        var description = value switch
        {
            int number => $"an int ({number})",
            string text => $"a string (\"{text}\")",
            _ => "another type",
        };
        Console.WriteLine($"[idioms] switch expression: {description}");
    }

    private static void ExtensionMembers()
    {
        // Old: a static class with a `this int number` extension method.
        var number = 4;
        Console.WriteLine($"[idioms] extension property: {number}.IsEven = {number.IsEven}");
    }
}

public class Profile
{
    public required string Name
    {
        get;
        set => field = value.Trim();
    }
}

public class Point(int x, int y)
{
    public int X { get; } = x;

    public int Y { get; } = y;
}

public class Purchase
{
    public int Value { get; set; }
}

public static class NumberExtensions
{
    extension(int number)
    {
        public bool IsEven => number % 2 == 0;
    }
}
