using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class Chest : MonoBehaviour, IInteractable
{
    public Transform promptAnchor;
    public Transform lootSpawn;
    private Animator animator;
    private GameHud hud;
    private ItemDropVisual dropPrefab;
    private ItemDefinition remainingItem;
    private PlayerInteractor pendingInteractor;
    private bool emptyToastPending;
    private bool isOpen;
    private bool isBusy;
    private float busyFallbackTimer;

    public Transform PromptAnchor => promptAnchor ? promptAnchor : transform;

    public void Initialize(ItemDefinition item, GameHud gameHud, ItemDropVisual dropVisualPrefab)
    {
        animator = GetComponent<Animator>();
        remainingItem = item;
        emptyToastPending = item == null;
        hud = gameHud;
        dropPrefab = dropVisualPrefab;
    }

    public bool CanInteract(PlayerInteractor interactor) =>
        isActiveAndEnabled && !isBusy && interactor && interactor.IsPlaying && interactor.Inventory;

    public string GetPromptLocalizationKey(PlayerInteractor interactor)
    {
        if (!isOpen) return "prompt.open";
        return remainingItem ? "prompt.take" : "prompt.close";
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (!CanInteract(interactor)) return;
        isBusy = true;
        busyFallbackTimer = 1.5f;
        if (isOpen)
        {
            // Если предмет остался в открытом сундуке из-за полного рюкзака, пробуем выдать перед закрытием
            if (remainingItem) TryGiveLoot(interactor);
        }
        else pendingInteractor = interactor;

        if (animator && animator.isActiveAndEnabled && animator.runtimeAnimatorController)
        {
            animator.ResetTrigger(isOpen ? "Open" : "Close");
            animator.SetTrigger(isOpen ? "Close" : "Open");
        }
    }

    public void OnStableStateReached(bool isOpenState)
    {
        // Игнорируем первый вход в состояние и лишние колбэки не от текущего перехода
        if (!isBusy || isOpenState == isOpen) return;
        isOpen = isOpenState;
        isBusy = false;
        var visitor = pendingInteractor;
        pendingInteractor = null;
        if (!isOpen || !visitor || !visitor.IsPlaying) return;
        if (remainingItem) TryGiveLoot(visitor);
        else if (emptyToastPending && hud) hud.ShowEmptyChest();
        emptyToastPending = false;
    }

    private void Update()
    {
        if (!isBusy) return;
        busyFallbackTimer -= Time.deltaTime;
        if (busyFallbackTimer > 0f) return;

        // Сбрасываем блокировку по таймауту, если аниматор отключен
        pendingInteractor = null;
        isOpen = !isOpen;
        isBusy = false;
    }

    private void TryGiveLoot(PlayerInteractor interactor)
    {
        if (!remainingItem || !interactor || !interactor.IsPlaying || !interactor.Inventory) return;
        var item = remainingItem;
        if (!interactor.Inventory.TryAdd(item))
        {
            if (hud) hud.ShowInventoryFull();
            return;
        }

        remainingItem = null;
        if (hud) hud.ShowItemReceived(item);
        if (dropPrefab && lootSpawn && interactor.lootTarget && item.Icon)
            Instantiate(dropPrefab, lootSpawn.position, Quaternion.identity)
                .Fly(item.Icon, interactor.lootTarget);
    }
}
