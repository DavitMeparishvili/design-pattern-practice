namespace MyApp.Decorator;

public class Milk(Beverage inner) : CondimentDecorator(inner)
{
    public override string Description => $"{nameof(Milk)} {Inner.Description}";

    public override decimal Cost() => Inner.Size switch
    {
        CoffeeSize.Tall => Inner.Cost() + 0.10m,
        CoffeeSize.Grande => Inner.Cost() + 0.15m,
        CoffeeSize.Venti => Inner.Cost() + 0.20m,
        _ => Inner.Cost()
    };
}

public class Mocha(Beverage inner) : CondimentDecorator(inner)
{
    public override string Description => $"{nameof(Mocha)} {Inner.Description}";

    public override decimal Cost() => Inner.Size switch
    {
        CoffeeSize.Tall => Inner.Cost() + 0.20m,
        CoffeeSize.Grande => Inner.Cost() + 0.25m,
        CoffeeSize.Venti => Inner.Cost() + 0.30m,
        _ => Inner.Cost()
    };
}

public class Soy(Beverage inner) : CondimentDecorator(inner)
{
    public override string Description => $"{nameof(Soy)} {Inner.Description}";

    public override decimal Cost() => Inner.Size switch
    {
        CoffeeSize.Tall => Inner.Cost() + 0.15m,
        CoffeeSize.Grande => Inner.Cost() + 0.20m,
        CoffeeSize.Venti => Inner.Cost() + 0.25m,
        _ => Inner.Cost()
    };
}

public class Whip(Beverage inner) : CondimentDecorator(inner)
{
    public override string Description => $"{nameof(Whip)} {Inner.Description}";

    public override decimal Cost() => Inner.Size switch
    {
        CoffeeSize.Tall => Inner.Cost() + 0.10m,
        CoffeeSize.Grande => Inner.Cost() + 0.15m,
        CoffeeSize.Venti => Inner.Cost() + 0.20m,
        _ => Inner.Cost()
    };
}
