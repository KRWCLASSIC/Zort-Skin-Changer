using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using ZortSkinChanger.Models;
using Mirror;
using HarmonyLib;

// Add a custom NetworkMessage for skin changes
public struct SkinChangeMessage : NetworkMessage
{
    public int playerIndex;
    public int costumeIndex;
}

// Using BepInEx's logger instead of MelonLoader's

namespace ZortSkinChanger
{
    public class TestMod : BaseMod
    {
        private bool isReady = false;
        private int myPlayerIndex;
        private PlayerController player;
        private AssetBundle assetBundle;
        private Material defaultMat;
        private SCGUI gui = new SCGUI();
        private GameObject[] currentRiggables = new GameObject[16];
        private Dictionary<int, int> costumedPlayers = new Dictionary<int, int>();
        public Costume[] costumes = new Costume[5];
        public static Costume normal;
        public static Costume dork;
        public static Costume PvZort;
        public static Costume susZort;
        public static Costume mrZort;
        private Costume currentCostume = normal;
        public const string MAP_TEST = "Test";
        private Harmony _harmony;

        // PlayerController.PlayerClient.Value.GetPrivateVariable<SkinnedMeshRenderer>("normalRenderer");
        private SkinnedMeshRenderer playerRenderer => Utils.GetPrivateVariable<SkinnedMeshRenderer>(PlayerController.PlayerClient.Value, "normalRenderer");

        public override void Awake()
        {
            base.Awake();
            _harmony = new Harmony(PluginInfo.PLUGIN_GUID);
            LoadPatches();
            OnApplicationStart();

            // Initialize the costumes array with a basic costume to prevent NRE in GUI
            costumes = new Costume[5];
            normal = new Costume("Normal", null, null);
            costumes[0] = normal;
        }

        public void LoadPatches()
        {
            RegisterPatch(typeof(MainMenuManager), "Awake", typeof(TestMod).GetMethod(nameof(MainMenuManager_Awake_Postfix), BindingFlags.Static | BindingFlags.NonPublic));
            RegisterPatch(typeof(Mirror.NetworkManager), "StartHost", typeof(TestMod).GetMethod(nameof(NetworkManager_StartHost_Postfix), BindingFlags.Static | BindingFlags.NonPublic));
            RegisterPatch(typeof(Mirror.NetworkManager), "StartClient", typeof(TestMod).GetMethod(nameof(NetworkManager_StartClient_Postfix), BindingFlags.Static | BindingFlags.NonPublic));
            
            // _harmony.Patch(typeof(ChatSystem).GetMethod("SendChatMessage", BindingFlags.Static | BindingFlags.Public), 
            //                       postfix: new HarmonyMethod(typeof(TestMod).GetMethod(nameof(SendChatMessage_Postfix), BindingFlags.Static | BindingFlags.NonPublic)));
        }

        protected void RegisterPatch(Type targetClass, string targetMethodName, MethodInfo postfixMethod)
        {
            MethodInfo originalMethod = AccessTools.Method(targetClass, targetMethodName);
            if (originalMethod != null)
            {
                _harmony.Patch(originalMethod, postfix: new HarmonyMethod(postfixMethod));
                ZortSkinChangerPlugin.Log.LogInfo($"Patched {targetClass.Name}.{targetMethodName} with {postfixMethod.Name}");
            }
            else
            {
                ZortSkinChangerPlugin.Log.LogError($"Could not find original method {targetClass.Name}.{targetMethodName} for patching.");
            }
        }

        private static void MainMenuManager_Awake_Postfix() => ZortSkinChangerPlugin.TestModInstance.OnceMenu();
        private static void NetworkManager_StartHost_Postfix() => ZortSkinChangerPlugin.TestModInstance.OnceLobby();
        private static void NetworkManager_StartClient_Postfix() => ZortSkinChangerPlugin.TestModInstance.OnceLobby();

