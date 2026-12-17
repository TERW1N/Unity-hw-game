using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameHintPanel : LocalizedView
{
    private const float InputGrace = 0.25f;
    [Min(InputGrace)] public float duration = 4.5f;
    public CanvasGroup panel;
    public RectTransform card;
    public TMP_Text title, body, skip;
    public Button confirm, backdrop;
    private float openedAt;
    private Action onDismiss;

    private void Awake()
    {
        if (confirm) confirm.onClick.AddListener(Dismiss);
        if (backdrop) backdrop.onClick.AddListener(Dismiss);
    }

    public void Show(Action finished)
    {
        openedAt = Time.unscaledTime;
        onDismiss = finished;
        gameObject.SetActive(true);
        if (!panel || !card)
        {
            if (panel) { panel.interactable = true; panel.alpha = 1f; }
            return;
        }
        panel.interactable = true;
        panel.alpha = 0f;
        card.localScale = Vector3.one * 0.9f;
        DOTween.Sequence().SetLink(gameObject).SetUpdate(true)
            .Append(panel.DOFade(1f, 0.18f))
            .Join(card.DOScale(1f, 0.24f).SetEase(Ease.OutCubic));
    }

    private void Update()
    {
        if (Time.unscaledTime - openedAt >= duration || Input.GetKeyDown(KeyCode.Space)
            || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
            || Input.GetKeyDown(KeyCode.E)) Dismiss();
    }

    private void Dismiss()
    {
        if (onDismiss == null || Time.unscaledTime - openedAt < InputGrace) return;
        var finished = onDismiss;
        onDismiss = null;
        if (!panel)
        {
            gameObject.SetActive(false);
            finished();
            return;
        }
        panel.interactable = false;
        panel.DOFade(0f, 0.18f).SetLink(gameObject).SetUpdate(true).OnComplete(() =>
        {
            gameObject.SetActive(false);
            finished();
        });
    }

    protected override void RefreshText()
    {
        Label(title, GameText.Get("hint.title"));
        Label(body, GameText.Get("hint.body"));
        Label(skip, GameText.Get("hint.skip"));
        ButtonLabel(confirm, "hint.ok");
    }
}
