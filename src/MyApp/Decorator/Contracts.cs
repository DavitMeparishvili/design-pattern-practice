namespace MyApp.Decorator;

/// <summary>Starbuzz drink size; condiment prices depend on it.</summary>
public enum CoffeeSize
{
    Tall,
    Grande,
    Venti,
}

/// <summary>
/// Component: every item on the menu, plain or decorated, is a beverage with a
/// description and a price. <see cref="Size"/> lives on the beverage and must
/// reach every wrapper.
/// </summary>
public abstract class Beverage(CoffeeSize size = CoffeeSize.Tall)
{
    /// <summary>Drink size. Decorators forward this to the wrapped beverage.</summary>
    public virtual CoffeeSize Size { get; set; } = size;

    /// <summary>Menu description, including every wrapper applied so far.</summary>
    public abstract string Description { get; }

    /// <summary>Price in US dollars.</summary>
    public abstract decimal Cost();
}


public abstract class CondimentDecorator(Beverage inner) : Beverage
{
    protected Beverage Inner { get; } = inner;

    public override string Description => $"{Inner.Description} {Size}";
}