        // private static void SendChatMessage_Postfix(string __0, ref bool __result)
        // {
        //     ZortSkinChangerPlugin.Log.LogInfo($"Intercepted chat message: {__0}");
        // }

        private SkinnedMeshRenderer GetPlayerRenderer(PlayerController instance)
        {
            return Utils.GetPrivateVariable<SkinnedMeshRenderer>(instance, "normalRenderer");
        }

        public Transform GetBone(Transform rootBone, string name)
        {
            if (rootBone != null && rootBone.name == name)
            {
                return rootBone;
            }
            foreach (Transform item in rootBone)
            {
                Transform bone = GetBone(item, name);
                if (bone != null)
                {
                    return bone;
                }
            }
            return null;
        }

        private int GetPlayerIndex(PlayerController player)
        {
            return PlayerController.AllPlayers.IndexOf(player);
        }

        public override void OnGUI()
        {
            gui.OnGUI(this);
        }

        public override void OnLateStart()
        {
            // ChatSystem.OnChatMessageReceived += CheckChat; // Removed chat subscription
            // ZortSkinChangerPlugin.Log.LogInfo("Subscribed to ChatSystem.OnChatMessageReceived");
        }

        public void Init(string bundleName)
        {
            defaultMat = new Material(NetworkManager.singleton.playerPrefab.GetComponent<PlayerController>().GetPrivateVariable<SkinnedMeshRenderer>("normalRenderer").material);
            string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            assetBundle = AssetBundle.LoadFromFile(Path.Combine(directoryName, "skins", bundleName));

            // These costumes are now initialized here, after assetBundle is loaded
            // normal is already set in Awake()
            Riggable riggable = new Riggable(new Vector3(0f, 0.1374f, 0.1518f), new Vector3(60f, 60f, 60f), "mixamorig:Head", "Duck");
            dork = new Costume("Dork (Duck)", "dorkMat", riggable);
            costumes[1] = dork;
            Riggable riggable2 = new Riggable(new Vector3(0f, -1.72f, -0.03f), new Vector3(0.6f, 0.6f, 0.6f), "mixamorig:Head", "Leafs");
            PvZort = new Costume("PvZort", "porzMat", riggable2);
            costumes[2] = PvZort;
            Riggable riggable3 = new Riggable(new Vector3(0f, -1.8f, 0f), new Vector3(0.6f, 0.6f, 0f), "mixamorig:Head", "AMOGUS");
            susZort = new Costume("SUS Zort", "susMat", riggable3);
            costumes[3] = susZort;
            Riggable riggable4 = new Riggable(new Vector3(0f, -1.6291f, -0.1f), new Vector3(0.6f, 0.6f, 0.6f), "mixamorig:Head", "Gentlemen");
            Riggable riggable5 = new Riggable(new Vector3(0f, 3.118f, 0.0585f), Vector3.one, "parent", "Hat");
            Riggable riggable6 = new Riggable(new Vector3(0.0443f, -0.1497f, 0.557f), Vector3.one, "parent", "Bow Tie");
            Riggable riggable7 = new Riggable(new Vector3(-0.0472f, 1.9671f, 1.566f), Vector3.one, "parent", "Monocle");
            Riggable riggable8 = new Riggable(new Vector3(-0.0054f, 0.4108f, -0.6394f), Vector3.one, "parent", "Moustache");
            MultiRiggable multiRiggable = new MultiRiggable(new Riggable[4] { riggable5, riggable6, riggable7, riggable8 });
            mrZort = new Costume("Mr Zort", "MrZortMat", riggable4, multiRiggable);
            costumes[4] = mrZort;
        }

        public override void OnceMenu()
        {
            isReady = false;
        }

        public override void OnceLobby()
        {
            StartCoroutine(InvokeInCoroutine(3f, SetupCharacter));
        }

        public override void OnGameUpdate()
        {
            if (isReady)
            {
                currentRiggables[myPlayerIndex].SetActive(player.Anims.IsEmoting);
            }
        }

