using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZortSkinChanger
{
    public abstract class BaseMod : MonoBehaviour
    {
        public virtual void OnApplicationStart()
        {
            OnStart();
        }

        public virtual void OnApplicationLateStart()
        {
            OnLateStart();
        }

        public virtual void OnStart()
        {
        }

        public virtual void OnLateStart()
        {
        }

        public virtual void OnMenu()
        {
        }

        public virtual void OnLobby()
        {
        }

        public virtual void OnGame()
        {
        }

        public virtual void OnGameUpdate()
        {
        }

        public virtual void OnGUI()
        {
        }

        public virtual void OnceMenu()
        {
        }

        public virtual void OnceLobby()
        {
        }

        public virtual void OnceGame()
        {
        }

        public virtual void Awake()
        {
        }

        public virtual void Update()
        {
            OnGameUpdate();
            Scene activeScene = SceneManager.GetActiveScene();

            if (activeScene.name == "MainMenu") // Placeholder
            {
                OnMenu();
            }
            else if (activeScene.name == "InGame") // Placeholder
            {
                OnLobby();
            }
            else // Placeholder for game scene
            {
                OnGame();
            }
        }

        public new void Destroy(UnityEngine.Object obj, float t = 0f)
        {
            UnityEngine.Object.Destroy(obj, t);
        }

        public new void DestroyImmediate(UnityEngine.Object obj)
        {
            UnityEngine.Object.DestroyImmediate(obj);
        }

        public GameObject Instantiate(GameObject obj)
        {
            return UnityEngine.Object.Instantiate<GameObject>(obj);
        }
    }
}
