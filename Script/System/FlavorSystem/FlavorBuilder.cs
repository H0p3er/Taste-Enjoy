using NUnit.Framework;
using System.Collections.Generic;

public class FlavorBuilder : IBuilder<FlavorView>
{
    FlavorView _flavor;

    public FlavorBuilder() => Reset();

    public FlavorView Build() => _flavor;
   
    public void Reset() => _flavor = new ();
    
    public FlavorBuilder AddTaste(TasteView taste)
    {
        _flavor.Add(taste);
        return this;
    }


}