        public void ChangeCostume(int playerIndex, int costumeIndex)
        {
            Costume costume = costumes[costumeIndex];
            ZortSkinChangerPlugin.Log.LogInfo($"New Costume By Player {playerIndex} -> " + costume.name);
            Material val = ((costume.playerMat != null) ? assetBundle.LoadAsset<Material>(costume.playerMat) : defaultMat);
            SkinnedMeshRenderer val2 = GetPlayerRenderer(PlayerController.AllPlayers[playerIndex]);
            ((Renderer)val2).material.mainTexture = val.mainTexture;
            RemoveRiggables(playerIndex);
            PlaceRiggables(costume.riggable, val2, playerIndex);
            PlaceMultiRiggables(costume.multiRiggable, val2, playerIndex);
            if (costumedPlayers.ContainsKey(playerIndex))
            {
                costumedPlayers[playerIndex] = costumeIndex;
            }
            else
            {
                costumedPlayers.Add(playerIndex, costumeIndex);
            }
        }

        private void PlaceRiggables(Riggable riggable, SkinnedMeshRenderer playerRenderer, int pIndex)
        {
            if (riggable == null)
            {
                return;
            }
            Transform parent = ((riggable.rootBone != "parent") ? GetBone(playerRenderer.rootBone, riggable.rootBone) : playerRenderer.rootBone.parent);
            GameObject val = assetBundle.LoadAsset<GameObject>(riggable.riggableName);
            GameObject val2 = Instantiate(val);
            Renderer val3;
            if (val2.TryGetComponent<Renderer>(out val3))
            {
                val3.material.shader = ((Renderer)playerRenderer).material.shader;
                val3.material.color = new Color(val3.material.color.r, val3.material.color.g, val3.material.color.b, val3.material.color.a - 0.2f);
                for (int i = 0; i < val3.materials.Length; i++)
                {
                    Material val4 = val3.materials[i];
                    val4.shader = ((Renderer)playerRenderer).material.shader;
                    val4.color = new Color(val4.color.r, val4.color.g, val4.color.b, val4.color.a - 0.2f);
                }
            }
            val2.transform.parent = parent;
            val2.transform.localPosition = riggable.position;
            val2.transform.localRotation = val.transform.localRotation;
            val2.transform.localScale = riggable.scale;
            currentRiggables[pIndex] = val2;
            isReady = true;
        }

        private void PlaceMultiRiggables(MultiRiggable multiRiggable, SkinnedMeshRenderer playerRenderer, int pIndex)
        {
            if (multiRiggable == null)
            {
                return;
            }
            for (int i = 0; i < multiRiggable.riggables.Length; i++)
            {
                Riggable riggable = multiRiggable.riggables[i];
                GameObject gameObject = ((Component)currentRiggables[pIndex].transform.GetChild(i)).gameObject;
                Renderer component = gameObject.GetComponent<Renderer>();
                component.material.shader = ((Renderer)playerRenderer).material.shader;
                component.material.color = new Color(component.material.color.r, component.material.color.g, component.material.color.b, component.material.color.a - 0.2f);
                for (int j = 0; j < component.materials.Length; j++)
                {
                    Material val = component.materials[j];
                    val.shader = ((Renderer)playerRenderer).material.shader;
                    val.color = new Color(val.color.r, val.color.g, val.color.b, val.color.a - 0.2f);
                }
                gameObject.transform.localPosition = riggable.position;
            }
            isReady = true;
        }

        private void RemoveRiggables(int pIndex)
        {
            if (currentRiggables.Length >= 1 && currentRiggables[pIndex] != null)
            {
                Destroy(currentRiggables[pIndex]);
                currentRiggables[pIndex] = null;
                isReady = false;
            }
        }

