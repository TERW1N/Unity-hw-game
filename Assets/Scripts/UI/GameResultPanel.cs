using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameResultPanel : LocalizedView
{
    public CanvasGroup panel;
    public RectTransform card;
    public TMP_Text heading;
    public TMP_Text stats;
    public TMP_Text best;
    public TMP_Text badge;
    public TMP_Text error;
    public Button restart;
    public Button menu;
    private GameSession session;
    private bool won;
    private bool newRecord;
    private bool setupError;

    private void Awake()
    {
        if (restart) restart.onClick.AddListener(() => { if (session) session.RestartGame(); });
        if (menu) menu.onClick.AddListener(() => { if (session) session.ReturnToMainMenu(); });
    }

    public void Show(GameSession owner, bool victory, bool record, bool invalid = false)
    {
        session = owner;
        won = victory;
        newRecord = record;
        setupError = invalid;
        gameObject.SetActive(true);
        RefreshText();
        SetInput(false);
        if (error) error.gameObject.SetActive(false);
        if (!panel || !card) { SetInput(true); return; }
        panel.alpha = 0f;
        card.localScale = Vector3.one * 0.87f;
        var sequence = DOTween.Sequence().SetLink(gameObject).SetUpdate(true);
        sequence.Append(panel.DOFade(1f, 0.2f))
            .Join(card.DOScale(1f, 0.32f).SetEase(Ease.OutBack))
            .OnComplete(() => SetInput(true));
    }

    public void SetInput(bool enabledInput, bool loadError = false)
    {
        if (panel) panel.interactable = panel.blocksRaycasts = enabledInput;
        if (error) error.gameObject.SetActive(loadError);
    }

    protected override void RefreshText()
    {
        ButtonLabel(restart, "result.restart");
        ButtonLabel(menu, "result.menu");
        Label(error, GameText.Get("error.scene"));
        if (!session) return;
        Label(heading, GameText.Get(setupError ? "error.setup" : won ? "result.win" : "result.lose"));
        if (stats) stats.gameObject.SetActive(!setupError);
        if (!setupError)
        {
            Label(stats, won ? GameText.Format("result.time", RecordStorage.FormatTime(session.ElapsedRunTime))
                : GameText.Format("result.total", session.cart.DeliveredCabbages, session.cart.RequiredCabbages));
        }
        if (best) best.gameObject.SetActive(won);
        Label(best, GameText.Record());
        if (badge) badge.gameObject.SetActive(newRecord);
        Label(badge, GameText.Get("record.new"));
    }
}
