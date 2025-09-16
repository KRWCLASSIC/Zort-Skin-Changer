using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace ZortSkinChanger
{
    public static class Utils
    {
        public static void TestLog()
        {
            ZortSkinChangerPlugin.Log.LogInfo("test");
        }

        public static T LoadAssetBundle<T>(AssetBundle assetBundle, string modelName, string meshName = null) where T : UnityEngine.Object
        {
            if ((UnityEngine.Object)assetBundle == (UnityEngine.Object)null)
            {
                ZortSkinChangerPlugin.Log.LogError("Error: AssetBundle is null.");
                return default(T);
            }
            GameObject val = assetBundle.LoadAsset<GameObject>(modelName);
            if ((UnityEngine.Object)val == (UnityEngine.Object)null)
            {
                ZortSkinChangerPlugin.Log.LogError("Error: Model '" + modelName + "' could not be loaded from AssetBundle.");
                return default(T);
            }
            Transform val2 = val.transform.Find(meshName);
            if ((UnityEngine.Object)val2 == (UnityEngine.Object)null)
            {
                ZortSkinChangerPlugin.Log.LogError("Error: Mesh '" + meshName + "' could not be found inside model '" + modelName + "'.");
                return default(T);
            }
            T component = val2.GetComponent<T>();
            if (component != null)
            {
                return component;
            }
            ZortSkinChangerPlugin.Log.LogError("Error: Component of type '" + typeof(T).Name + "' not found on '" + meshName + "'.");
            return default(T);
        }

        public static T GetPrivateVariable<T>(this object instance, string name)
        {
            if (instance == null)
            {
                ZortSkinChangerPlugin.Log.LogError($"GetPrivateVariable: Instance is null when trying to get field {name}");
                return default(T);
            }
            Type type = instance.GetType();
            FieldInfo field = type.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
            if (field == null)
            {
                ZortSkinChangerPlugin.Log.LogError($"GetPrivateVariable: Field {name} not found in type {type.Name}");
                return default(T);
            }
            object value = field.GetValue(instance);
            if (value is T val)
            {
                return val;
            }
            ZortSkinChangerPlugin.Log.LogWarning($"GetPrivateVariable: Value for field {name} is not of type {typeof(T).Name} (Actual type: {value?.GetType().Name ?? "null"})");
            return default(T);
        }

        public static void SetPrivateVariable<T>(object instance, string name, T value)
        {
            if (instance == null)
            {
                ZortSkinChangerPlugin.Log.LogError($"SetPrivateVariable: Instance is null when trying to set field {name}");
                return;
            }
            Type type = instance.GetType();
            FieldInfo field = type.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
            if (field == null)
            {
                ZortSkinChangerPlugin.Log.LogError($"SetPrivateVariable: Field {name} not found in type {type.Name}");
                return;
            }
            ZortSkinChangerPlugin.Log.LogInfo($"SetPrivateVariable: Setting field {name}. Old Value : {field.GetValue(instance)}");
            field.SetValue(instance, value);
            ZortSkinChangerPlugin.Log.LogInfo($"SetPrivateVariable: Set field {name}. New Value : {field.GetValue(instance)}");
        }

        public static void InvokePrivateVoid(object instance, string methodName, params object[] parameters)
        {
            if (instance == null)
            {
                ZortSkinChangerPlugin.Log.LogError($"InvokePrivateVoid: Instance is null when trying to invoke method {methodName}");
                return;
            }
            MethodInfo method = instance.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (method == null)
            {
                ZortSkinChangerPlugin.Log.LogError($"InvokePrivateVoid: Method {methodName} not found in type {instance.GetType().Name}");
                return;
            }
            method.Invoke(instance, parameters);
        }
    }
}
