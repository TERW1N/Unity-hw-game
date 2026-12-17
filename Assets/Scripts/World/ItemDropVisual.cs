using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public sealed class ItemDropVisual : MonoBehaviour
{
    public Image icon;

    public void Fly(Sprite sprite, Transform target)
    {
        if (!icon || !sprite || !target)
        {
            Destroy(gameObject);
            return;
        }

        icon.sprite = sprite;
        var start = transform.position;
        var camera = Camera.main;
        DOTween.To(t =>
        {
            if (!target) { Destroy(gameObject); return; }
            transform.position = Vector3.Lerp(start, target.position, t)
                + Vector3.up * (1.25f * Mathf.Sin(t * Mathf.PI));
            if (camera) transform.rotation = camera.transform.rotation;
        }, 0f, 1f, 0.55f).SetEase(Ease.InQuad).SetLink(gameObject).SetUpdate(true)
            .OnComplete(() => Destroy(gameObject));
    }
}
