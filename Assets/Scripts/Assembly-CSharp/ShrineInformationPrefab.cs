using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using TMPro;
using UnityEngine;

public class ShrineInformationPrefab : MonoBehaviour
{
	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_values;

	private string debugName;

	private InteractablesStatus.InteractableStatusContainer container;

	public void Set(InteractablesStatus.InteractableStatusContainer container, string name)
	{
		debugName = name;
		this.container = container;
		t_name.text = name;
		Refresh();
	}

	public void Refresh()
	{
		if (!CanShow())
		{
			base.gameObject.SetActive(false);
			return;
		}
		base.gameObject.SetActive(true);
		SetValue(container.numUsed, container.numTotal);
	}

	public void SetValue(int current, int max)
	{
		t_values.text = $"{current} / {max}";
	}

	public bool CanShow()
	{
		bool flag = GameManager.Instance != null && GameManager.Instance.isCrypt;
		bool flag2 = debugName == InteractableChest.debugNameCrypt || debugName == InteractablePot.debugNameCrypt;
		if (!(flag2 && flag))
		{
			if (!flag2)
			{
				return !flag;
			}
			return false;
		}
		return true;
	}
}
