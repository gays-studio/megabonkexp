using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

public static class WindowManager
{
	public static List<Window> openWindows = new List<Window>();

	public static Window activeWindow;

	public static Action<Window> A_WindowOpened;

	public static void Update()
	{
		if (activeWindow != null && !Cursor.visible && Input.mousePositionDelta.magnitude > 0.1f)
		{
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
		}
	}

	public static void CloseAll()
	{
		foreach (Window item in openWindows.ToList())
		{
			if (!(item == null) && !(item.gameObject == null))
			{
				item.Close();
			}
		}
		openWindows.Clear();
		RefreshCursor();
	}

	public static void WindowOpened(Window newWindow)
	{
		if (activeWindow != null)
		{
			activeWindow.UnfocusWindow();
		}
		newWindow.FocusWindow();
		activeWindow = newWindow;
		openWindows.Add(newWindow);
		RefreshCursor();
		A_WindowOpened?.Invoke(newWindow);
	}

	public static void WindowClosed(Window closedWindow)
	{
		openWindows.Remove(closedWindow);
		if (openWindows.Count > 0)
		{
			activeWindow = openWindows[openWindows.Count - 1];
			activeWindow.FocusWindow();
		}
		else
		{
			activeWindow = null;
			AlwaysUi.Instance?.selectionArrow?.Hide();
			EventSystem.current?.SetSelectedGameObject(null);
			ButtonManager.SetNull();
		}
		RefreshCursor();
	}

	public static void RefreshCursor()
	{
		if (activeWindow != null && !MyInputManager.IsUsingController())
		{
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
		}
		else
		{
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
		}
	}

	public static bool HasOpenWindow()
	{
		return openWindows.Count > 0;
	}

	public static int GetNumOpenWindows()
	{
		return openWindows.Count;
	}

	public static void OnGUI()
	{
		for (int i = 0; i < openWindows.Count; i++)
		{
			GUI.color = ((openWindows[i] == activeWindow) ? Color.green : Color.white);
			GUI.Box(new Rect(10f, (float)i * 30f + 10f, 200f, 30f), openWindows[i].name);
		}
		GUI.color = Color.white;
	}
}
