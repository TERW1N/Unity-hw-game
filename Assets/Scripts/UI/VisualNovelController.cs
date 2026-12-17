using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum SpeakerSide { Left, Right }

[Serializable]
public struct NovelSlide
{
    public string speakerKey;
    public string bodyKey;
    public SpeakerSide speakerSide;
    public Sprite backgroundSprite;
    public Sprite leftPortrait;
    public Sprite rightPortrait;
    public bool isChoiceSlide;
    public string[] choiceKeys;
    public bool playExplosionOnEnter;
    public bool imageOnly;
}

public sealed class VisualNovelController : LocalizedView
{
    public CanvasGroup panel;
    public Image background, left, right;
    public GameObject dialogueBox;
    public GameObject shade;
    public TMP_Text speaker, body, hint;
    public Button advance;
    public Button[] choices;
    public NovelSlide[] intro, win, lose;

    private NovelSlide[] slides;
    private int index;
    private bool isAnimatingSlide;
    private Action onComplete;
    private Action explosion;

    private void Awake()
    {
        if (advance) advance.onClick.AddListener(Advance);
        if (choices == null) return;
        foreach (var button in choices)
            if (button) button.onClick.AddListener(Choose);
    }

    public void Play(NovelSlide[] story, Action finished, Action onExplosion = null)
    {
        if (story == null || story.Length == 0) { finished?.Invoke(); return; }
        slides = story;
        index = 0;
        onComplete = finished;
        explosion = onExplosion;
        gameObject.SetActive(true);
        ShowSlide();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)
            || Input.GetKeyDown(KeyCode.KeypadEnter)) Advance();
    }

    private void Advance()
    {
        if (slides != null && (slides[index].imageOnly || !slides[index].isChoiceSlide)) Next();
    }

    private void Choose()
    {
        if (slides != null && slides[index].isChoiceSlide) Next();
    }

    private void Next()
    {
        if (isAnimatingSlide) return;
        if (++index < slides.Length)
        {
            ShowSlide();
            return;
        }

        var finished = onComplete;
        onComplete = null;
        explosion = null;
        slides = null;
        gameObject.SetActive(false);
        finished?.Invoke();
    }

    private void ShowSlide()
    {
        var slide = slides[index];
        isAnimatingSlide = true;
        if (background) background.sprite = slide.backgroundSprite;
        if (dialogueBox) dialogueBox.SetActive(!slide.imageOnly);
        if (shade) shade.SetActive(!slide.imageOnly);
        SetPortrait(left, slide.imageOnly ? null : slide.leftPortrait);
        SetPortrait(right, slide.imageOnly ? null : slide.rightPortrait);
        bool showChoices = slide.isChoiceSlide && !slide.imageOnly;
        if (advance) advance.gameObject.SetActive(!showChoices);
        if (hint) hint.gameObject.SetActive(!showChoices);
        if (choices != null)
            foreach (var button in choices)
                if (button) button.gameObject.SetActive(showChoices);
        RefreshText();

        var sequence = DOTween.Sequence().SetLink(gameObject).SetUpdate(true);
        if (slide.playExplosionOnEnter)
        {
            var fire = explosion;
            explosion = null;
            fire?.Invoke();
            // Даем 3D-телеге взорваться перед показом слайда с закатом
            sequence.AppendInterval(1.05f);
        }

        var portrait = slide.speakerSide == SpeakerSide.Left ? left : right;
        if (panel)
        {
            panel.alpha = index == 0 || slide.playExplosionOnEnter ? 0f : 0.78f;
            panel.interactable = false;
            sequence.Append(panel.DOFade(1f, 0.18f));
        }
        if (portrait && portrait.sprite)
            sequence.Join(portrait.transform.DOPunchScale(Vector3.one * 0.055f, 0.28f, 3));
        sequence.OnComplete(() =>
        {
            isAnimatingSlide = false;
            if (panel) panel.interactable = true;
        });
    }

    private static void SetPortrait(Image image, Sprite sprite)
    {
        if (!image) return;
        image.sprite = sprite;
        image.gameObject.SetActive(sprite != null);
        image.transform.localScale = Vector3.one;
    }

    protected override void RefreshText()
    {
        if (slides == null || index >= slides.Length) return;
        var slide = slides[index];
        Label(hint, GameText.Get("novel.advance"));
        Label(speaker, slide.imageOnly ? string.Empty : GameText.Get(slide.speakerKey));
        Label(body, slide.imageOnly ? string.Empty : GameText.Get(slide.bodyKey));
        if (!slide.isChoiceSlide || choices == null || slide.choiceKeys == null) return;
        for (int i = 0; i < choices.Length && i < slide.choiceKeys.Length; i++)
            ButtonLabel(choices[i], slide.choiceKeys[i]);
    }
}
