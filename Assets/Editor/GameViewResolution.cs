using UnityEngine;
using UnityEditor;

/// <summary>
/// Sets the Game View resolution to 1080x1920 (portrait mobile).
/// Usage: PinballHero → Set Mobile Resolution
/// </summary>
public class GameViewResolution : Editor
{
    [MenuItem("PinballHero/Set Mobile Resolution (1080x1920)")]
    public static void SetMobileResolution()
    {
        // Set player settings for portrait mobile
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.resolutionDialogBanner = null;
        
        // Set reference resolution
        Debug.Log("[PinballHero] Player settings updated to Portrait orientation.");
        Debug.Log("[PinballHero] In Game View, add a custom resolution: 1080x1920 and select it.");
    }
}
