using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum AchievementListFilter
{
    All,
    Unlocked,
    Locked
}

public class AchievementListUI : MonoBehaviour
{
    [SerializeField] private AchievementCardUI achievementCardPrefab;
    [SerializeField] private Transform achievementCardContainer;
    [SerializeField] private TMP_Text feedbackText;

    private readonly List<AchievementCardUI> cards = new List<AchievementCardUI>();
    private AchievementListFilter filter;

    public void Configure(AchievementCardUI cardPrefab, Transform cardContainer, TMP_Text feedback)
    {
        achievementCardPrefab = cardPrefab;
        achievementCardContainer = cardContainer;
        feedbackText = feedback;
    }

    private void Start()
    {
        BuildCards();
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.OnDataChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (PlayerDataManager.Instance != null) PlayerDataManager.Instance.OnDataChanged -= Refresh;
    }

    public void ShowAll() => SetFilter(AchievementListFilter.All);
    public void ShowUnlocked() => SetFilter(AchievementListFilter.Unlocked);
    public void ShowLocked() => SetFilter(AchievementListFilter.Locked);

    public void OnMainMenuButtonClicked()
    {
        AudioManager.Instance?.PlayClickSound();
        SceneManager.LoadScene(GameSceneNames.Main);
    }

    public void Refresh()
    {
        if (PlayerDataManager.Instance == null) return;

        foreach (AchievementCardUI card in cards)
        {
            if (card == null) continue;
            bool unlocked = card.Refresh(PlayerDataManager.Instance);
            bool visible = filter == AchievementListFilter.All
                || (filter == AchievementListFilter.Unlocked && unlocked)
                || (filter == AchievementListFilter.Locked && !unlocked);
            card.gameObject.SetActive(visible);
        }
    }

    private void SetFilter(AchievementListFilter nextFilter)
    {
        filter = nextFilter;
        AudioManager.Instance?.PlayClickSound();
        Refresh();
    }

    private void BuildCards()
    {
        if (achievementCardPrefab == null || achievementCardContainer == null)
        {
            Debug.LogError("[AchievementListUI] Achievement Card Prefab과 Container를 연결하세요.");
            return;
        }

        foreach (Transform child in achievementCardContainer) Destroy(child.gameObject);
        cards.Clear();

        AchievementData[] all = Resources.LoadAll<AchievementData>("Achievements");
        Array.Sort(all, CompareAchievements);
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (AchievementData achievement in all)
        {
            if (achievement == null || string.IsNullOrWhiteSpace(achievement.achievementId))
            {
                Debug.LogError("[AchievementListUI] 비어 있는 achievementId를 가진 데이터가 있습니다.");
                continue;
            }
            if (!ids.Add(achievement.achievementId))
            {
                Debug.LogError($"[AchievementListUI] 중복 achievementId: {achievement.achievementId}");
                continue;
            }

            AchievementCardUI card = Instantiate(achievementCardPrefab, achievementCardContainer);
            card.gameObject.name = $"AchievementCard_{achievement.achievementId}";
            card.Bind(achievement);
            cards.Add(card);
        }

        if (feedbackText != null) feedbackText.text = $"도전과제 {cards.Count}개";
    }

    private static int CompareAchievements(AchievementData left, AchievementData right)
    {
        if (left == right) return 0;
        if (left == null) return 1;
        if (right == null) return -1;
        int byOrder = left.sortOrder.CompareTo(right.sortOrder);
        return byOrder != 0 ? byOrder : string.CompareOrdinal(left.achievementId, right.achievementId);
    }
}
