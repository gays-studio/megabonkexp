using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SelectionGroupToggleSingle : MonoBehaviour
{
	public Action<SelectionGroupToggleSingleButton> A_ButtonSelected;

	public int startIndex;

	public bool canSelectMultiple;

	public bool canSelectNothing;

	public bool selectDefaultOnAwake = true;

	private SelectionGroupToggleSingleButton lastButton;

	private List<SelectionGroupToggleSingleButton> buttons = new List<SelectionGroupToggleSingleButton>();

	private HashSet<SelectionGroupToggleSingleButton> registeredButtons = new HashSet<SelectionGroupToggleSingleButton>();

	public List<SelectionGroupToggleSingleButton> selectedButtons { get; private set; }

	private void Awake()
	{
		FindButtons();
		selectedButtons = new List<SelectionGroupToggleSingleButton>();
		if (!canSelectNothing && buttons.Count > 0 && selectDefaultOnAwake)
		{
			ForceSelect(startIndex);
		}
	}

	private void OnTransformChildrenChanged()
	{
		FindButtons();
	}

	public void FindButtons()
	{
		buttons = GetComponentsInChildren<SelectionGroupToggleSingleButton>().ToList();
		foreach (SelectionGroupToggleSingleButton b in buttons)
		{
			if (!registeredButtons.Contains(b))
			{
				registeredButtons.Add(b);
				b.GetComponent<Button>().onClick.AddListener(delegate
				{
					OnButtonSelect(b);
				});
				if (b != lastButton)
				{
					b.Deselect();
				}
			}
		}
	}

	private void SelectButton(SelectionGroupToggleSingleButton btn)
	{
		btn.Select();
		selectedButtons.Add(btn);
		lastButton = btn;
	}

	private void DeselectButton(SelectionGroupToggleSingleButton btn)
	{
		if (!(btn == null))
		{
			btn.Deselect();
			selectedButtons.Remove(btn);
		}
	}

	public void SetNone()
	{
		if (selectedButtons == null)
		{
			return;
		}
		foreach (SelectionGroupToggleSingleButton selectedButton in selectedButtons)
		{
			selectedButton.Deselect();
		}
		selectedButtons = new List<SelectionGroupToggleSingleButton>();
	}

	private void OnButtonSelect(SelectionGroupToggleSingleButton newBtn)
	{
		if (!newBtn.canSelect)
		{
			return;
		}
		if (canSelectMultiple)
		{
			if (newBtn.isSelected)
			{
				if (canSelectNothing || selectedButtons.Count > 1)
				{
					DeselectButton(newBtn);
				}
			}
			else
			{
				SelectButton(newBtn);
			}
		}
		else if (newBtn.isSelected)
		{
			if (canSelectNothing)
			{
				DeselectButton(newBtn);
			}
		}
		else
		{
			DeselectButton(lastButton);
			SelectButton(newBtn);
		}
		A_ButtonSelected?.Invoke(newBtn);
	}

	public SelectionGroupToggleSingleButton GetButton(int index)
	{
		if (index < 0 || index >= buttons.Count)
		{
			return null;
		}
		return buttons[index];
	}

	public void ForceSelect(int index)
	{
		OnButtonSelect(buttons[index]);
	}

	public int GetSelectedIndex()
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			if (lastButton == buttons[i])
			{
				return i;
			}
		}
		return 0;
	}
}
