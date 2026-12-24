using System.Collections.Generic;
using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Menu.Windows;
using TMPro;
using UnityEngine;

public class EncounterUi : BaseEncounterWindow
{
	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_description;

	public GameObject b_generic;

	private List<EncounterButton> genericButtons = new List<EncounterButton>();

	private List<EncounterButton> rarityButtons = new List<EncounterButton>();

	public GameObject particles;

	public TabsExplicitNavigation tabsExplicitNavigation;

	private EncounterOffer[] offers;

	private float openedAtTime;

	private int rebuildAfterFrames = -1;

	private bool needRebuild;

	public override void Open(EEncounter encounterType)
	{
		openedAtTime = Time.time;
		base.gameObject.SetActive(value: true);
		particles.gameObject.SetActive(value: true);
		EncounterData encounter = DataManager.Instance.GetEncounter(encounterType);
		offers = encounter.GetOffers();
		t_name.text = encounter.GetName();
		t_description.text = encounter.GetDescription();
		List<EncounterButton> list = genericButtons;
		if (encounter.HasRarity())
		{
			list = rarityButtons;
		}
		if (list.Count <= 0)
		{
			list.Add(b_generic.GetComponent<EncounterButton>());
			list[0].Init(this, 0);
		}
		HideButtons();
		for (int i = 0; i < offers.Length + 1; i++)
		{
			if (i >= list.Count)
			{
				EncounterButton component = UnityEngine.Object.Instantiate(b_generic, b_generic.transform.parent).GetComponent<EncounterButton>();
				component.Init(this, i);
				list.Add(component);
			}
			list[i].gameObject.SetActive(value: true);
			if (i <= offers.Length - 1)
			{
				list[i].SetOffer(offers[i], encounter.HasRarity());
			}
			else
			{
				list[i].SetDeclineOffer(offers.Length);
			}
		}
		tabsExplicitNavigation.Refresh();
		rebuildAfterFrames = 3;
	}

	private void Update()
	{
		KeyboardInput();
	}

	private void KeyboardInput()
	{
		if (Time.time < openedAtTime + 0.15f)
		{
			return;
		}
		int num = -1;
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			num = 0;
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			num = 1;
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			num = 2;
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			num = 3;
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			num = 4;
		}
		if (num != -1 && num < offers.Length)
		{
			ChooseOffer(num);
		}
	}

	private void LateUpdate()
	{
		if (rebuildAfterFrames >= 0)
		{
			rebuildAfterFrames--;
			if (rebuildAfterFrames == 0)
			{
				UiUtility.RebuildUi(base.transform);
				ButtonManager.Refresh();
			}
		}
	}

	private void HideButtons()
	{
		foreach (EncounterButton genericButton in genericButtons)
		{
			genericButton.gameObject.SetActive(value: false);
		}
		foreach (EncounterButton rarityButton in rarityButtons)
		{
			rarityButton.gameObject.SetActive(value: false);
		}
	}

	public override void OnClose()
	{
		base.gameObject.SetActive(value: false);
		particles.gameObject.SetActive(value: false);
	}

	public override void ChooseOffer(int index)
	{
		if (index < offers.Length)
		{
			offers[index].ApplyEffects();
		}
		UiManager.Instance.encounterWindows.RewardFinished();
	}
}
