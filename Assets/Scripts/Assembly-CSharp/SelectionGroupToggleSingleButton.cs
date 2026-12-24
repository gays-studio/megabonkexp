using UnityEngine;

public class SelectionGroupToggleSingleButton : MyButton
{
	public GameObject[] enableOnSelect;

	public GameObject unselectableOverlay;

	public bool canSelect { get; set; } = true;

	public bool isSelected { get; private set; } = true;

	public void Select()
	{
		isSelected = true;
		GameObject[] array = enableOnSelect;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
		}
	}

	public void Deselect()
	{
		isSelected = false;
		GameObject[] array = enableOnSelect;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
	}

	public override void StartHover()
	{
		isHovering = true;
	}

	public override void StopHover()
	{
		isHovering = false;
	}

	protected override void OnClick()
	{
	}

	public void CanSelect(bool b)
	{
		canSelect = b;
		if (unselectableOverlay != null)
		{
			unselectableOverlay.SetActive(!b);
		}
	}
}
