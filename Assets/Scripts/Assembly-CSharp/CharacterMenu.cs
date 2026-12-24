using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using UnityEngine;
using UnityEngine.UI;

public class CharacterMenu : Window
{
	public BackEscape windowBackEscape;

	public static ECharacter selectedCharacter = ECharacter.Amog;

	public Transform characterGridParent;

	public GameObject characterPrefabUi;

	public MyButton b_confirm;

	public MyButton b_purchase;

	public MyButton b_back;

	public MyButton b_hatPrev;

	private List<MyButtonCharacter> characterButtons;

	public SkinSelection skinSelection;

	public GameObject hatSelection;

	public MyButton b_hats;

	private MyButtonCharacter selectedButton;

	public MainMenu mainMenu;

	public UnlocksUi shopUi;

	public new void FocusWindow()
	{
		TryInit();
		base.FocusWindow();
	}

	private new void Awake()
	{
		base.Awake();
		TryInit();
	}

	private new void OnEnable()
	{
		base.OnEnable();
		if (selectedButton != null)
		{
			selectedButton.StartHover();
		}
		bool active = false;
		foreach (HatData unsortedHat in DataManager.Instance.unsortedHats)
		{
			if (MyAchievements.IsPurchased(unsortedHat))
			{
				active = true;
				break;
			}
		}
		hatSelection.SetActive(active);
	}

	private void TryInit()
	{
		if (characterButtons != null)
		{
			return;
		}
		characterButtons = new List<MyButtonCharacter>();
		characterButtons.Add(characterPrefabUi.GetComponent<MyButtonCharacter>());
		List<CharacterData> list = DataManager.Instance.unsortedCharacterData.ToList();
		list.Sort();
		int num = 0;
		foreach (CharacterData item in list)
		{
			if (num >= characterButtons.Count)
			{
				MyButtonCharacter component = UnityEngine.Object.Instantiate(characterPrefabUi, characterGridParent).GetComponent<MyButtonCharacter>();
				characterButtons.Add(component);
			}
			CharacterData characterData = DataManager.Instance.GetCharacterData(item.eCharacter);
			characterButtons[num].SetCharacter(characterData);
			num++;
		}
		for (int i = 0; i < MyAchievements.fakeCharacters; i++)
		{
			MyButtonCharacter component2 = UnityEngine.Object.Instantiate(characterPrefabUi, characterGridParent).GetComponent<MyButtonCharacter>();
			characterButtons.Add(component2);
			component2.SetCharacter(null);
		}
		FindAllButtonsInWindow();
		SetupButtonNavigation();
		foreach (MyButtonCharacter characterButton in characterButtons)
		{
			if (characterButton.characterData.eCharacter == SaveManager.Instance.config.preferences.selectedCharacter)
			{
				startBtn = characterButton;
				break;
			}
		}
		MyButtonCharacter.A_Select += OnSelectCharacter;
		MyButtonCharacter.A_Confirm += OnConfirmCharacter;
	}

	private void SetupButtonNavigation()
	{
		for (int i = 0; i < characterButtons.Count; i++)
		{
			Navigation navigation = new Navigation
			{
				mode = Navigation.Mode.Explicit
			};
			if (i - 4 >= 0)
			{
				navigation.selectOnUp = characterButtons[i - 4].GetButton();
			}
			if (i + 4 < characterButtons.Count)
			{
				navigation.selectOnDown = characterButtons[i + 4].GetButton();
			}
			if (i % 4 != 0)
			{
				navigation.selectOnLeft = characterButtons[i - 1].GetButton();
			}
			if (i % 4 != 3 && i + 1 < characterButtons.Count)
			{
				navigation.selectOnRight = characterButtons[i + 1].GetButton();
			}
			if (i < 4)
			{
				navigation.selectOnUp = b_back.GetButton();
			}
			characterButtons[i].GetButton().navigation = navigation;
		}
	}

	private void OnSelectCharacter(MyButtonCharacter characterButton)
	{
		Navigation navigation = b_confirm.GetButton().navigation;
		navigation.selectOnLeft = characterButton.GetButton();
		navigation.selectOnDown = b_hats.GetButton();
		b_confirm.GetButton().navigation = navigation;
		windowBackEscape.enabled = true;
		selectedButton = characterButton;
		b_purchase.gameObject.SetActive(value: false);
		b_confirm.gameObject.SetActive(value: true);
		if (MyAchievements.IsUnlocked(characterButton.characterData, out var _))
		{
			if (MyAchievements.IsPurchased(characterButton.characterData))
			{
				b_confirm.SetInteractable(interactable: true);
			}
			else
			{
				b_purchase.gameObject.SetActive(value: true);
				b_confirm.gameObject.SetActive(value: false);
			}
			selectedCharacter = characterButton.characterData.eCharacter;
		}
		else
		{
			b_confirm.SetInteractable(interactable: false);
		}
		SaveManager.Instance.config.preferences.selectedCharacter = selectedCharacter;
	}

	private void DisableNavigationStatWindow()
	{
		Navigation navigation = b_confirm.GetButton().navigation;
		navigation.mode = Navigation.Mode.None;
		b_confirm.GetButton().navigation = navigation;
		skinSelection.DisableNavigation();
	}

	private void EnableNavigationStatWindow()
	{
		Navigation navigation = b_confirm.GetButton().navigation;
		navigation.mode = Navigation.Mode.Explicit;
		navigation.selectOnLeft = selectedButton.GetButton();
		navigation.selectOnDown = b_hatPrev.GetButton();
		b_confirm.GetButton().navigation = navigation;
		skinSelection.EnableNavigation(selectedButton.GetButton());
	}

	private void OnConfirmCharacter(MyButtonCharacter characterButton)
	{
		if (!characterButton.canUseCharacter)
		{
			AlwaysUi.Instance.UiTextPopup.SetText(characterButton.cantUseCharacterReason, characterButton.transform.position, Color.red);
			return;
		}
		if (b_purchase.gameObject.activeInHierarchy)
		{
			ButtonManager.ForceHoverButton(b_purchase);
		}
		else
		{
			ButtonManager.ForceHoverButton(b_confirm);
		}
		characterButton.StartHover();
		windowBackEscape.enabled = false;
		selectedButton = characterButton;
	}

	public void BuyCharacter()
	{
		mainMenu.GoToUnlocks();
		shopUi.FocusCharacterPurchase(selectedButton.characterData);
	}

	private new void Update()
	{
		if (MyInputManager.GetButtonDown(MyInputManager.UICancel) && !windowBackEscape.enabled)
		{
			ButtonManager.ForceHoverButton(selectedButton);
		}
	}

	private new void OnDisable()
	{
		base.OnDisable();
		savedBtn = selectedButton;
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		MyButtonCharacter.A_Select -= OnSelectCharacter;
		MyButtonCharacter.A_Confirm -= OnConfirmCharacter;
	}
}
