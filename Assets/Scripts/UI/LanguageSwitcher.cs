using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

// По одному на сцену, чтобы язык работал и при запуске сразу из SampleScene
public sealed class LanguageSwitcher : MonoBehaviour
{
    public Button russianButton;
    public Button englishButton;
    private bool isChangingLocale;
    private int request;

    private void Awake()
    {
        if (russianButton) russianButton.onClick.AddListener(() => SelectLocale("ru"));
        if (englishButton) englishButton.onClick.AddListener(() => SelectLocale("en"));
    }

    private void OnEnable()
    {
        GameText.Changed += UpdateButtons;
        UpdateButtons();
        if (!LocalizationSettings.HasSettings) return;
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        StartCoroutine(Initialize());
    }

    private void OnDisable()
    {
        GameText.Changed -= UpdateButtons;
        if (LocalizationSettings.HasSettings)
            LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    private static AsyncOperationHandle<LocalizationSettings> BeginInitialization()
    {
        try { return LocalizationSettings.InitializationOperation; }
        catch (Exception error)
        {
            Debug.LogWarning(error.Message);
            return default;
        }
    }

    private IEnumerator Initialize()
    {
        var operation = BeginInitialization();
        if (!operation.IsValid()) yield break;
        yield return operation;
        if (!operation.IsValid() || operation.Status != AsyncOperationStatus.Succeeded || isChangingLocale)
            yield break;
        try { OnLocaleChanged(LocalizationSettings.SelectedLocale); }
        catch (Exception error) { Debug.LogWarning(error.Message, this); }
    }

    private void SelectLocale(string code)
    {
        if (!isChangingLocale) StartCoroutine(ChangeLocale(code));
    }

    private IEnumerator ChangeLocale(string code)
    {
        isChangingLocale = true;
        try
        {
            request++;
            GameText.Select(code);
            if (!LocalizationSettings.HasSettings) yield break;
            var operation = BeginInitialization();
            if (!operation.IsValid()) yield break;
            yield return operation;
            if (!operation.IsValid() || operation.Status != AsyncOperationStatus.Succeeded) yield break;
            try
            {
                Locale locale = LocalizationSettings.AvailableLocales?.GetLocale(new LocaleIdentifier(code));
                if (locale == null) Debug.LogWarning($"Missing locale: {code}", this);
                else if (LocalizationSettings.SelectedLocale == locale) OnLocaleChanged(locale);
                else LocalizationSettings.SelectedLocale = locale;
            }
            catch (Exception error) { Debug.LogWarning(error.Message, this); }
        }
        finally
        {
            isChangingLocale = false;
            UpdateButtons();
        }
    }

    private void OnLocaleChanged(Locale locale)
    {
        if (!locale || (isChangingLocale && locale.Identifier.Code != GameText.Code)) return;
        string code = locale.Identifier.Code;
        int current = ++request;
        GameText.Select(code);
        try
        {
            var operation = LocalizationSettings.StringDatabase.GetTableAsync(GameText.TableName, locale);
            operation.Completed += handle =>
            {
                if (this && isActiveAndEnabled && current == request && handle.IsValid() &&
                    handle.Status == AsyncOperationStatus.Succeeded)
                    GameText.Select(code, handle.Result);
            };
        }
        catch (Exception error) { Debug.LogWarning(error.Message, this); }
    }

    private void UpdateButtons()
    {
        if (russianButton) russianButton.interactable = !isChangingLocale && GameText.Code != "ru";
        if (englishButton) englishButton.interactable = !isChangingLocale && GameText.Code != "en";
    }
}
