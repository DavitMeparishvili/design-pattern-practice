namespace MyApp.Strategy;

/// <summary>The flying half of the strategy family.</summary>
public interface IFlyBehavior
{
    string Fly();
}

/// <summary>The quacking half of the strategy family.</summary>
public interface IQuackBehavior
{
    string Quack();
}

public sealed class FlyWithWings : IFlyBehavior
{
    public string Fly() => "flies with wings";
}

public sealed class FlyNoWay : IFlyBehavior
{
    public string Fly() => "cannot fly";
}

public sealed class FlyWithRocket : IFlyBehavior
{
    public string Fly() => "blasts off on a rocket";
}

public sealed class NormalQuack : IQuackBehavior
{
    public string Quack() => "quacks";
}

public sealed class Squeak : IQuackBehavior
{
    public string Quack() => "squeaks";
}

public sealed class MuteQuack : IQuackBehavior
{
    public string Quack() => "stays silent";
}
