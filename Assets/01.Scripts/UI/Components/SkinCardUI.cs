using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkinCardUI : MonoBehaviour
{
    [SerializeField] private Image previewImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text priceStateText;
    [SerializeField] private Button actionButton;

    private SkinData skin;
    private SkinShopUI owner;

    public void Configure(Image preview, TMP_Text title, TMP_Text description, TMP_Text priceState, Button action)
    {
        previewImage = preview;
        nameText = title;
        descriptionText = description;
        priceStateText = priceState;
        actionButton = action;
    }

    public void Bind(SkinData skinData, SkinShopUI shop)
    {
        skin = skinData;
        owner = shop;

        if (previewImage != null)
        {
            previewImage.sprite = skin.previewSprite;
            previewImage.color = skin.baseColor;
        }
        if (nameText != null) nameText.text = skin.displayName;
        if (descriptionText != null) descriptionText.text = skin.description;

        if (actionButton != null)
        {
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(() => owner?.OnSkinCardClicked(skin));
        }
    }

    public void Refresh(PlayerDataManager dataManager)
    {
        if (skin == null || dataManager == null) return;

        bool owned = dataManager.IsSkinOwned(skin.skinId);
        bool selected = dataManager.Data.selectedSkinId == skin.skinId;
        if (priceStateText != null)
        {
            priceStateText.text = selected ? "장착 중"
                : owned ? "장착하기"
                : $"{skin.cost} G 구매";
        }
        if (actionButton != null) actionButton.interactable = !selected;
    }
}
