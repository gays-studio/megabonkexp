using Assets.Scripts.Managers;
using UnityEngine;

public class ControllerShoulderTabs : MonoBehaviour
{
	public ButtonNavigationSelectionOnly tabs;

	public Window parentWindow;

	private void Start()
	{
		if (parentWindow == null)
		{
			parentWindow = GetComponentInParent<Window>();
		}
	}

	private void Update()
	{
		if (parentWindow == null || WindowManager.activeWindow != parentWindow || (KeyListener.Instance != null && KeyListener.Instance.IsListening()))
		{
			return;
		}
		if (MyInputManager.GetButtonDown(MyInputManager.UIShoulderLeft))
		{
			ShoulderNav(-1);
		}
		else if (MyInputManager.GetButtonDown(MyInputManager.UIShoulderRight))
		{
			ShoulderNav(1);
		}
	}

	private void ShoulderNav(int dir)
	{
		int current = tabs.current;
		if ((dir >= 0 || current > 0) && (dir <= 0 || current < tabs.GetNumButtons() - 1))
		{
			tabs.ButtonPressed(tabs.current + dir);
			ButtonManager.ForceHoverButton(tabs.GetSelectedButton().GetComponent<MyButton>());
		}
	}
}
