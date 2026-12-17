using TMPro;
using UnityEngine;

public sealed class InteractionPrompt : LocalizedView
{
    public TMP_Text text;
    public Canvas canvas;
    private Transform anchor;
    private string currentKey;

    public void Show(IInteractable target, PlayerInteractor interactor)
    {
        if (target == null || !interactor || !interactor.IsPlaying)
        {
            Hide();
            return;
        }

        anchor = target.PromptAnchor;
        if (canvas) canvas.enabled = true;
        string key = target.GetPromptLocalizationKey(interactor);
        if (currentKey == key) return;
        currentKey = key;
        RefreshText();
    }

    public void Hide()
    {
        anchor = null;
        if (canvas) canvas.enabled = false;
    }

    protected override void RefreshText()
    {
        if (!string.IsNullOrEmpty(currentKey)) Label(text, GameText.Get(currentKey));
    }

    private void LateUpdate()
    {
        if (!anchor || !canvas) { Hide(); return; }
        transform.position = anchor.position;
        Camera camera = canvas.worldCamera ? canvas.worldCamera : Camera.main;
        if (camera) transform.rotation = camera.transform.rotation;
    }
}
