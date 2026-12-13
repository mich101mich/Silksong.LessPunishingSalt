using HarmonyLib;

namespace LessPunishingSalt;

// ================================================================================
// TODO:
// ================================================================================

public partial class LessPunishingSaltPlugin
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(Platform), nameof(Platform.IsSaveSlotIndexValid))]
    public static void Platform_IsSaveSlotIndexValid_Prefix(int slotIndex, ref bool __result, ref bool __runOriginal)
    {
        // Called whenever TODO:
    }
}