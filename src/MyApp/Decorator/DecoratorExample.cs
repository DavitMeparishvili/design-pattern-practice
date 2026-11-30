namespace MyApp.Decorator;

/// <summary>
/// Chapter 3: the Decorator pattern. Starbuzz Coffee builds a drink by wrapping
/// a beverage in condiment decorators, and every wrapper is itself a beverage.
/// </summary>
public static class DecoratorExample
{
    public static void Run()
    {
        var darkroast = new DarkRoast(CoffeeSize.Venti);
        LogCofee(darkroast);

        var mocha = new Mocha(darkroast);
        LogCofee(mocha);

        var doubleMocha = new Mocha(mocha);
        LogCofee(doubleMocha);

        var productCofee = new Whip(doubleMocha);
        LogCofee(productCofee);
    }

    private static void LogCofee(Beverage beverage)
    {
        Console.WriteLine($"Size : {beverage.Size}, Desc : {beverage.Description}, Cost {beverage.Cost()}");
    }
}

