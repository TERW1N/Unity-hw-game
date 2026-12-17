using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MainMenuController : LocalizedView
{
    public CanvasGroup mainPanel;
    public CanvasGroup exitDialog;
    public CanvasGroup screenFade;
    public TMP_Text title;
    public TMP_Text bestRecord;
    public TMP_Text question;
    public TMP_Text error;
    public Button playButton;
    public Button exitButton;
    public Button cancelButton;
    public Button confirmButton;
    public LanguageSwitcher languages;
    [SerializeField, Min(0.05f)] private float transitionDuration = 0.28f;
    [SerializeField] private string gameSceneName = "SampleScene";
    private bool isTransitioning;
    private bool isLockedPermanently;

    private void Awake()
    {
        Time.timeScale = 1f;
        if (playButton) playButton.onClick.AddListener(() => LeaveMenu(false));
        if (exitButton) exitButton.onClick.AddListener(() => ShowDialog(true));
        if (cancelButton) cancelButton.onClick.AddListener(() => ShowDialog(false));
        if (confirmButton) confirmButton.onClick.AddListener(() => LeaveMenu(true));
        if (error) error.gameObject.SetActive(false);
        if (exitDialog) exitDialog.gameObject.SetActive(false);
        if (mainPanel) mainPanel.alpha = 0f;
        if (screenFade) screenFade.alpha = 1f;
        SetInput(null);
    }

    private void Start()
    {
        var intro = DOTween.Sequence().SetLink(gameObject).SetUpdate(true);
        if (screenFade) intro.Append(screenFade.DOFade(0f, transitionDuration));
        if (mainPanel) intro.Join(mainPanel.DOFade(1f, transitionDuration));
        intro.OnComplete(() => SetInput(mainPanel));
    }

    protected override void RefreshText()
    {
        Label(title, GameText.Get("menu.title"));
        Label(bestRecord, GameText.Record());
        Label(question, GameText.Get("menu.question"));
        Label(error, GameText.Get("error.scene"));
        ButtonLabel(playButton, "menu.play");
        ButtonLabel(exitButton, "menu.quit");
        ButtonLabel(cancelButton, "menu.cancel");
        ButtonLabel(confirmButton, "menu.quit");
        if (!languages) return;
        ButtonLabel(languages.russianButton, "menu.ru");
        ButtonLabel(languages.englishButton, "menu.en");
    }

    private void SetInput(CanvasGroup active)
    {
        isTransitioning = !active;
        if (mainPanel) mainPanel.interactable = mainPanel.blocksRaycasts = active == mainPanel;
        if (exitDialog) exitDialog.interactable = exitDialog.blocksRaycasts = active == exitDialog;
        if (screenFade) screenFade.blocksRaycasts = isTransitioning;
    }

    private void ShowDialog(bool show)
    {
        if (isTransitioning || isLockedPermanently || !exitDialog) return;
        SetInput(null);
        if (show)
        {
            exitDialog.alpha = 0f;
            exitDialog.gameObject.SetActive(true);
        }
        exitDialog.DOFade(show ? 1f : 0f, transitionDuration).SetLink(gameObject).SetUpdate(true)
            .OnComplete(() =>
            {
                if (!show) exitDialog.gameObject.SetActive(false);
                SetInput(show ? exitDialog : mainPanel);
            });
    }

    private void LeaveMenu(bool quit)
    {
        if (isTransitioning || isLockedPermanently) return;
        isLockedPermanently = true;
        SetInput(null);
        if (!screenFade) { FinishTransition(quit); return; }
        screenFade.DOFade(1f, transitionDuration).SetLink(gameObject).SetUpdate(true)
            .OnComplete(() => FinishTransition(quit));
    }

    private void FinishTransition(bool quit)
    {
        if (quit)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
            return;
        }

        try
        {
            if (SceneManager.LoadSceneAsync(gameSceneName) != null) return;
        }
        catch (Exception e) { Debug.LogWarning(e.Message, this); }

        isLockedPermanently = false;
        if (screenFade) screenFade.alpha = 0f;
        if (error) error.gameObject.SetActive(true);
        SetInput(mainPanel);
    }
}
