using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SkinShopUI : MonoBehaviour
{
    [SerializeField] private SkinCardUI skinCardPrefab;
    [SerializeField] private Transform skinCardContainer;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text feedbackText;

    private readonly List<SkinCardUI> cards = new List<SkinCardUI>();

    public void Configure(SkinCardUI cardPrefab, Transform cardContainer, TMP_Text gold, TMP_Text feedback)
    {
        skinCardPrefab = cardPrefab;
        skinCardContainer = cardContainer;
        goldText = gold;
        feedbackText = feedback;
    }

    private void Start()
    {
        BuildCards();
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.OnDataChanged += RefreshUI;
        RefreshUI();
    }

    private void OnDestroy()
    {
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.OnDataChanged -= RefreshUI;
    }

    public void OnSkinCardClicked(SkinData skin)
    {
        if (PlayerDataManager.Instance == null || skin == null) return;
        AudioManager.Instance?.PlayClickSound();

        if (PlayerDataManager.Instance.IsSkinOwned(skin.skinId))
        {
            PlayerDataManager.Instance.SelectSkin(skin.skinId);
            SetFeedback($"{skin.displayName} 장착");
        }
        else if (PlayerDataManager.Instance.TryBuySkin(skin))
        {
            PlayerDataManager.Instance.SelectSkin(skin.skinId);
            SetFeedback($"{skin.displayName} 구매 및 장착 완료");
        }
        else
        {
            SetFeedback("골드가 부족하거나 스킨 데이터가 올바르지 않습니다.");
        }

        RefreshUI();
    }

    public void OnMainMenuButtonClicked()
    {
        AudioManager.Instance?.PlayClickSound();
        SceneManager.LoadScene(GameSceneNames.Main);
    }

    public void RefreshUI()
    {
        if (PlayerDataManager.Instance == null) return;
        if (goldText != null) goldText.text = $"보유 골드 {PlayerDataManager.Instance.Data.gold} G";

        foreach (SkinCardUI card in cards)
        {
            if (card != null) card.Refresh(PlayerDataManager.Instance);
        }
    }

    private void BuildCards()
    {
        if (skinCardPrefab == null || skinCardContainer == null)
        {
            Debug.LogError("[SkinShopUI] Skin Card Prefab과 Container를 연결하세요.");
            return;
        }

        foreach (Transform child in skinCardContainer) Destroy(child.gameObject);
        cards.Clear();

        SkinData[] all = Resources.LoadAll<SkinData>("Skins");
        Array.Sort(all, CompareSkins);
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (SkinData skin in all)
        {
            if (skin == null || string.IsNullOrWhiteSpace(skin.skinId))
            {
                Debug.LogError("[SkinShopUI] 비어 있는 skinId를 가진 SkinData가 있습니다.");
                continue;
            }
            if (!ids.Add(skin.skinId))
            {
                Debug.LogError($"[SkinShopUI] 중복 skinId: {skin.skinId}");
                continue;
            }

            SkinCardUI card = Instantiate(skinCardPrefab, skinCardContainer);
            card.gameObject.name = $"SkinCard_{skin.skinId}";
            card.Bind(skin, this);
            cards.Add(card);
        }
    }

    private void SetFeedback(string message)
    {
        if (feedbackText != null) feedbackText.text = message;
    }

    private static int CompareSkins(SkinData left, SkinData right)
    {
        if (left == right) return 0;
        if (left == null) return 1;
        if (right == null) return -1;
        int byOrder = left.sortOrder.CompareTo(right.sortOrder);
        return byOrder != 0 ? byOrder : string.CompareOrdinal(left.skinId, right.skinId);
    }
}
