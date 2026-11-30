namespace MyApp.Strategy;

/// <summary>
/// Chapter 1: the Strategy pattern. Mallard, rubber, and decoy ducks share the
/// same <see cref="Duck"/> context but compose different flying and quacking
/// algorithms, which can be swapped per instance at runtime.
/// </summary>
public static class StrategyExample
{
    public static void Run()
    {
        var mallard = new MallardDuck();
        List<Duck> ducks = [mallard, new RubberDuck(), new DecoyDuck()];

        Console.WriteLine("[strategy] the pond:");
        foreach (var duck in ducks)
        {
            Print(duck);
        }

        Console.WriteLine();
        Console.WriteLine("[strategy] the mallard is wounded: swap its FlyBehavior at runtime.");
        mallard.FlyBehavior = new FlyNoWay();
        foreach (var duck in ducks)
        {
            Print(duck);
        }

        Console.WriteLine();
        Console.WriteLine("[strategy] the mallard gets a rocket: swap again, no duck type changed.");
        mallard.FlyBehavior = new FlyWithRocket();
        Print(mallard);
    }

    private static void Print(Duck duck) =>
        Console.WriteLine(
            $"  {duck.Display(),-13} | flies: {duck.PerformFly(),-24} | says: {duck.PerformQuack()}");
}
