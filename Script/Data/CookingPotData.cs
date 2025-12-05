using Unity.Collections;

public struct CookingPotData : 
    ICloneable<CookingPotData>, 
    INativeData
{
    public readonly IdentifyData identifyData;

    public CapacityData capacity;

    public VolumeData volume;

    public IngredientListData ingredients;

    public readonly PickableData inventorySlotCost;

    public readonly Allocator allocator;

    public CookingPotData(
        IdentifyData identifyData, 
        CapacityData capacity,
        IngredientListData ingredients,
        PickableData inventorySlotCost,
        Allocator allocator)
    {
        this.identifyData = identifyData;
        this.capacity = capacity;
        this.inventorySlotCost = inventorySlotCost;
        this.ingredients = new (ingredients, allocator); 
        this.allocator = allocator;
        volume = ingredients.Volume;
    }


    public CookingPotData Clone() => new()
    {
        capacity = this.capacity,
        ingredients = new IngredientListData(this.ingredients, Allocator.Temp),
    };

    public readonly bool IsFull => volume.value <= capacity.value;

    public readonly bool IsEmpty => volume.value <= 0;

    public bool IsCreated => ingredients.IsCreated;

    public void Dispose()
    {
        ingredients.Dispose();
    }
}
