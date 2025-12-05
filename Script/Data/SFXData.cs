using Unity.Collections;

public struct SFXData
{
    public FixedString128Bytes _sfxAddress;

    public SFXData(string value)
    {
        this._sfxAddress = new FixedString128Bytes(value); 
   
    }

}