        public void SendFakeChat(Costume costume)
        {
            int playerIndex = GetPlayerIndex(player);
            int num = Array.IndexOf(costumes, costume);
            string text = $"{playerIndex}|{num}";
            ChatSystem.SendChatMessage(text); 
            ZortSkinChangerPlugin.Log.LogInfo($"Sending fake chat: {text}");
            currentCostume = costume; 
        }

        public void SendFakeChat(int costumeIndex)
        {
            int playerIndex = GetPlayerIndex(player);
            string text = $"{playerIndex}|{costumeIndex}";
            ChatSystem.SendChatMessage(text); 
            ZortSkinChangerPlugin.Log.LogInfo($"Sending fake chat: {text}");
            currentCostume = costumes[costumeIndex]; 
        }

        public void SendSkinChange(Costume costume)
        {
            int playerIndex = GetPlayerIndex(player);
            int costumeIndex = Array.IndexOf(costumes, costume);
            CmdSendSkinChange(playerIndex, costumeIndex);
            currentCostume = costume; 
        }

        public void SendSkinChange(int costumeIndex)
        {
            int playerIndex = GetPlayerIndex(player);
            CmdSendSkinChange(playerIndex, costumeIndex);
            currentCostume = costumes[costumeIndex]; 
        }

        [Command(requiresAuthority = false)] // requiresAuthority = false allows clients to send this command without owning the object
        public void CmdSendSkinChange(int playerIndex, int costumeIndex)
        {
            // Server receives the command and then calls the TargetRpc on all clients
            // You might want to add some validation here on the server side
            ZortSkinChangerPlugin.Log.LogInfo($"Server received CmdSendSkinChange from player {playerIndex} for costume {costumeIndex}");
            TargetRpcReceiveSkinChange(playerIndex, costumeIndex);
        }

        [ClientRpc]
        public void TargetRpcReceiveSkinChange(int playerIndex, int costumeIndex)
        {
            ZortSkinChangerPlugin.Log.LogInfo($"Client received TargetRpcReceiveSkinChange for player {playerIndex} costume {costumeIndex}");
            ChangeCostume(playerIndex, costumeIndex);
        }

        // private void CheckChat(ChatMessageToClient msg) // Removed chat handling method
        // {
        //     string[] array = msg.message.Split('|');
        //     if (array.Length == 2)
        //     {
        //         int playerIndex = int.Parse(array[0]);
        //         int costumeIndex = int.Parse(array[1]);
        //         ChangeCostume(playerIndex, costumeIndex);
        //     }
        // }

        private void SetupCharacter()
        {
            ZortSkinChangerPlugin.Log.LogInfo("Setup");
            player = PlayerController.PlayerClient.Value;
            myPlayerIndex = GetPlayerIndex(player);
            Action<PlayerController> privateVariable = Utils.GetPrivateVariable<Action<PlayerController>>(PlayerController.PlayerClient.Value, "OnPlayerJoined");
            privateVariable = (Action<PlayerController>)Delegate.Combine(privateVariable, new Action<PlayerController>(RefreshFakeChat));
            Utils.SetPrivateVariable(PlayerController.PlayerClient.Value, "OnPlayerJoined", privateVariable); // Set the private variable back

            // Now that playerPrefab should be available, initialize asset-dependent costumes
            Init("materials");
        }

        private void RefreshCostumes()
        {
            foreach (KeyValuePair<int, int> costumedPlayer in costumedPlayers)
            {
                ChangeCostume(costumedPlayer.Key, costumedPlayer.Value);
            }
        }

        private void RefreshFakeChat(PlayerController p)
        {
            ZortSkinChangerPlugin.Log.LogInfo("Hossssssgeldin Cemcim");
            // When a new player joins, send your current skin to them.
            // This ensures new players see your correct skin.
            SendSkinChange(currentCostume);
        }

        private System.Collections.IEnumerator InvokeInCoroutine(float inSeconds, Action act)
        {
            yield return new WaitForSeconds(inSeconds);
            act();
        }
    }
}
