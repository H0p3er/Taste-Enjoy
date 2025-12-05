using DG.Tweening;
using UnityEngine;

public class GameOverScreen : UINavigator
{
    [SerializeField] CanvasGroup _gameOverCanvas;
    [SerializeField] GameManager _gameManager;
    [SerializeField] float _changeSceneTime = 20f;
    [SerializeField] TextTyper textTyper;
    private void Awake()
    {
        _gameOverCanvas = gameObject.GetOrAddComponent<CanvasGroup>();
        _changeSceneTime = 20f;
    }

 
    public override void OnActive()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        FadeInCanvas(_gameOverCanvas);

        textTyper.StartTyping();


        DOVirtual.DelayedCall(_changeSceneTime, () => {
            _gameManager.Menu();
        }).SetUpdate(true);
    }

}
