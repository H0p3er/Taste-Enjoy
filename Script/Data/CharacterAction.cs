
using System;
using Unity.Collections;

public struct InteractAnimationData
{

    public enum State
    {
        Start,
        Running,
        End,
    }

    public readonly InteractAction type;
    public State state;

    public InteractAnimationData(InteractAction type, State state){
        this.type = type;
        this.state = state;
    }

}


public readonly struct InteractUIData
{
    public readonly FixedString512Bytes info;

    public InteractUIData(string infor)
    {
        this.info = new FixedString512Bytes(infor);
    }
}

public enum InteractAction
{
    Default,
    Idle,
    HoldingObject,
    PickUpFromGround,
    PressButton,
    Pickup,
    Pouring,
    OpenDoor,
    OpenRefrigerator,
    Drop,
    Place,
    Trash,
    GetWater,
    PouringDish
}