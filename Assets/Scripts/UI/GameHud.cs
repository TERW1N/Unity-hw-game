using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameHud : LocalizedView
{
    public CanvasGroup panel;
    public RectTransform topBar;
    public RectTransform durabilityFill;
    public TMP_Text durability, cabbages, repairs, delivered, capacity, timer;
    public TMP_Text durabilityLabel, cabbageLabel, repairLabel, deliveredLabel, capacityLabel, timeLabel;
    public TMP_Text controls, hermes, aura;
    public CanvasGroup toast;
    public TMP_Text toastText;
    public Image toastIcon;

    private GameSession session;
    private Sequence toastAnimation;
    private string toastKey;
    private ItemDefinition toastItem;
    private DeliveryResult lastDelivery;
    private int lastTenths = -1;
    private float lastDurability = -1f;
    private int lastDelivered = -1;

    public void Initialize(GameSession owner)
    {
        session = owner;
        if (panel) panel.alpha = 0f;
        if (toast) toast.alpha = 0f;
        session.inventory.InventoryChanged += RefreshInventory;
        RefreshText();
    }

    private void OnDestroy()
    {
        if (session && session.inventory) session.inventory.InventoryChanged -= RefreshInventory;
    }

    public void PlayShowAnimation()
    {
        if (!panel) return;
        panel.alpha = 0f;
        var entrance = DOTween.Sequence().SetLink(gameObject).SetUpdate(true);
        entrance.Append(panel.DOFade(1f, 0.28f));
        if (topBar)
        {
            var home = topBar.anchoredPosition;
            topBar.anchoredPosition += Vector2.up * 100f;
            entrance.Join(topBar.DOAnchorPos(home, 0.4f).SetEase(Ease.OutCubic));
        }
    }

    public void Hide()
    {
        if (panel) panel.alpha = 0f;
    }

    protected override void RefreshText()
    {
        Label(durabilityLabel, GameText.Get("hud.durability"));
        Label(cabbageLabel, GameText.Get("hud.cabbages"));
        Label(repairLabel, GameText.Get("hud.repairs"));
        Label(deliveredLabel, GameText.Get("hud.delivered"));
        Label(capacityLabel, GameText.Get("hud.bag"));
        Label(timeLabel, GameText.Get("hud.time"));
        Label(controls, GameText.Get("hud.controls"));
        Label(hermes, GameText.Get("hud.hermes"));
        Label(aura, GameText.Get("hud.aura"));
        RefreshInventory();
        RefreshToast();
    }

    private void RefreshInventory()
    {
        if (!session || !session.inventory) return;
        var bag = session.inventory;
        Label(cabbages, bag.CabbageCount.ToString());
        Label(repairs, bag.RepairCount.ToString());
        Label(capacity, $"{bag.TotalCarried} / {bag.MaxCapacity}");
        if (hermes && hermes.transform.parent) hermes.transform.parent.gameObject.SetActive(bag.HasHermesBoots);
        if (aura && aura.transform.parent) aura.transform.parent.gameObject.SetActive(bag.HasAuraFarming);
    }

    private void LateUpdate()
    {
        if (!session || !session.IsPlaying) return;
        int tenths = Mathf.FloorToInt(session.ElapsedRunTime * 10f);
        if (tenths != lastTenths)
        {
            lastTenths = tenths;
            Label(timer, RecordStorage.FormatTime(session.ElapsedRunTime));
        }

        var cart = session.cart;
        if (lastDelivered != cart.DeliveredCabbages)
        {
            lastDelivered = cart.DeliveredCabbages;
            Label(delivered, $"{lastDelivered} / {cart.RequiredCabbages}");
        }
        if (lastDurability == cart.CurrentDurability) return;
        lastDurability = cart.CurrentDurability;
        Label(durability, $"{lastDurability:0.#} / {cart.MaxDurability:0.#}");
        if (durabilityFill)
            durabilityFill.anchorMax = new Vector2(Mathf.Clamp01(lastDurability / cart.MaxDurability), 1f);
    }

    public void ShowItemReceived(ItemDefinition item) => ShowToast("toast.loot", item);
    public void ShowEmptyChest() => ShowToast("toast.empty");
    public void ShowInventoryFull() => ShowToast("toast.full");

    public void ShowDelivery(DeliveryResult result)
    {
        lastDelivery = result;
        ShowToast("toast.delivery");
    }

    private void RefreshToast()
    {
        if (toastKey == null) return;
        if (toastItem) Label(toastText, GameText.Format(toastKey, toastItem.GetDisplayName()));
        else if (toastKey == "toast.delivery")
            Label(toastText, GameText.Format(toastKey, lastDelivery.totalItems, lastDelivery.cabbages,
                lastDelivery.repairAmount.ToString("0.#")));
        else Label(toastText, GameText.Get(toastKey));
    }

    private void ShowToast(string key, ItemDefinition item = null)
    {
        if (!toast) return;
        toastKey = key;
        toastItem = item;
        RefreshToast();
        if (toastIcon)
        {
            toastIcon.sprite = item ? item.Icon : null;
            toastIcon.enabled = toastIcon.sprite;
        }
        toastAnimation?.Kill();
        toast.alpha = 0f;
        toastAnimation = DOTween.Sequence().SetLink(gameObject).SetUpdate(true);
        toastAnimation.Append(toast.DOFade(1f, 0.12f)).AppendInterval(1.5f).Append(toast.DOFade(0f, 0.24f));
    }
}
