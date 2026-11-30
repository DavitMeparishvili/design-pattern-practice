namespace MyApp.Decorator;

/// <summary>Concrete component: House Blend coffee.</summary>
public sealed class HouseBlend(CoffeeSize size = CoffeeSize.Tall) : Beverage(size)
{
    public override string Description => $"{nameof(HouseBlend)}";

    public override decimal Cost() => 0.89m;
}

/// <summary>Concrete component: Dark Roast coffee.</summary>
public sealed class DarkRoast(CoffeeSize size = CoffeeSize.Tall) : Beverage(size)
{
    public override string Description => $"{nameof(DarkRoast)}";

    public override decimal Cost() => 0.99m;
}

/// <summary>Concrete component: Decaf coffee.</summary>
public sealed class Decaf(CoffeeSize size = CoffeeSize.Tall) : Beverage(size)
{
    public override string Description => $"{nameof(Decaf)}";

    public override decimal Cost() => 1.05m;
}

/// <summary>Concrete component: Espresso.</summary>
public sealed class Espresso(CoffeeSize size = CoffeeSize.Tall) : Beverage(size)
{
    public override string Description => $"{nameof(Espresso)}";

    public override decimal Cost() => 1.99m;
}
