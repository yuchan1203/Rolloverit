using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageSelectUI : MonoBehaviour
{
    private class StageSlot
    {
        public int StageNumber;
        public Button Button;
        public TMP_Text Label;
    }

    [Header("동적 생성(권장): 버튼 프리팹 1개와 담을 컨테이너만 지정하면 스테이지 수만큼 자동 생성됨")]
    [SerializeField] private Button stageButtonPrefab;
    [SerializeField] private RectTransform stageButtonContainer;

    [Header("StageCatalog에 등록된 스테이지만 버튼으로 만들지 여부")]
    [SerializeField] private bool hideUndefinedStages = true;

    [Header("컨테이너에 GridLayoutGroup이 없을 때만 쓰는 좌표 수식")]
    [SerializeField, Min(1)] private int columns = 5;
    [SerializeField] private Vector2 cellSize = new Vector2(160f, 160f);
    [SerializeField] private Vector2 spacing = new Vector2(20f, 20f);
    [SerializeField] private Vector2 firstCellPosition = new Vector2(120f, -120f);

    [Header("구 방식 수동 배치(동적 생성을 쓰면 비워두세요)")]
    [SerializeField] private Button[] stageButtons;
    [SerializeField] private TMP_Text[] stageLabels;

    [SerializeField] private StageCatalog catalog;

    private const string CatalogResourcePath = "StageData/StageCatalog";
    private readonly List<StageSlot> slots = new List<StageSlot>();

    private StageCatalog Catalog => catalog != null ? catalog : (catalog = Resources.Load<StageCatalog>(CatalogResourcePath));

    private void Start()
    {
        BuildSlots();
        RefreshUI();
    }

    private void BuildSlots()
    {
        slots.Clear();

        bool canGenerate = stageButtonPrefab != null && stageButtonContainer != null;
        if (canGenerate) BuildSlotsDynamically();
        else BuildSlotsFromInspectorArrays();
    }

    private void BuildSlotsDynamically()
    {
        // 씬을 다시 열었을 때 이전 버튼이 남지 않도록 컨테이너를 비웁니다.
        for (int i = stageButtonContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(stageButtonContainer.GetChild(i).gameObject);
        }

        // GridLayoutGroup 등 레이아웃 컴포넌트가 있으면 배치는 유니티가 처리하므로 좌표를 직접 건드리지 않습니다.
        bool usesLayoutGroup = stageButtonContainer.GetComponent<LayoutGroup>() != null;
        int visibleIndex = 0;

        for (int stageNumber = 1; stageNumber <= StageProgression.TotalStages; stageNumber++)
        {
            if (hideUndefinedStages && (Catalog == null || !Catalog.HasDefinition(stageNumber))) continue;

            Button button = Instantiate(stageButtonPrefab, stageButtonContainer);
            button.gameObject.name = $"Stage_{stageNumber} Button";
            button.gameObject.SetActive(true);

            if (!usesLayoutGroup) PlaceByFormula(button.transform as RectTransform, visibleIndex);

            slots.Add(new StageSlot
            {
                StageNumber = stageNumber,
                Button = button,
                Label = button.GetComponentInChildren<TMP_Text>(true)
            });

            visibleIndex++;
        }
    }

    // 격자 배치 수식: index를 열/행으로 쪼개 좌상단 기준으로 오른쪽·아래로 채웁니다.
    private void PlaceByFormula(RectTransform rect, int index)
    {
        if (rect == null) return;

        int row = index / columns;
        int column = index % columns;

        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = cellSize;
        rect.anchoredPosition = new Vector2(
            firstCellPosition.x + column * (cellSize.x + spacing.x),
            firstCellPosition.y - row * (cellSize.y + spacing.y));
    }

    private void BuildSlotsFromInspectorArrays()
    {
        int count = Mathf.Min(stageButtons != null ? stageButtons.Length : 0, StageProgression.TotalStages);
        for (int i = 0; i < count; i++)
        {
            if (stageButtons[i] == null) continue;

            slots.Add(new StageSlot
            {
                StageNumber = i + 1,
                Button = stageButtons[i],
                Label = (stageLabels != null && i < stageLabels.Length) ? stageLabels[i] : null
            });
        }
    }

    private void OnStageButtonClicked(int stageNumber)
    {
        if (PlayerDataManager.Instance == null || GameManager.Instance == null) return;
        if (!PlayerDataManager.Instance.IsStageUnlocked(stageNumber)) return;

        AudioManager.Instance?.PlayClickSound();
        GameManager.Instance.LoadStage(stageNumber);
    }

    public void RefreshUI()
    {
        if (PlayerDataManager.Instance == null) return;

        foreach (StageSlot slot in slots)
        {
            bool unlocked = PlayerDataManager.Instance.IsStageUnlocked(slot.StageNumber);
            bool definitionExists = Catalog != null && Catalog.HasDefinition(slot.StageNumber);
            bool playable = unlocked && definitionExists;
            int stars = PlayerDataManager.Instance.GetStageStars(slot.StageNumber);

            if (slot.Button != null)
            {
                slot.Button.interactable = playable;

                int stageNumber = slot.StageNumber;
                slot.Button.onClick.RemoveAllListeners();
                slot.Button.onClick.AddListener(() => OnStageButtonClicked(stageNumber));
            }

            if (slot.Label == null) continue;

            if (!definitionExists)
                slot.Label.text = $"{slot.StageNumber}\n(준비 중)";
            else if (!unlocked)
                slot.Label.text = $"{slot.StageNumber}\n(잠김)";
            else
                slot.Label.text = $"{slot.StageNumber}\n{new string('별', stars)}{new string('ㅁ', 3 - stars)}";

            slot.Label.color = playable ? GameTheme.Primary : GameTheme.Secondary;
        }
    }

    public void OnMainMenuButtonClicked()
    {
        AudioManager.Instance?.PlayClickSound();
        GameManager.Instance?.MainMenuButtonClick();
    }
}
