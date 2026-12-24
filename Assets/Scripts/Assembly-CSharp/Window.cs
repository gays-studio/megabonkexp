using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using UnityEngine;

public class Window : MonoBehaviour
{
	protected MyButton savedBtn;

	public MyButton startBtn;

	public bool alwaysUseStartBtn;

	public float openDelay;

	public List<MyButton> allButtons;

	public HashSet<GameObject> allButtonsHashed;

	private bool isFocused;

	public static Action A_WindowOpenedFirstTime;

	private float lastHadButtonTime;

	protected void Awake()
	{
		ButtonManager.A_ButtonHover = (Action<MyButton>)Delegate.Combine(ButtonManager.A_ButtonHover, new Action<MyButton>(OnButtonHover));
	}

	protected void OnDestroy()
	{
		ButtonManager.A_ButtonHover = (Action<MyButton>)Delegate.Remove(ButtonManager.A_ButtonHover, new Action<MyButton>(OnButtonHover));
	}

	public void FindAllButtonsInWindow()
	{
		allButtons = GetComponentsInChildren<MyButton>(true).ToList();
		allButtonsHashed = new HashSet<GameObject>();
		foreach (MyButton allButton in allButtons)
		{
			allButtonsHashed.Add(allButton.gameObject);
		}
	}

	protected void Start()
	{
		FindAllButtonsInWindow();
		UiUtility.RebuildUi(base.transform);
		A_WindowOpenedFirstTime?.Invoke();
	}

	protected void OnEnable()
	{
		WindowManager.WindowOpened(this);
	}

	protected void OnDisable()
	{
		WindowManager.WindowClosed(this);
		CancelInvoke("DelayedButtonFocus");
	}

	public void Close()
	{
		if (base.gameObject != null)
		{
			base.gameObject.SetActive(false);
		}
	}

	private void OnButtonHover(MyButton btn)
	{
		if (allButtonsHashed.Contains(btn.gameObject))
		{
			savedBtn = btn;
		}
	}

	public void FocusWindow()
	{
		isFocused = true;
		if (allButtons == null)
		{
			FindAllButtonsInWindow();
		}
		foreach (MyButton allButton in allButtons)
		{
			allButton.SetFocus(true);
		}
		if (openDelay > 0f)
		{
			CancelInvoke("DelayedButtonFocus");
			Invoke("DelayedButtonFocus", openDelay);
		}
		else
		{
			Invoke("DelayedButtonFocus", 0f);
		}
	}

	private void DelayedButtonFocus()
	{
		if (savedBtn != null && !alwaysUseStartBtn)
		{
			ButtonManager.SetFirstButton(savedBtn);
			ButtonManager.ForceHoverButton(savedBtn);
		}
		else
		{
			ButtonManager.SetFirstButton(startBtn);
			ButtonManager.ForceHoverButton(startBtn);
		}
	}

	public void UnfocusWindow()
	{
		isFocused = false;
		if (allButtons == null)
		{
			FindAllButtonsInWindow();
		}
		foreach (MyButton allButton in allButtons)
		{
			allButton.SetFocus(false);
		}
	}

	protected void Update()
	{
		if (ButtonManager.GetCurrentButton() != null)
		{
			lastHadButtonTime = Time.time;
			return;
		}
		if (!isFocused || Time.time - lastHadButtonTime < 0.5f || (!(Mathf.Abs(MyInputManager.GetAxis(MyInputManager.UIHorizontal)) > 0.1f) && !(Mathf.Abs(MyInputManager.GetAxis(MyInputManager.UIVertical)) > 0.1f) && !MyInputManager.GetButtonDown(MyInputManager.UISubmit) && !MyInputManager.GetButtonDown(MyInputManager.UICancel)) || (ButtonManager.GetCurrentButton() != null && allButtonsHashed.Contains(ButtonManager.GetCurrentButton().gameObject)))
		{
			return;
		}
		if (startBtn != null && startBtn.gameObject.activeInHierarchy)
		{
			ButtonManager.ForceHoverButton(startBtn);
			return;
		}
		for (int i = 0; i < allButtons.Count; i++)
		{
			if (allButtons[i] != null && allButtons[i].gameObject.activeInHierarchy)
			{
				ButtonManager.ForceHoverButton(allButtons[i]);
			}
		}
	}

	public Window()
	{
		allButtonsHashed = new HashSet<GameObject>();
	}
}
