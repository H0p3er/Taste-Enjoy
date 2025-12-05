using DG.Tweening;
using UnityEngine;

public class LoadingScreen : UINavigator
{
    [SerializeField] CanvasGroup _loadingCanvas;
    [SerializeField] GameManager _gameManager;


    private void Awake()
    {
        if (_loadingCanvas == null)
            _loadingCanvas = gameObject.GetOrAddComponent<CanvasGroup>();
    }

    public override void OnActive()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(FadeInCanvas(_loadingCanvas)).
            AppendInterval(0.1f).
            OnComplete(() => {
                sequence.Kill();
                _gameManager.Play();
            }
        );
    }

}