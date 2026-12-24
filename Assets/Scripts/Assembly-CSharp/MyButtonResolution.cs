using System.Reflection;
using Assets.Scripts.Settings___Saves.SaveFiles;
using TMPro;
using UnityEngine;

public class MyButtonResolution : MyButton
{
	public TextMeshProUGUI t_resolution;

	public GameObject selected;

	private int value;

	private new void Awake()
	{
		base.Awake();
		CurrentSettings.A_ResolutionChanged += OnResolutionChanged;
	}

	private void OnDestroy()
	{
		CurrentSettings.A_ResolutionChanged -= OnResolutionChanged;
	}

	public void SetResolution(Resolution resolution, bool isSelected, int value)
	{
		this.value = value;
		t_resolution.text = $"{resolution.width}x{resolution.height}";
		selected.SetActive(isSelected);
	}

	public void ClickButton()
	{
		FieldInfo field = typeof(CFVideoSettings).GetField("resolution");
		CurrentSettings.Instance.BetterUpdateCfSettings(field.Name, value, SaveManager.Instance.config.cfVideoSettings);
	}

	public void Select()
	{
		selected.gameObject.SetActive(value: true);
	}

	public void Deselect()
	{
		selected.gameObject.SetActive(value: false);
	}

	private void OnResolutionChanged(int resIndex)
	{
		if (value == resIndex)
		{
			Select();
		}
		else
		{
			Deselect();
		}
	}

	public override void StartHover()
	{
	}

	public override void StopHover()
	{
	}

	protected override void OnClick()
	{
	}
}
