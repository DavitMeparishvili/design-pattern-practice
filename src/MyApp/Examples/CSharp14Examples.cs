namespace MyApp.Examples;

/// <summary>C# 14 features, which ship with .NET 10.</summary>
public static class CSharp14Examples
{
    public static void Run()
    {
        FieldKeyword();
        ExtensionMembers();
        NullConditionalAssignment();
        UnboundGenericNameof();
        LambdaModifiers();
        PartialMembers();
        CompoundAssignment();
        SpanConversions();
    }

    private static void FieldKeyword()
    {
        var person = new Person { Name = "  Ada  " };
        Console.WriteLine($"[14] field keyword trims input: \"{person.Name}\"");

        var lazy = new LazyDemo();
        Console.WriteLine($"[14] field keyword lazy init: one instance={ReferenceEquals(lazy.Cache, lazy.Cache)}");
    }

    private static void ExtensionMembers()
    {
        int[] numbers = [1, 2, 3];
        Console.WriteLine($"[14] extension property: IsEmpty={numbers.IsEmpty}");
        Console.WriteLine($"[14] static extension member: Identity has {IEnumerable<int>.Identity.Count()} items");
    }

    private static void NullConditionalAssignment()
    {
        Order? order = null;
        order?.Value = 42;
        Console.WriteLine($"[14] ?. assignment skips a null receiver: order is null={order is null}");

        order = new Order();
        order?.Value = 42;
        Console.WriteLine($"[14] ?. assignment writes when present: Value={order?.Value}");
    }

    private static void UnboundGenericNameof()
    {
        Console.WriteLine($"[14] nameof(List<>) = {nameof(List<>)}");
    }

    private static void LambdaModifiers()
    {
        TryParse<int> parse = (text, out result) => int.TryParse(text, out result);
        var parsed = parse("42", out var value);
        Console.WriteLine($"[14] lambda parameter modifiers: parsed={parsed}, value={value}");
    }

    private static void PartialMembers()
    {
        var widget = new Widget("demo");
        widget.Changed += (_, _) => Console.WriteLine("[14] partial event raised");
        widget.Raise();
        Console.WriteLine($"[14] partial constructor initialized Name={widget.Name}");
    }

    private static void CompoundAssignment()
    {
        var accumulator = new Accumulator(1);
        accumulator += 5;
        accumulator++;
        Console.WriteLine($"[14] user-defined compound assignment and increment: {accumulator.Value}");
    }

    private static void SpanConversions()
    {
        int[] array = [1, 2, 3];
        Span<int> span = array;
        Console.WriteLine($"[14] span inference through ReadOnlySpan<T>: first={First(span)}");
    }

    private static T First<T>(ReadOnlySpan<T> source) => source[0];
}

public class Person
{
    public required string Name
    {
        get;
        set => field = value?.Trim() ?? string.Empty;
    }
}

public class LazyDemo
{
    public LazyBox Cache => field ??= new LazyBox();
}

public class LazyBox
{
}

public class Order
{
    public int Value { get; set; }
}

public delegate bool TryParse<T>(string text, out T result);

public static class EnumerableExtensions
{
    extension<TSource>(IEnumerable<TSource> source)
    {
        public bool IsEmpty => !source.Any();
    }

    extension<TSource>(IEnumerable<TSource>)
    {
        public static IEnumerable<TSource> Identity => [];
    }
}

public partial class Widget
{
    public partial Widget(string name);
    public string Name { get; } = string.Empty;
    public partial event EventHandler? Changed;
}

public partial class Widget
{
    private EventHandler? _changed;

    public partial Widget(string name) => Name = name;

    public partial event EventHandler? Changed
    {
        add => _changed += value;
        remove => _changed -= value;
    }

    public void Raise() => _changed?.Invoke(this, EventArgs.Empty);
}

public class Accumulator(int value)
{
    public int Value { get; private set; } = value;

    public void operator +=(int amount) => Value += amount;

    public void operator ++() => Value++;
}
