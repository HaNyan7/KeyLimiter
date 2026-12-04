using HarmonyLib;

namespace KeyLimiter.Display.Patches;

[HarmonyPatch(typeof(scnGame), nameof(scnGame.Play))]
internal static class ShowDisplayOnPlayPatch
{
    private static void Postfix(bool __result)
    {
        if (__result)
            DisplayController.Play();
    }
}

[HarmonyPatch(typeof(scnEditor), nameof(scnEditor.SwitchToEditMode))]
internal static class HideDisplayOnEditPatch
{
    private static void Prefix()
    {
        DisplayController.Stop();
    }
}

[HarmonyPatch(typeof(scnGame), "OnDestroy")]
internal static class HideDisplayOnGameEndPatch
{
    private static void Prefix()
    {
        DisplayController.Stop();
    }
}
