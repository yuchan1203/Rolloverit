using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ClearSceneUI : MonoBehaviour
{
    [SerializeField] private TMP_Text stageTitleText;
    [SerializeField] private TMP_Text earnedGoldText;
    [SerializeField] private TMP_Text totalGoldText;
    [SerializeField] private Image[] starImages;
    [SerializeField] private TMP_Text firstClearBonusText;
    [SerializeField] private Button stageSelectButton;

    private void Start()
    {
        if (stageSelectButton != null)
        {
            stageSelectButton.onClick.RemoveAllListeners();
            stageSelectButton.onClick.AddListener(OnStageSelectButtonClicked);
        }
        Refresh();
    }

    public void Configure(TMP_Text title, TMP_Text earned, TMP_Text total, Image[] stars, TMP_Text firstBonus, Button stageSelect)
    {
        stageTitleText = title;
        earnedGoldText = earned;
        totalGoldText = total;
        starImages = stars;
        firstClearBonusText = firstBonus;
        stageSelectButton = stageSelect;
    }

    public void Refresh()
    {
        StageClearResult result = GameManager.Instance != null ? GameManager.Instance.LastStageClearResult : null;
        if (result == null)
        {
            SetText(stageTitleText, "결과 정보가 없습니다");
            SetText(earnedGoldText, "");
            SetText(totalGoldText, "");
            SetText(firstClearBonusText, "");
            SetStars(0);
            return;
        }

        SetText(stageTitleText, $"Stage {result.stageNumber} 클리어!");
        SetText(earnedGoldText, $"+{result.earnedGold} G");
        SetText(totalGoldText, $"보유 골드 {result.totalGold} G");
        SetText(firstClearBonusText, result.isFirstClear
            ? $"최초 클리어 보너스 +{result.firstClearBonus} G"
            : string.Empty);
        SetStars(result.earnedStars);
    }

    public void OnStageSelectButtonClicked()
    {
        AudioManager.Instance?.PlayClickSound();
        if (GameManager.Instance != null) GameManager.Instance.ReturnToStageSelect();
        else SceneManager.LoadScene(GameSceneNames.StageSelect);
    }

    // 기존 Clear 씬 버튼의 영속 연결을 유지하면서 목적지를 Phase 2 흐름으로 변경합니다.
    public void OnMainMenuButtonClicked()
    {
        OnStageSelectButtonClicked();
    }

    private void SetStars(int stars)
    {
        if (starImages == null) return;
        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] == null) continue;
            starImages[i].enabled = true;
            starImages[i].color = i < stars ? GameTheme.Accent : GameTheme.Secondary;
        }
    }

    private static void SetText(TMP_Text target, string value)
    {
        if (target != null) target.text = value;
    }
}
