
using UnityEngine;

public class OrderButton : ButtonBehavior
{
    Dialogue dialogue { get; set; }

    [SerializeField] TasteViewer tasteViewer;

    [SerializeField] Dish dish;

    private void Awake()
    {

        gameObject.layer = LayerMask.NameToLayer("Interactable");
    }

    public override void IsPress()
    {
        base.IsPress();
/*
        tasteViewer.GetFlavor(dish);*/
    }

    public override InteractUIData AcceptUI(GameObject gameObject)
    {
        return new InteractUIData("Ấn nút");
    }

}