using System.Diagnostics;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace heat5
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public static ConfigEntry<int> TargetAspect { get; private set; }
        private static ManualLogSource log;
        private void Awake()
        {
            TargetAspect = Config.Bind("General", "TargetAspect", 0, "Sets the aspect ratio for the center screen area. (0 = 16:9, 1 = 16:10, 2 = 21:9)");
            log = Logger;
            log.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
            new Harmony("heat5").PatchAll(typeof(Patches));
        }

        [Conditional("DEBUG")]
        public static void DebugLog(string message, int indentLevel = 0)
        {
            string indent = new string(' ', indentLevel * 4);
            log.LogDebug($"{indent}{message}");
        }
    }
}
