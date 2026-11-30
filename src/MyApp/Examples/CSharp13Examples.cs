using System.Runtime.CompilerServices;

namespace MyApp.Examples;

/// <summary>C# 13 features, which ship with .NET 9.</summary>
public static class CSharp13Examples
{
    public static void Run()
    {
        ParamsCollections();
        NewLockType();
        EscapeSequence();
        PartialProperties();
        ImplicitIndexAccess();
        RefStructInterfaces();
        OverloadResolutionPriority();
    }

    private static void ParamsCollections()
    {
        Console.WriteLine($"[13] params ReadOnlySpan<int>: Sum(1, 2, 3, 4) = {Sum(1, 2, 3, 4)}");
    }

    private static int Sum(params ReadOnlySpan<int> items)
    {
        var total = 0;
        foreach (var item in items)
        {
            total += item;
        }

        return total;
    }

    private static void NewLockType()
    {
        Lock syncRoot = new();
        lock (syncRoot)
        {
            Console.WriteLine("[13] System.Threading.Lock entered and exited");
        }
    }

    private static void EscapeSequence()
    {
        Console.WriteLine($"[13] \\e escape sequence is U+{(int)'\e':X4}");
    }

    private static void PartialProperties()
    {
        var thing = new PartialThing { Value = -5 };
        Console.WriteLine($"[13] partial property normalizes -5 to {thing.Value}");
    }

    private static void ImplicitIndexAccess()
    {
        var timer = new TimerRemaining { Buffer = { [^1] = 0, [^2] = 1 } };
        Console.WriteLine($"[13] implicit ^ index: buffer[^1]={timer.Buffer[^1]}, buffer[^2]={timer.Buffer[^2]}");
    }

    private static void RefStructInterfaces()
    {
        Console.WriteLine($"[13] ref struct interface without boxing: {Describe<SpanBox>(default)}");
    }

    private static string Describe<T>(T value)
        where T : IBox, allows ref struct => value.Describe();

    private static void OverloadResolutionPriority()
    {
        Console.WriteLine($"[13] overload priority: {Picker.Pick(42)}");
    }
}

public partial class PartialThing
{
    public partial int Value { get; set; }
}

public partial class PartialThing
{
    public partial int Value
    {
        get => field;
        set => field = value < 0 ? -value : value;
    }
}

public class TimerRemaining
{
    public int[] Buffer { get; set; } = new int[10];
}

public interface IBox
{
    string Describe();
}

public ref struct SpanBox : IBox
{
    public string Describe() => "span box";
}

public static class Picker
{
    [OverloadResolutionPriority(1)]
    public static string Pick(int value) => "int overload (priority 1)";

    public static string Pick(object value) => "object overload";
}
