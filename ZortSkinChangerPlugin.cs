using BepInEx;
using UnityEngine;

namespace ZortSkinChanger
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class ZortSkinChangerPlugin : BaseUnityPlugin
    {
        internal static BepInEx.Logging.ManualLogSource Log;
        internal static ZortSkinChangerPlugin Instance;
        // Removed MonoGameObject as Mono.cs is being merged
        internal static TestMod TestModInstance; // Reference to our main mod

        private void Awake()
        {
            Log = Logger;
            Instance = this;
            Log.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
            
            // MonoGameObject and Mono component removed, TestMod will be added directly to this plugin's GameObject
            TestModInstance = Instance.gameObject.AddComponent<TestMod>(); // Add TestMod directly to the plugin's GameObject
            TestModInstance.enabled = true; // Explicitly enable the TestMod component
        }

        private void Start()
        {
            TestModInstance?.OnApplicationLateStart();
        }
    }
}
