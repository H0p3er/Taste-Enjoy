
using System;
using UnityEngine;

[Serializable]
public class TextureData
{
    public enum TextureType
    {
        Juicy, // Mọng nước
        Dry, // Khô
        Tough, // Dai
        Tender, // Mềm
    }


    [SerializeField] public float TexureValue;

    public TextureType GetTextureType()
    {
        if (TexureValue == 0)
        {
            return TextureType.Dry;
        }

        return TextureType.Tough;

    }
}
