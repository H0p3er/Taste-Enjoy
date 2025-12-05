public interface IEatable : IReadonlyData<FlavorData>
{
    public string Name { get; }
    public bool IsEatable { get; }
    public void OnEat();
}
