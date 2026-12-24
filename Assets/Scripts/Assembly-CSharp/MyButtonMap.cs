using System;
using Assets.Scripts.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonMap : MyButton
{
	public GameObject hoverOverlay;

	public TextMeshProUGUI t_name;

	public RawImage i_icon;

	public MapData mapData;

	public static Action<MyButtonMap> A_Confirm;

	public static Action<MyButtonMap> A_Select;

	public void SetMap(MapData data)
	{
		mapData = data;
		if (data == null)
		{
			t_name.text = "???";
			i_icon.texture = IconManager.Instance.questionMark;
		}
		else
		{
			t_name.text = mapData.GetName();
			i_icon.texture = mapData.mapIconBig;
		}
	}

	public override void StartHover()
	{
		isHovering = true;
		hoverOverlay.SetActive(value: true);
		A_Select?.Invoke(this);
	}

	public override void StopHover()
	{
		isHovering = false;
		hoverOverlay.SetActive(value: false);
	}

	protected override void OnClick()
	{
	}

	private new void Update()
	{
		base.Update();
		if (isHovering && MyInputManager.GetButtonDown(MyInputManager.UISubmit))
		{
			A_Confirm?.Invoke(this);
		}
	}
}
