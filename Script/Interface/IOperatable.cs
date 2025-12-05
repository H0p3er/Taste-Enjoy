public interface IOperatable<in Target, out Result> :
    IAdditive<Target, Result>,
    IMultiplicative<Target,Result>
{

}



/// <summary>
/// 
/// </summary>
/// <typeparam name="Target"></typeparam>
/// <typeparam name="Result">result Type</typeparam>
public interface IAdditive<in Target, out Result> : 
    IAddable<Target,Result>, 
    ISubtractable<Target,Result>
{
   
}

public interface IMultiplicative<in Target, out Result> :
    IMultipliable<Target, Result>,
    IDivisible<Target, Result>
{

}

public interface IAddable<in Target, out Result>
{
    /// <summary>
    /// Implement to use Result as the sum of base object and Target Object
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public Result Add(Target target);
}

public interface ISubtractable<in Target,out Result>
{
    public Result Subtract(Target target);
}

public interface IMultipliable<in Target, out Result>
{
    public Result Multiply(Target target);
}

public interface IDivisible<in Target, out Result>
{
    public Result Divide(Target target);
}

public interface IAdditive<in Target> :
    IAddable<Target>,
    ISubtractable<Target>
{

}

public interface IMultiplicative<in Target> :
    IMultipliable<Target>,
    IDivisible<Target>
{

}

public interface IAddable<in Target>
{
    public void Add(Target target);
}

public interface ISubtractable<in Target>
{
    public void Subtract(Target target);
}

public interface IMultipliable<in Target>
{
    public void Multiply(Target target);
}

public interface IDivisible<in Target>
{
    public void Divide(Target target);
}


public interface ICloneable<A> {
    A Clone();
}