using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AccountPanelUI : MonoBehaviour
{
    public const string SectionName = "AccountSection";

    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Toggle rememberLoginToggle;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button logoutButton;
    [SerializeField] private TMP_Text signedInText;
    [SerializeField] private TMP_Text statusText;

    private void Start()
    {
        EnsureBuilt();
        if (CloudSaveService.Instance != null)
            CloudSaveService.Instance.OnStatusChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (CloudSaveService.Instance != null)
            CloudSaveService.Instance.OnStatusChanged -= Refresh;
    }

    public void OnLoginClicked()
    {
        AudioManager.Instance?.PlayClickSound();
        if (CloudSaveService.Instance == null) return;
        string email = emailInput != null ? emailInput.text : string.Empty;
        string password = passwordInput != null ? passwordInput.text : string.Empty;
        bool rememberLogin = rememberLoginToggle != null && rememberLoginToggle.isOn;
        CloudSaveService.Instance.StartCoroutine(CloudSaveService.Instance.Login(email, password, rememberLogin));
    }

    public void OnLogoutClicked()
    {
        AudioManager.Instance?.PlayClickSound();
        if (CloudSaveService.Instance == null) return;
        CloudSaveService.Instance.StartCoroutine(CloudSaveService.Instance.Logout());
    }

    public void EnsureBuilt()
    {
        Transform section = transform.Find(SectionName);
        if (section == null)
            section = BuildSection().transform;

        if (emailInput == null) emailInput = FindInput(section, "AccountEmailInput");
        if (passwordInput == null) passwordInput = FindInput(section, "AccountPasswordInput");
        if (rememberLoginToggle == null) rememberLoginToggle = FindToggle(section, "AccountRememberLoginToggle");
        if (rememberLoginToggle == null) rememberLoginToggle = CreateRememberToggle(section, ResolveFont());
        if (loginButton == null) loginButton = FindButton(section, "AccountLoginButton");
        if (logoutButton == null) logoutButton = FindButton(section, "AccountLogoutButton");
        if (signedInText == null) signedInText = FindText(section, "AccountSignedInText");
        if (statusText == null) statusText = FindText(section, "AccountStatusText");

        Bind(loginButton, OnLoginClicked);
        Bind(logoutButton, OnLogoutClicked);
    }

    private GameObject BuildSection()
    {
        TMP_FontAsset font = ResolveFont();
        GameObject section = new GameObject(SectionName, typeof(RectTransform), typeof(Image));
        section.transform.SetParent(transform, false);
        Image background = section.GetComponent<Image>();
        background.color = new Color(GameTheme.Background.r, GameTheme.Background.g, GameTheme.Background.b, 0.94f);
        RectTransform rect = section.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(16f, 0f);
        rect.sizeDelta = new Vector2(400f, 390f);
        UiCornerStyle.Apply(section, UiCornerStyle.PanelRadius);

        CreateLabel(section.transform, "AccountTitle", "계정", 22, new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(360f, 28f), font);
        emailInput = CreateLineInput(section.transform, "AccountEmailInput", "이메일", false, new Vector2(0f, -70f), font);
        passwordInput = CreateLineInput(section.transform, "AccountPasswordInput", "비밀번호", true, new Vector2(0f, -125f), font);
        rememberLoginToggle = CreateRememberToggle(section.transform, font);
        loginButton = CreateButton(section.transform, "AccountLoginButton", "로그인", new Vector2(-80f, 90f), font);
        logoutButton = CreateButton(section.transform, "AccountLogoutButton", "로그아웃", new Vector2(80f, 90f), font);
        signedInText = CreateLabel(section.transform, "AccountSignedInText", "로그인하지 않음", 16, new Vector2(0.5f, 0f), new Vector2(0f, 48f), new Vector2(360f, 28f), font);
        signedInText.alignment = TextAlignmentOptions.Center;
        statusText = CreateLabel(section.transform, "AccountStatusText", string.Empty, 14, new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(360f, 32f), font);
        statusText.alignment = TextAlignmentOptions.Center;
        return section;
    }

    private void Refresh()
    {
        CloudSaveService cloud = CloudSaveService.Instance;
        bool loggedIn = cloud != null && cloud.IsLoggedIn;
        if (signedInText != null)
        {
            signedInText.text = loggedIn
                ? "로그인됨: " + cloud.SignedInEmail
                : "로그인하지 않음 (게스트)";
        }

        if (statusText != null && cloud != null)
            statusText.text = cloud.StatusMessage ?? string.Empty;

        if (loginButton != null) loginButton.interactable = !loggedIn;
        if (logoutButton != null) logoutButton.interactable = loggedIn;
        if (emailInput != null) emailInput.interactable = !loggedIn;
        if (passwordInput != null) passwordInput.interactable = !loggedIn;
        if (rememberLoginToggle != null)
        {
            rememberLoginToggle.interactable = !loggedIn;
            rememberLoginToggle.isOn = loggedIn && cloud != null && cloud.RememberLogin;
        }
    }

    private TMP_FontAsset ResolveFont()
    {
        TMP_InputField existing = GetComponentInChildren<TMP_InputField>(true);
        if (existing != null && existing.textComponent != null && existing.textComponent.font != null)
            return existing.textComponent.font;

        TMP_Text text = GetComponentInChildren<TMP_Text>(true);
        return text != null ? text.font : null;
    }

    private static TMP_Text CreateLabel(
        Transform parent,
        string name,
        string value,
        float fontSize,
        Vector2 anchor,
        Vector2 position,
        Vector2 size,
        TMP_FontAsset font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        text.font = font;
        if (font != null) text.fontSharedMaterial = font.material;
        text.text = value;
        text.fontSize = fontSize;
        text.color = GameTheme.Primary;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        RectTransform rect = text.rectTransform;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return text;
    }

    private static TMP_InputField CreateLineInput(Transform parent, string name, string placeholder, bool password, Vector2 position, TMP_FontAsset font)
    {
        GameObject root = new GameObject(name, typeof(RectTransform), typeof(Image));
        root.transform.SetParent(parent, false);
        root.GetComponent<Image>().color = Color.white;
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(360f, 42f);
        UiCornerStyle.Apply(root, UiCornerStyle.ControlRadius);

        GameObject area = new GameObject("Text Area", typeof(RectTransform));
        area.transform.SetParent(root.transform, false);
        RectTransform areaRect = area.GetComponent<RectTransform>();
        areaRect.anchorMin = Vector2.zero;
        areaRect.anchorMax = Vector2.one;
        areaRect.offsetMin = new Vector2(8f, 4f);
        areaRect.offsetMax = new Vector2(-8f, -4f);

        TextMeshProUGUI value = CreateRawText(area.transform, "Text", string.Empty, font);
        TextMeshProUGUI hint = CreateRawText(area.transform, "Placeholder", placeholder, font);
        hint.color = Color.gray;
        hint.fontStyle = FontStyles.Italic;

        TMP_InputField input = root.AddComponent<TMP_InputField>();
        input.textViewport = areaRect;
        input.textComponent = value;
        input.placeholder = hint;
        input.lineType = TMP_InputField.LineType.SingleLine;
        input.contentType = password ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.EmailAddress;
        return input;
    }

    private static TextMeshProUGUI CreateRawText(Transform parent, string name, string value, TMP_FontAsset font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        text.font = font;
        if (font != null) text.fontSharedMaterial = font.material;
        text.text = value;
        text.fontSize = 16;
        text.color = GameTheme.Primary;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        RectTransform rect = text.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return text;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 position, TMP_FontAsset font)
    {
        GameObject root = new GameObject(name, typeof(RectTransform), typeof(Image));
        root.transform.SetParent(parent, false);
        Image image = root.GetComponent<Image>();
        image.color = GameTheme.Primary;
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(140f, 40f);
        UiCornerStyle.Apply(root, UiCornerStyle.ControlRadius);
        Button button = root.AddComponent<Button>();
        button.targetGraphic = image;
        TMP_Text text = CreateLabel(root.transform, "Text", label, 18, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, font);
        text.alignment = TextAlignmentOptions.Center;
        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        return button;
    }

    private static Toggle CreateRememberToggle(Transform parent, TMP_FontAsset font)
    {
        GameObject root = new GameObject("AccountRememberLoginToggle", typeof(RectTransform));
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(-90f, -168f);
        rect.sizeDelta = new Vector2(180f, 30f);

        GameObject backgroundObject = new GameObject("Background", typeof(RectTransform), typeof(Image));
        backgroundObject.transform.SetParent(root.transform, false);
        RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
        backgroundRect.anchorMin = new Vector2(0f, 0.5f);
        backgroundRect.anchorMax = new Vector2(0f, 0.5f);
        backgroundRect.anchoredPosition = new Vector2(12f, 0f);
        backgroundRect.sizeDelta = new Vector2(22f, 22f);
        Image backgroundImage = backgroundObject.GetComponent<Image>();
        backgroundImage.color = GameTheme.Secondary;

        GameObject checkObject = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
        checkObject.transform.SetParent(backgroundObject.transform, false);
        RectTransform checkRect = checkObject.GetComponent<RectTransform>();
        checkRect.anchorMin = Vector2.zero;
        checkRect.anchorMax = Vector2.one;
        checkRect.offsetMin = new Vector2(4f, 4f);
        checkRect.offsetMax = new Vector2(-4f, -4f);
        Image checkImage = checkObject.GetComponent<Image>();
        checkImage.color = GameTheme.Primary;

        TMP_Text label = CreateLabel(root.transform, "Label", "로그인 유지", 15, new Vector2(0f, 0.5f), new Vector2(32f, 0f), new Vector2(140f, 28f), font);
        label.alignment = TextAlignmentOptions.MidlineLeft;

        Toggle toggle = root.AddComponent<Toggle>();
        toggle.targetGraphic = backgroundImage;
        toggle.graphic = checkImage;
        toggle.isOn = false;
        return toggle;
    }

    private static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveListener(action);
        button.onClick.AddListener(action);
    }

    private static TMP_InputField FindInput(Transform root, string name)
    {
        Transform child = root.Find(name);
        return child != null ? child.GetComponent<TMP_InputField>() : null;
    }

    private static Button FindButton(Transform root, string name)
    {
        Transform child = root.Find(name);
        return child != null ? child.GetComponent<Button>() : null;
    }

    private static Toggle FindToggle(Transform root, string name)
    {
        Transform child = root.Find(name);
        return child != null ? child.GetComponent<Toggle>() : null;
    }

    private static TMP_Text FindText(Transform root, string name)
    {
        Transform child = root.Find(name);
        return child != null ? child.GetComponent<TMP_Text>() : null;
    }
}
