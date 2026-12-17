using System;
using System.Globalization;
using UnityEngine;

public static class RecordStorage
{
    private const string Key = "CabbageVsCart_BestRunTime";

    public static bool HasRecord => PlayerPrefs.HasKey(Key);
    public static float GetBestTime() => PlayerPrefs.GetFloat(Key, 0f);

    public static bool TrySaveRecord(float runTimeSeconds)
    {
        if (!float.IsFinite(runTimeSeconds) || runTimeSeconds < 0 ||
            (HasRecord && GetBestTime() <= runTimeSeconds)) return false;

        try
        {
            PlayerPrefs.SetFloat(Key, runTimeSeconds);
            PlayerPrefs.Save();
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Cannot save record: {e.Message}");
            return false;
        }
    }

    public static string FormatTime(float seconds)
    {
        int tenths = Mathf.FloorToInt(Mathf.Max(0f, seconds) * 10f);
        return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}.{2}",
            tenths / 600, tenths / 10 % 60, tenths % 10);
    }
}
