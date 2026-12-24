using UnityEngine;
using UnityEngine.UI;

public class BackEscape : MonoBehaviour
{
	public new bool enabled;

	private void Update()
	{
		if (!KeyListener.Instance.IsListening() && enabled && MyInputManager.GetButtonDown(MyInputManager.UICancel))
		{
			Button component = GetComponent<Button>();
			if (component.enabled && component.interactable)
			{
				component.onClick.Invoke();
			}
		}
	}

	public BackEscape()
	{
		enabled = true;
	}
}
