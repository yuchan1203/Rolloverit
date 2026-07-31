using UnityEngine;
using UnityEngine.UI;
using TMPro;

// MainMenuController와 동일한 방식(스킨 개수만큼 버튼을 인스펙터에서 수동 연결)으로 동작.
// skins[i] / skinButtons[i] / skinButtonLabels[i]는 서로 같은 인덱스로 짝지어야 함.
public class SkinShopUI : MonoBehaviour
{
    [Header("--- 스킨 목록 (같은 인덱스로 매칭) ---")]
    [SerializeField] private SkinData[] skins;
    [SerializeField] private Button[] skinButtons;
    [SerializeField] private TMP_Text[] skinButtonLabels;

    [Header("--- 공용 UI ---")]
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text feedbackText;

    void Start()
    {
        for (int i = 0; i < skinButtons.Length; i++)
        {
            if (skinButtons[i] == null) continue;
            int index = i; // 람다 클로저 캡처용
            skinButtons[i].onClick.RemoveAllListeners();
            skinButtons[i].onClick.AddListener(() => OnSkinButtonClicked(index));
        }
        RefreshUI();
    }

    private void OnSkinButtonClicked(int index)
    {
        if (PlayerDataManager.Instance == null || index >= skins.Length) return;

        SkinData skin = skins[index];
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();

        if (PlayerDataManager.Instance.IsSkinOwned(skin.skinId))
        {
            PlayerDataManager.Instance.SelectSkin(skin.skinId);
            SetFeedback(skin.displayName + " 장착");
        }
        else if (PlayerDataManager.Instance.TryBuySkin(skin))
        {
            PlayerDataManager.Instance.SelectSkin(skin.skinId);
            SetFeedback(skin.displayName + " 구매 완료");
        }
        else
        {
            SetFeedback("골드가 부족합니다.");
        }

        RefreshUI();
    }

    private void SetFeedback(string message)
    {
        if (feedbackText != null) feedbackText.text = message;
    }

    public void RefreshUI()
    {
        if (PlayerDataManager.Instance == null) return;

        if (goldText != null) goldText.text = PlayerDataManager.Instance.Data.gold.ToString();

        for (int i = 0; i < skins.Length; i++)
        {
            SkinData skin = skins[i];
            if (skin == null) continue;

            bool owned = PlayerDataManager.Instance.IsSkinOwned(skin.skinId);
            bool selected = PlayerDataManager.Instance.Data.selectedSkinId == skin.skinId;

            if (i < skinButtonLabels.Length && skinButtonLabels[i] != null)
            {
                skinButtonLabels[i].text = selected ? skin.displayName + "\n(장착중)"
                    : owned ? skin.displayName + "\n장착하기"
                    : skin.displayName + "\n" + skin.cost + "G";
            }
            if (i < skinButtons.Length && skinButtons[i] != null)
            {
                skinButtons[i].interactable = !selected;
            }
        }
    }
}
