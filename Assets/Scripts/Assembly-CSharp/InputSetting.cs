using UnityEngine;

public class InputSetting : BetterSetting
{
	public KeyDisplay[] keyDisplays;

	private int listenSlot;

	private new void Awake()
	{
		base.Awake();
		CurrentSettings.A_ControllerTypeChanged += OnControllerChange;
	}

	private new void OnDestroy()
	{
		CurrentSettings.A_ControllerTypeChanged -= OnControllerChange;
	}

	private void OnControllerChange(EControllerType controllerType)
	{
		ShowValue();
	}

	public override void ControllerInputDir(int dir, float multiplier)
	{
	}

	protected override void ShowValue()
	{
		int[] array = (int[])_settingValue;
		for (int i = 0; i < array.Length && i < keyDisplays.Length; i++)
		{
			keyDisplays[i].SetKey((KeyCode)array[i]);
		}
	}

	public void StartListening(int slot)
	{
		listenSlot = slot;
	}

	public void SetKey(int keyCode)
	{
		((int[])_settingValue)[listenSlot] = keyCode;
		SaveValue();
		ShowValue();
	}
}
