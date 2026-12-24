using UnityEngine;

public class MenuAlerts : MonoBehaviour
{
	public GameObject alertUnlocks;

	public GameObject alertQuests;

	public GameObject alertShop;

	private void Awake()
	{
		SaveManager.A_SavesLoaded += Refresh;
	}

	private void OnDestroy()
	{
		SaveManager.A_SavesLoaded -= Refresh;
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void Refresh()
	{
		if (!(SaveManager.Instance == null))
		{
			alertUnlocks.SetActive(SaveManager.Instance.progression.newUnlockables.Count > 0 || !SaveManager.Instance.progression.menuMeta.hasVisitedUnlocks);
			alertQuests.SetActive(SaveManager.Instance.progression.HasUnclaimedQuests() || !SaveManager.Instance.progression.menuMeta.hasVisitedQuests);
			alertShop.SetActive(SaveManager.Instance.progression.newShopItems.Count > 0 || !SaveManager.Instance.progression.menuMeta.hasVisitedShop);
		}
	}
}
