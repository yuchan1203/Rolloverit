using UnityEngine;
public class ClearSceneUI : MonoBehaviour
{
    public void OnMainMenuButtonClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        if (GameManager.Instance != null) GameManager.Instance.MainMenuButtonClick();
    }
}