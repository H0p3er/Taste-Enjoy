using UnityEngine.Events;

public interface ICookable : IData<IngredientCookableData>
{
    public void OnCook(Fire fireLevel);

    public void OnCooking();

    public void OnCooked();
}
