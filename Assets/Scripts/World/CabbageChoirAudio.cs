using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public sealed class CabbageChoirAudio : MonoBehaviour
{
    public AudioSource source;
    public AudioClip[] ogoClips;
    [Min(0.1f)] public float baseMinInterval = 4.5f;
    [Min(0.1f)] public float baseMaxInterval = 7f;
    [Min(0.1f)] public float minFloorInterval = 0.45f;
    private readonly List<Transform> cabbageVisuals = new List<Transform>();
    private GameSession session;
    private int cabbageCount;
    private float remainingTime;

    public void Initialize(GameSession owner) => session = owner;

    public void RegisterCabbage(Transform cabbage)
    {
        if (cabbage) cabbageVisuals.Add(cabbage);
    }

    public void SetCabbageCount(int count)
    {
        if (count == cabbageCount) return;
        cabbageCount = count;
        if (count > 0) remainingTime = remainingTime > 0f ? Mathf.Min(remainingTime, Interval()) : Interval();
    }

    private float Interval()
    {
        float scale = 1f / (1f + (cabbageCount - 1) * 0.75f);
        return Mathf.Max(minFloorInterval, Random.Range(baseMinInterval, baseMaxInterval) * scale);
    }

    private void Update()
    {
        if (!source || !session || !session.IsPlaying || cabbageCount == 0)
        {
            if (source && source.isPlaying) source.Stop();
            return;
        }

        remainingTime -= Time.deltaTime;
        if (remainingTime > 0f || ogoClips == null || ogoClips.Length == 0) return;
        remainingTime = Interval();
        var clip = ogoClips[Random.Range(0, ogoClips.Length)];
        if (!clip) return;
        float chaos = Mathf.Clamp01((cabbageCount - 1) / 3f);
        source.pitch = Random.Range(Mathf.Lerp(0.97f, 0.85f, chaos), Mathf.Lerp(1.06f, 1.35f, chaos));
        source.PlayOneShot(clip);

        if (cabbageVisuals.Count == 0) return;
        var cabbage = cabbageVisuals[Random.Range(0, cabbageVisuals.Count)];
        if (cabbage) cabbage.DOPunchScale(Vector3.one * 0.16f, 0.28f, 3).SetLink(cabbage.gameObject);
    }
}
