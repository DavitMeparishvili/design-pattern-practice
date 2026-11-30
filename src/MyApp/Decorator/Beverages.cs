namespace MyApp.Decorator;

/// <summary>Concrete component: House Blend coffee.</summary>
public sealed class HouseBlend : Beverage
{
    public override string Description =>
        throw new NotImplementedException("TODO: HouseBlend.Description");

    public override decimal Cost() =>
        throw new NotImplementedException("TODO: HouseBlend.Cost");
}

/// <summary>Concrete component: Dark Roast coffee.</summary>
public sealed class DarkRoast : Beverage
{
    public override string Description =>
        throw new NotImplementedException("TODO: DarkRoast.Description");

    public override decimal Cost() =>
        throw new NotImplementedException("TODO: DarkRoast.Cost");
}

/// <summary>Concrete component: Decaf coffee.</summary>
public sealed class Decaf : Beverage
{
    public override string Description =>
        throw new NotImplementedException("TODO: Decaf.Description");

    public override decimal Cost() =>
        throw new NotImplementedException("TODO: Decaf.Cost");
}

/// <summary>Concrete component: Espresso.</summary>
public sealed class Espresso : Beverage
{
    public override string Description =>
        throw new NotImplementedException("TODO: Espresso.Description");

    public override decimal Cost() =>
        throw new NotImplementedException("TODO: Espresso.Cost");
}
