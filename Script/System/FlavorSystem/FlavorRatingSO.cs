
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#if UNITY_EDITOR
[CreateAssetMenu(fileName = "New Flavor Score", menuName = "ScriptableObjects/FlavorSystem/FlavorManager")]
#endif

public class FlavorRatingSO : ScriptableObject
{

    public UnityAction<FlavorRating> Score = delegate { };

    [SerializeField] FlavorBuilder _flavorBuilder = new ();
    [SerializeField] float _maxTaste = 1;
    [SerializeField] List<FlavorView> _idealFlavor;
    private void Awake()
    {
        _idealFlavor = new();


        // Mẫu 1: 5Sweet & 1Bitter
        _flavorBuilder
            .AddTaste(new(BasicTaste.Sweet.ToString(), 0.5f))
            .AddTaste(new(BasicTaste.Bitter.ToString(), 0.1f));

        _idealFlavor.Add(_flavorBuilder.Build());
        _flavorBuilder.Reset();


        // Mẫu 2: 5Sweet & 3Sour
        _flavorBuilder
       .AddTaste(new(BasicTaste.Sweet.ToString(), 0.5f))
       .AddTaste(new(BasicTaste.Sour.ToString(), 0.3f));

        _idealFlavor.Add(_flavorBuilder.Build());
        _flavorBuilder.Reset();


        // Mẫu 3: 1Sour & 1Salty & 3Umami
        _flavorBuilder.
            AddTaste(new(BasicTaste.Sour.ToString(), 0.1f)).
            AddTaste(new(BasicTaste.Salty.ToString(), 0.1f)).
            AddTaste(new(BasicTaste.Umami.ToString(), 0.3f));
        _idealFlavor.Add(_flavorBuilder.Build());
        _flavorBuilder.Reset();


        // Mẫu 4: 1Salty & 1Bitter & 3Umami
        _flavorBuilder.
            AddTaste(new(BasicTaste.Salty.ToString(), 0.1f)).
            AddTaste(new(BasicTaste.Bitter.ToString(), 0.1f)).
            AddTaste(new(BasicTaste.Umami.ToString(), 0.3f));
        _idealFlavor.Add(_flavorBuilder.Build());
        _flavorBuilder.Reset();

        // Mẫu 5: 1Salty & 3Umami
        _flavorBuilder.
            AddTaste(new(BasicTaste.Salty.ToString(), 0.1f)).
            AddTaste(new(BasicTaste.Umami.ToString(), 0.3f));
        _idealFlavor.Add(_flavorBuilder.Build());
        _flavorBuilder.Reset();

        // Mẫu 7: 1Sweet
        _flavorBuilder.
            AddTaste(new(BasicTaste.Sweet.ToString(), 0.1f));
        _idealFlavor.Add(_flavorBuilder.Build());
        _flavorBuilder.Reset();


        _flavorBuilder.
         AddTaste(new(BasicTaste.Sweet.ToString(), 0.1f)).
         AddTaste(new(BasicTaste.Salty.ToString(), 0.1f));
        _idealFlavor.Add(_flavorBuilder.Build());
        _flavorBuilder.Reset();

    }

    private float TasteFromDistance(float distance, float sigma = 0.3f)
    {
        if (distance < 0 || distance > _maxTaste) return 0;
        return _maxTaste * Mathf.Exp(-Mathf.Pow(distance, 2) / (2 * Mathf.Pow(sigma, 2)));
    }

    public void CaculateTaste(FlavorData currentFlavor)
    {

        float maxDistance = 1f;

        foreach (var ideal in _idealFlavor)
        {
            ideal.TryGetValue(out FlavorData sample);

            float d = EuclideanDistance(currentFlavor, sample);
            if (d < maxDistance) maxDistance = d;

            sample.Dispose();
        }

        Debug.Log("Max Distance: " + maxDistance);

        FlavorRating rating = FlavorRating.Bad;

        if (maxDistance > 0.3f) rating = FlavorRating.Terrible;

        if (maxDistance <= 0.25f) rating = FlavorRating.Bad;

        if (maxDistance <= 0.15f) rating = FlavorRating.Good;

        if (maxDistance <= 0.06f) rating = FlavorRating.Yummy;

        if (maxDistance <= 0.01f) rating = FlavorRating.Perfect;

        Score.Invoke(rating);

    }

    public float EuclideanDistance(FlavorData source, FlavorData target)
    {
        float sum = 0f;

        var currentFlavor = new Dictionary<string, float>(source.taste.Length);
        var targetFlavor = new Dictionary<string, float>(target.taste.Length);

        foreach (var a in source.taste) currentFlavor[a.tasteName.ToString()] = a.value;
        foreach (var a in target.taste) targetFlavor[a.tasteName.ToString()] = a.value;

        var allNames = new HashSet<string>(currentFlavor.Keys);
        allNames.UnionWith(targetFlavor.Keys);

    
        foreach (var name in allNames)
        {
            float val1 = currentFlavor.TryGetValue(name, out var v1) ? v1 : 0f;
            float val2 = targetFlavor.TryGetValue(name, out var v2) ? v2 : 0f;
            sum += Mathf.Pow(val1 - val2, 2f);
        }

        if (allNames.Count == 0) {
            return 1f;
        } else {
            return Mathf.Sqrt(sum / allNames.Count);
        }
        



    }

    public float MahattanDistance(FlavorData source, FlavorData flavor)
    {
        var currentFlavor = new Dictionary<string, float>(source.taste.Length);
        var targetFlavor = new Dictionary<string, float>(flavor.taste.Length);

        foreach (var a in source.taste) currentFlavor[a.tasteName.ToString()] = a.value;
        foreach (var a in flavor.taste) targetFlavor[a.tasteName.ToString()] = a.value;

        var allNames = new HashSet<string>(currentFlavor.Keys);
        allNames.UnionWith(targetFlavor.Keys);

        float distance = 0f;
        foreach (var name in allNames)
        {
            float val1 = currentFlavor.TryGetValue(name, out var v1) ? v1 : 0f;
            float val2 = targetFlavor.TryGetValue(name, out var v2) ? v2 : 0f;
            distance += Mathf.Abs(val1 - val2);
        }

        return distance / allNames.Count;
    }
}


public enum FlavorRating
{
    Terrible,
    Bad,
    Good,
    Yummy,
    Perfect
}

public enum BasicTaste
{
    Sweet,
    Sour,
    Salty,
    Bitter,
    Umami
}
