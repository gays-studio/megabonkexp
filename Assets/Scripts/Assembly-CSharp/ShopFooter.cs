using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using TMPro;
using UnityEngine;

public class ShopFooter : MonoBehaviour
{
	public TextMeshProUGUI t_title;

	public TextMeshProUGUI t_description;

	public ShopContainer shopContainer;

	public RequirementsContainer requirementsContainer;

	public GameObject buy;

	public GameObject refund;

	public void Set(ShopContainer shopContainerClicked)
	{
		if (!(shopContainerClicked == null) && !(shopContainerClicked.data == null))
		{
			bool flag = MyAchievements.IsUnlocked(shopContainerClicked.data, out var _);
			t_description.gameObject.SetActive(flag);
			requirementsContainer.gameObject.SetActive(!flag);
			buy.SetActive(flag);
			refund.SetActive(flag);
			t_title.text = shopContainerClicked.data.GetName();
			if (flag)
			{
				SetUnlocked(shopContainerClicked.data);
			}
			else
			{
				SetLocked(shopContainerClicked.data);
			}
		}
	}

	private void SetLocked(ShopItemData shopItem)
	{
		shopContainer.Set(shopItem);
		requirementsContainer.Set(shopItem);
	}

	private void SetUnlocked(ShopItemData shopItem)
	{
		shopContainer.Set(shopItem);
		t_description.text = shopItem.GetDescription();
	}
}
