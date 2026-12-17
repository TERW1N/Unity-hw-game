using DG.Tweening;
using UnityEngine;

public sealed class Cart : MonoBehaviour, IInteractable
{
    public Transform promptAnchor;
    public Transform[] cabbagePileSlots;
    public Transform cabbageVisualPrefab;
    public GameObject intactVisualRoot;
    public GameObject explosionDebrisRoot;
    public CabbageChoirAudio choir;
    private GameSession session;
    private float tickTimer;
    private bool exploded;

    public Transform PromptAnchor => promptAnchor ? promptAnchor : transform;
    public int DeliveredCabbages { get; private set; }
    public int RequiredCabbages => session.rules.requiredCabbages;
    public float CurrentDurability { get; private set; }
    public float MaxDurability => session.rules.cartMaxDurability;

    public void Initialize(GameSession owner)
    {
        session = owner;
        CurrentDurability = MaxDurability;
        if (choir) choir.Initialize(owner);
    }

    private void Update()
    {
        if (!session || !session.IsPlaying || session.rules.cartDecayInterval <= 0f) return;
        var rules = session.rules;
        tickTimer += Time.deltaTime;
        int ticks = Mathf.FloorToInt(tickTimer / rules.cartDecayInterval);
        if (ticks < 1) return;
        tickTimer -= ticks * rules.cartDecayInterval;
        float multiplier = Mathf.Max(rules.minDecayMultiplier, 1f - session.inventory.DecaySlowTotal);
        CurrentDurability = Mathf.Clamp(CurrentDurability - ticks * rules.cartDecayAmount * multiplier,
            0f, MaxDurability);
        if (CurrentDurability <= 0f) session.HandleLose();
    }

    public bool CanInteract(PlayerInteractor interactor) =>
        isActiveAndEnabled && session && session.IsPlaying && interactor && interactor.Inventory
            && interactor.Inventory.TotalCarried > 0;

    public string GetPromptLocalizationKey(PlayerInteractor interactor) => "prompt.deliver";

    public void Interact(PlayerInteractor interactor)
    {
        if (!CanInteract(interactor)) return;
        var delivery = interactor.Inventory.DeliverAll();
        if (delivery.totalItems == 0) return;

        int first = DeliveredCabbages;
        DeliveredCabbages += Mathf.Min(delivery.cabbages, int.MaxValue - DeliveredCabbages);
        for (int i = first; i < Mathf.Min(DeliveredCabbages, RequiredCabbages); i++)
            AddCabbage(i);
        if (choir) choir.SetCabbageCount(DeliveredCabbages);
        CurrentDurability = Mathf.Clamp(CurrentDurability + delivery.repairAmount, 0f, MaxDurability);
        if (session.hud) session.hud.ShowDelivery(delivery);
        if (DeliveredCabbages >= RequiredCabbages) session.HandleWin();
    }

    private void AddCabbage(int index)
    {
        if (!cabbageVisualPrefab || cabbagePileSlots == null || cabbagePileSlots.Length == 0) return;
        var slot = cabbagePileSlots[index % cabbagePileSlots.Length];
        if (!slot) return;
        var cabbage = Instantiate(cabbageVisualPrefab, slot, false);
        cabbage.localPosition = Vector3.up * (0.48f * (index / cabbagePileSlots.Length));
        cabbage.localRotation = Quaternion.Euler(0f, index * 73f, 0f);
        cabbage.DOPunchScale(Vector3.one * 0.28f, 0.36f, 4).SetLink(cabbage.gameObject);
        if (choir) choir.RegisterCabbage(cabbage);
    }

    public void PlayExplosion()
    {
        if (exploded) return;
        exploded = true;
        var sequence = DOTween.Sequence().SetLink(gameObject).SetUpdate(true);
        if (intactVisualRoot)
            sequence.Append(intactVisualRoot.transform.DOShakePosition(0.18f, 0.24f, 20));
        sequence.AppendCallback(() =>
        {
            if (intactVisualRoot) intactVisualRoot.SetActive(false);
            if (explosionDebrisRoot) explosionDebrisRoot.SetActive(true);
        });
        if (!explosionDebrisRoot) return;
        foreach (Transform piece in explosionDebrisRoot.transform)
        {
            Vector3 end = Random.onUnitSphere * Random.Range(2f, 5f);
            end.y = 0.18f;
            sequence.Join(piece.DOLocalJump(end, Random.Range(1.8f, 4f), 1, 0.85f));
            sequence.Join(piece.DOLocalRotate(Random.insideUnitSphere * 640f, 0.85f, RotateMode.FastBeyond360));
        }
    }
}
