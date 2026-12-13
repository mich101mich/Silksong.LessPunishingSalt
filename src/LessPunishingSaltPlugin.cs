using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using LessPunishingSalt.UI;
using System.Collections.Generic;

namespace LessPunishingSalt;

public class LpsLogger
{
    public static ManualLogSource? _logger;

    public static void Log(LogLevel level, string message)
    {
        if (_logger == null)
        {
            return;
        }
        string timestamp = System.DateTime.Now.ToString("HH:mm:ss.fff");
        string fullMessage = $"[{timestamp}] {message}";
        _logger?.Log(level, fullMessage);
    }

    public static void LogInfo(string message)
    {
        Log(LogLevel.Info, message);
    }
    public static void LogWarning(string message)
    {
        Log(LogLevel.Warning, message);
    }
    public static void LogError(string message)
    {
        Log(LogLevel.Error, message);
    }
};

[BepInAutoPlugin(id: "io.github.mich101mich.lesspunishingsalt")]
public partial class LessPunishingSaltPlugin : BaseUnityPlugin
{
    public static LessPunishingSaltPlugin s_instance = null!;
    public Harmony m_harmony = null!;

    public void Awake()
    {
        s_instance = this;
        LpsLogger._logger = base.Logger;
        LpsLogger.LogInfo($"Plugin {Name} ({Id}) v{Version} has loaded!");

        m_harmony = new Harmony($"harmony-{Id}");
        m_harmony.PatchAll(typeof(LessPunishingSaltPlugin));
    }

    public void OnDestroy()
    {
        LpsLogger.LogInfo($"Plugin {Name} ({Id}) is unloading...");
        m_harmony.UnpatchSelf();

        s_instance = null!;
        LpsLogger._logger = null;
    }
}
