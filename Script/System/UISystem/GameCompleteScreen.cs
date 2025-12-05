using DG.Tweening;
using UnityEngine;

public class GameCompleteScreen : UINavigator
{
    [SerializeField] CanvasGroup _gameCompleteCanvas;
    [SerializeField] HUDScreen _hudScreen;
    [SerializeField] GameManager _gameManager;
    [SerializeField] GameScene _nextLevel;
    [SerializeField] TextTyper _textTyper;
    [SerializeField] float _changeSceneTime = 10f;
    private void Awake()
    {
        if (_gameCompleteCanvas == null) 
            _gameCompleteCanvas = gameObject.GetOrAddComponent<CanvasGroup>();
        _changeSceneTime = 10f;
    }


    public override void OnActive()
    {


        Sequence waitLoadingScene = DOTween.Sequence();

        waitLoadingScene
            .Append(FadeInCanvas(_gameCompleteCanvas))
            .AppendCallback(() =>
            {
                _textTyper.StartTyping();
            })
            .AppendInterval(_changeSceneTime)
            .OnComplete(() =>
                {
                    DOTween.Kill(waitLoadingScene);
                    _gameManager.NextLevel(_nextLevel);
                }         
            );
    }
}