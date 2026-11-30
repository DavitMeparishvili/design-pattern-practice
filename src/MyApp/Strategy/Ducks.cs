namespace MyApp.Strategy;

public sealed class MallardDuck() : Duck(new FlyWithWings(), new NormalQuack())
{
    public override string Display() => "Mallard duck";
}

public sealed class RubberDuck() : Duck(new FlyNoWay(), new Squeak())
{
    public override string Display() => "Rubber duck";
}

public sealed class DecoyDuck() : Duck(new FlyNoWay(), new MuteQuack())
{
    public override string Display() => "Decoy duck";
}
