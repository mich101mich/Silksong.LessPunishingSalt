using HarmonyLib;
using UnityEngine;

namespace LessPunishingSalt;

// ================================================================================
// Replaces the instant death mechanic
// ================================================================================

public partial class LessPunishingSaltPlugin
{
    public static float saltDamageTimer;

    public const float SALT_DAMAGE_INTERVAL = 0.75f;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.TakeSaltDamage))]
    public static void HeroController_TakeSaltDamage_Prefix(HeroController __instance, ref bool __runOriginal)
    {
        // Called whenever the salt meter is full

        __runOriginal = false;

        // Speed at which salt is being accumulated right now (from base game HeroController.TickSaltEffect method)
        float maxSaltSpeed;
        float maxSaltSpeed2;
		float saltSpeed = (DeepSaltRegion.IsInsideAny(__instance.cState.swimming, out maxSaltSpeed) ? maxSaltSpeed : ((!SaltWater.IsInside(out maxSaltSpeed2)) ? 0f : maxSaltSpeed2));

        // Define water speed as 1, scale other speeds relative to it
        float defaultSaultSpeed = GlobalSettings.Gameplay.SaltWaterAddSpeed;

        float saltSpeedRatio = saltSpeed / defaultSaultSpeed;
        saltSpeedRatio = Mathf.Clamp(saltSpeedRatio, 0.5f, 2f);

        saltDamageTimer += saltSpeedRatio * Time.deltaTime;
        if (saltDamageTimer >= SALT_DAMAGE_INTERVAL)
        {
            LpsLogger.LogInfo($"Salt damage applied. Salt speed ratio: {saltSpeedRatio}");
            saltDamageTimer %= SALT_DAMAGE_INTERVAL;
            __instance.DoSpecialDamage(1, playEffects: true, "SALT DAMAGE", canDie: true, allowFracturedMaskBreak: true, justTakeHealth: true, HeroController.DeathTypes.Salt);
            GameCameras.instance.cameraController.ScreenFlash(new Color(1f, 1f, 1f));
        }
    }
}
