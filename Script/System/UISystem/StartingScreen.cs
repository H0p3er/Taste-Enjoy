using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameplayScreen : UINavigator
{
    [SerializeField] CanvasGroup _startingCanvas;

    private void Awake()
    {
        if (_startingCanvas  == null)
            _startingCanvas = gameObject.GetOrAddComponent<CanvasGroup>();
    }


    private void Start()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_startingCanvas.DOFade(FADE_IN_VALUE, _fadeInDuration))
            .AppendInterval(1f)
            .Append(_startingCanvas.DOFade(FADE_OUT_VALUE, _fadeOutDuration));

        DOTween.Kill(sequence);
    }

}
