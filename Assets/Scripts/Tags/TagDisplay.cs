using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TagDisplay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI label;

    [Tooltip("Optional. Fill image used by the pie menu while an option is held, when this display is the center element. Leave empty on the option items.")]
    [SerializeField] public Image HoldFill;

    private LocalizedKey localizedKey;

    [Header("Pie center appearance")]
    [SerializeField] Image background;
    [SerializeField] Image gradient1;
    [SerializeField] Image gradient2;
    [SerializeField] TMP_Text inputHintLabel;
    [SerializeField] TMP_Text answerLabel;
    
    [Header("Option found appearance")]
    [Tooltip("Rounded card background, shown by default.")]
    [SerializeField] GameObject defaultVisual;
    [Tooltip("Green circle, shown once the option has been found.")]
    [SerializeField] GameObject foundVisual;

    Color backgroundBase = Color.white;
    Color gradient2Base = Color.white;
    bool cached;
    
    TagData answer;
    

    private void Awake()
    {
        EnsureComponents();
    }

    private void Start()
    {
        if (localizedKey != null) localizedKey.UpdateText();
        LocalizationManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        LocalizationManager.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        if (localizedKey != null) localizedKey.UpdateText();

        if (answerLabel != null && answerLabel.gameObject.activeSelf)
        {
            RefreshAnswer();
        }
    }

    private void EnsureComponents()
    {
        if (label == null)
        {
            label = GetComponentInChildren<TextMeshProUGUI>(true);
        }

        if (localizedKey == null)
        {
            localizedKey = GetComponent<LocalizedKey>();
            if (localizedKey == null)
            {
                localizedKey = gameObject.AddComponent<LocalizedKey>();
            }
        }

        if (localizedKey != null && label != null)
        {
            localizedKey.textComponent = label;
        }
    }

    /// <summary>
    /// Sets a single tag data on the display, optionally passing format arguments (e.g. remaining tag count) for {0}, {1}, etc.
    /// </summary>
    public void SetData(TagData data, params object[] formatArgs)
    {
        if (data == null) return;

        EnsureComponents();

        if (localizedKey != null)
        {
            localizedKey.localizationKey = data.localizationKey;
            localizedKey.SetFormatArguments(formatArgs);
        }
    }

    void CacheColors()
    {
        if (cached) return;
        cached = true;
        if (background != null) backgroundBase = background.color;
        if (gradient2 != null) gradient2Base = gradient2.color;
    }

    public void ShowNeutral()
    {
        CacheColors();
        SetActive(gradient1, true);
        SetActive(background, false);
        SetActive(gradient2, false);

        if (label != null) label.gameObject.SetActive(true);
        if (inputHintLabel != null) inputHintLabel.gameObject.SetActive(true);
        if (answerLabel != null) answerLabel.gameObject.SetActive(false);

        if (background != null) background.color = backgroundBase;
        if (gradient2 != null) gradient2.color = gradient2Base;
    }
    
    public void ShowFound(bool found)
    {
        if (defaultVisual != null) defaultVisual.SetActive(!found);
        if (foundVisual != null) foundVisual.SetActive(found);
    }
    
    public void ShowAnswer(TagData data, Color tint)
    {
        CacheColors();
        answer = data;
        RefreshAnswer();

        SetActive(gradient1, false);
        SetActive(background, true);
        SetActive(gradient2, true);

        if (answerLabel != null) answerLabel.gameObject.SetActive(true);
        if (label != null) label.gameObject.SetActive(false);
        if (inputHintLabel != null) inputHintLabel.gameObject.SetActive(false);

        if (background != null) background.color = Tinted(backgroundBase, tint);
        if (gradient2 != null) gradient2.color = Tinted(gradient2Base, tint);
    }
    
    void RefreshAnswer()
    {
        if (answerLabel == null || answer == null || LocalizationManager.Instance == null)
            return;

        answerLabel.text = LocalizationManager.Instance.GetLocalizedValue(answer.localizationKey);
    }

    static Color Tinted(Color baseColor, Color? tint)
    {
        if (!tint.HasValue) return baseColor;
        return new Color(tint.Value.r, tint.Value.g, tint.Value.b, baseColor.a);
    }

    static void SetActive(Graphic g, bool active)
    {
        if (g != null) g.gameObject.SetActive(active);
    }
}
