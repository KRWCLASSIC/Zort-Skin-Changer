using System;
using UnityEngine;

namespace ZortSkinChanger;

public class SCGUI
{
	private Rect windowRect = new Rect(100f, 100f, (float)(Screen.width - 200), (float)(Screen.height - 200));

	private TestMod mod;

	private GUIStyle windowStyle;

	private bool openWindow = false;

	public void Init(TestMod modRef)
	{
		mod = modRef;
		if (windowStyle == null)
		{
			windowStyle = new GUIStyle(GUI.skin.window);
			windowStyle.onActive.background = windowStyle.onNormal.background;
			windowStyle.active.background = windowStyle.normal.background;
			windowStyle.hover.background = windowStyle.normal.background;
			windowStyle.onHover.background = windowStyle.normal.background;
		}
	}

	public void OnGUI(TestMod modRef)
	{
		Init(modRef);
		if (Event.current.type == EventType.KeyUp && Event.current.keyCode == KeyCode.F1) // Changed from F12 (283) to F1 (282)
		{
			openWindow = !openWindow;
		}
		if (openWindow)
		{
			windowRect = GUILayout.Window(0, windowRect, new GUI.WindowFunction(DrawWindow), "Skin Changer GUI", windowStyle, Array.Empty<GUILayoutOption>());
		}
	}

	private void DrawWindow(int windowID)
	{
		GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
		int num = Mathf.FloorToInt(((Rect)windowRect).width / 120f);
		int num2 = 0;
		for (int i = 0; i < mod.costumes.Length; i++)
		{
			if (mod.costumes[i] == null)
			{
				continue; // Skip if costume is not yet initialized
			}
			if (i % num == 0)
			{
				if (num2 > 0)
				{
					GUILayout.EndHorizontal();
				}
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				num2++;
			}
			string name = mod.costumes[i].name;
			if (GUILayout.Button(name, new GUILayoutOption[2]
			{
				GUILayout.Width(120f),
				GUILayout.Height(30f)
			}))
			{
				mod.SendSkinChange(i);
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUI.DragWindow(windowRect);
	}
}
