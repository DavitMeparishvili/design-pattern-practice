namespace MyApp.Strategy;

/// <summary>
/// Context: every duck has-a flying strategy and a quacking strategy,
/// and delegates work to them. It never implements the algorithms itself.
/// </summary>
public abstract class Duck(IFlyBehavior flyBehavior, IQuackBehavior quackBehavior)
{
    public IFlyBehavior FlyBehavior { get; set; } = flyBehavior;

    public IQuackBehavior QuackBehavior { get; set; } = quackBehavior;

    public abstract string Display();

    public string PerformFly() => FlyBehavior.Fly();

    public string PerformQuack() => QuackBehavior.Quack();
}
