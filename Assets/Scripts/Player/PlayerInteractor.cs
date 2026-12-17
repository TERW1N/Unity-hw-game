using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    Transform PromptAnchor { get; }
    bool CanInteract(PlayerInteractor interactor);
    string GetPromptLocalizationKey(PlayerInteractor interactor);
    void Interact(PlayerInteractor interactor);
}

public sealed class PlayerInteractor : MonoBehaviour
{
    public Transform lootTarget;
    private readonly List<Collider> nearby = new List<Collider>();
    private InteractionPrompt prompt;
    private GameSession session;

    public PlayerInventory Inventory => session ? session.inventory : null;
    public bool IsPlaying => session && session.IsPlaying;

    public void Initialize(GameSession owner, InteractionPrompt interactionPrompt)
    {
        session = owner;
        prompt = interactionPrompt;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger && other.GetComponentInParent<IInteractable>() != null && !nearby.Contains(other))
            nearby.Add(other);
    }

    private void OnTriggerExit(Collider other) => nearby.Remove(other);

    private void Update()
    {
        if (!IsPlaying)
        {
            if (prompt) prompt.Hide();
            return;
        }

        IInteractable nearest = null;
        float best = float.PositiveInfinity;
        for (int i = nearby.Count - 1; i >= 0; i--)
        {
            Collider trigger = nearby[i];
            if (!trigger || !trigger.enabled || !trigger.gameObject.activeInHierarchy)
            {
                nearby.RemoveAt(i);
                continue;
            }

            var target = trigger.GetComponentInParent<IInteractable>();
            if (target == null || !target.CanInteract(this) || !target.PromptAnchor) continue;
            var difference = transform.position - target.PromptAnchor.position;
            difference.y = 0f;
            if (difference.sqrMagnitude >= best) continue;
            best = difference.sqrMagnitude;
            nearest = target;
        }

        if (nearest != null && Input.GetKeyDown(KeyCode.E))
        {
            nearest.Interact(this);
            nearest = null;
        }
        if (prompt) prompt.Show(nearest, this);
    }
}
