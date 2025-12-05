using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class UINavigator : MonoBehaviour {
    /* public abstract string ScreenID { get; }*/

    
    protected const float FADE_IN_VALUE = 1f;
    protected const float FADE_OUT_VALUE = 0f;



    [SerializeField] protected float _fadeInDuration = 1f;
    [SerializeField] protected float _fadeOutDuration = 1f;

    public virtual void OnActive() {
        
    }

    public virtual void OnUnactive() {
       
    }

    protected virtual Tween FadeInCanvas(CanvasGroup canvas)
    {  
        canvas.blocksRaycasts = true;
        canvas.interactable = true;
        return canvas.DOFade(FADE_IN_VALUE, _fadeInDuration);
    }

    protected virtual Tween FadeOutCanvas(CanvasGroup canvas)
    {
        canvas.blocksRaycasts = false;
        canvas.interactable = false;
        return canvas.DOFade(FADE_OUT_VALUE, _fadeOutDuration);
    }

}
