#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;

public static partial class ProjectSetupTool
{
    private static Canvas CreateCanvas(string name, Scene scene)
    {
        GameObject root = CreateUiObject(name, null);
        SceneManager.MoveGameObjectToScene(root, scene);
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1
            | AdditionalCanvasShaderChannels.Normal
            | AdditionalCanvasShaderChannels.Tangent;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        root.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static void EnsureEventSystem(Scene scene)
    {
        if (CountInScene<EventSystem>(scene) > 0) return;
        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        SceneManager.MoveGameObjectToScene(eventSystem, scene);
    }

    private static ScrollRect CreateScrollView(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        root.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.15f);
        ScrollRect scroll = root.AddComponent<ScrollRect>();
        SetRect(root.GetComponent<RectTransform>(), anchorMin, anchorMax, position, size);

        GameObject viewport = CreateUiObject("Viewport", root.transform);
        Image viewportImage = viewport.AddComponent<Image>();
        viewportImage.color = Color.clear;
        viewport.AddComponent<RectMask2D>();
        SetStretch(viewport.GetComponent<RectTransform>(), Vector2.zero);

        GameObject content = CreateUiObject("Content", viewport.transform);
        RectTransform contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(15, 15, 15, 15);
        layout.spacing = 12f;
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = contentRect;
        scroll.horizontal = false;
        return scroll;
    }

    private static GameObject CreateLoadConfirmPanel(Transform parent, out Button confirm, out Button cancel)
    {
        GameObject panel = CreateUiObject("LoadConfirmPanel", parent);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.78f);
        SetStretch(panel.GetComponent<RectTransform>(), Vector2.zero);
        GameObject box = CreateUiObject("ConfirmBox", panel.transform);
        box.AddComponent<Image>().color = GameTheme.Background;
        SetRect(box.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 260f));
        UiCornerStyle.Apply(box, UiCornerStyle.PanelRadius);
        CreateText(box.transform, "Message", "현재 세션 진행 상황을 저장 코드로 교체할까요?", 24, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 45f), new Vector2(500f, 90f));
        confirm = CreateButton(box.transform, "ConfirmLoadButton", "불러오기", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-120f, 40f), new Vector2(180f, 45f));
        cancel = CreateButton(box.transform, "CancelLoadButton", "취소", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(120f, 40f), new Vector2(180f, 45f));
        return panel;
    }

    private static GameObject CreateGiveUpConfirmPanel(Transform parent, out Button confirm, out Button cancel)
    {
        GameObject panel = CreateUiObject("GiveUpConfirmPanel", parent);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.78f);
        SetStretch(panel.GetComponent<RectTransform>(), Vector2.zero);
        GameObject box = CreateUiObject("ConfirmBox", panel.transform);
        box.AddComponent<Image>().color = GameTheme.Background;
        SetRect(box.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 250f));
        UiCornerStyle.Apply(box, UiCornerStyle.PanelRadius);
        CreateText(box.transform, "Message", "스테이지를 포기할까요?\n보상과 기록은 지급되지 않습니다.", 24, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(480f, 100f));
        confirm = CreateButton(box.transform, "ConfirmGiveUpButton", "포기하기", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-115f, 40f), new Vector2(180f, 45f));
        cancel = CreateButton(box.transform, "CancelGiveUpButton", "계속하기", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(115f, 40f), new Vector2(180f, 45f));
        return panel;
    }

    private static TMP_InputField CreateInput(Transform parent, string name, bool readOnly, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        root.AddComponent<Image>().color = Color.white;
        TMP_InputField input = root.AddComponent<TMP_InputField>();
        input.lineType = TMP_InputField.LineType.MultiLineNewline;
        input.readOnly = readOnly;
        SetRect(root.GetComponent<RectTransform>(), anchorMin, anchorMax, position, size);
        UiCornerStyle.Apply(root, UiCornerStyle.ControlRadius);

        GameObject textArea = CreateUiObject("Text Area", root.transform);
        SetStretch(textArea.GetComponent<RectTransform>(), new Vector2(10f, 8f));
        TMP_Text text = CreateText(textArea.transform, "Text", string.Empty, 16, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        SetStretch(text.rectTransform, new Vector2(2f, 2f));
        text.alignment = TextAlignmentOptions.TopLeft;
        TMP_Text placeholder = CreateText(textArea.transform, "Placeholder", readOnly ? "저장 코드가 여기에 표시됩니다" : "저장 코드를 붙여넣으세요", 16, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        SetStretch(placeholder.rectTransform, new Vector2(2f, 2f));
        placeholder.color = Color.gray;
        input.textViewport = textArea.GetComponent<RectTransform>();
        input.textComponent = text;
        input.placeholder = placeholder;
        return input;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        Image image = root.AddComponent<Image>();
        image.color = GameTheme.Primary;
        Button button = root.AddComponent<Button>();
        button.targetGraphic = image;
        SetRect(root.GetComponent<RectTransform>(), anchorMin, anchorMax, position, size);
        UiCornerStyle.Apply(root, UiCornerStyle.ControlRadius);
        TMP_Text text = CreateText(root.transform, "Text", label, 18, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        text.alignment = TextAlignmentOptions.Center;
        SetStretch(text.rectTransform, Vector2.zero);
        return button;
    }

    private static Image CreateImage(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        Image image = root.AddComponent<Image>();
        SetRect(root.GetComponent<RectTransform>(), anchorMin, anchorMax, position, size);
        return image;
    }

    private static TMP_Text CreateText(Transform parent, string name, string value, float fontSize, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        GameObject root = CreateUiObject(name, parent);
        TextMeshProUGUI text = root.AddComponent<TextMeshProUGUI>();
        text.font = KoreanTmpFontPolicyTool.RequiredFont;
        text.fontSharedMaterial = text.font.material;
        text.text = value;
        text.fontSize = fontSize;
        text.color = GameTheme.Primary;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode = TextWrappingModes.Normal;
        SetRect(text.rectTransform, anchorMin, anchorMax, position, size);
        return text;
    }

    private static GameObject CreateUiObject(string name, Transform parent)
    {
        GameObject root = new GameObject(name, typeof(RectTransform));
        if (parent != null) root.transform.SetParent(parent, false);
        return root;
    }

    private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void SetStretch(RectTransform rect, Vector2 offset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = offset;
        rect.offsetMax = -offset;
    }

}
#endif
