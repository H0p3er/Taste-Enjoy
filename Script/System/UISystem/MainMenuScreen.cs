using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScreen : UINavigator
{
    [SerializeField] CanvasGroup _menuCanvas;

    private void Start()
    {
        FadeInCanvas(_menuCanvas);
    }

}
