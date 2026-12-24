using System;
using System.Collections.Generic;
using Assets.Scripts._Data.Hats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class HatSelection : MonoBehaviour
{
	public HatSelectionPopupWindow hatSelectionPopupWindow;

	public Texture noHatTexture;

	public LocalizedString localizedNoHat;

	public ButtonTextWrapper textWrapper;

	public TextSizer textSizer;

	private static int index = -1;

	public TextMeshProUGUI t_hatName;

	public RawImage i_hatIcon;

	private List<HatData> availableHats;

	private ECharacter character;

	public HatData selectedHatData;

	public static Action A_HatChanged;

	public static Action<HatData> A_HatHover;

	private void Awake()
	{
		MyButtonCharacter.A_Select = (Action<MyButtonCharacter>)Delegate.Combine(MyButtonCharacter.A_Select, new Action<MyButtonCharacter>(OnSelectCharacter));
	}

	private void OnDestroy()
	{
		MyButtonCharacter.A_Select = (Action<MyButtonCharacter>)Delegate.Remove(MyButtonCharacter.A_Select, new Action<MyButtonCharacter>(OnSelectCharacter));
	}

	private void OnEnable()
	{
		CheckInit(true);
		hatSelectionPopupWindow.RefreshHatButtons(availableHats, selectedHatData);
	}

	private void CheckInit(bool force)
	{
		if (availableHats != null && !force)
		{
			return;
		}
		availableHats = new List<HatData>();
		availableHats.Add(null);
		foreach (HatData unsortedHat in DataManager.Instance.unsortedHats)
		{
			if (MyAchievements.IsPurchased(unsortedHat))
			{
				availableHats.Add(unsortedHat);
			}
		}
		availableHats.Sort();
	}

	public void HoverHat(HatData hatData)
	{
		A_HatHover?.Invoke(hatData);
	}

	public void SelectHat(HatData hatData)
	{
		EHat hat = EHat.None;
		CheckInit(false);
		selectedHatData = hatData;
		if (selectedHatData != null)
		{
			hat = selectedHatData.eHat;
		}
		SaveManager.Instance.config.preferences.SetCharacterHat(character, hat);
		hatSelectionPopupWindow.FindStartButton(selectedHatData);
		UpdateHatText();
		A_HatChanged?.Invoke();
	}

	private void UpdateHatText()
	{
		CheckInit(false);
		if (selectedHatData != null)
		{
			t_hatName.text = selectedHatData.GetName() ?? "";
			i_hatIcon.texture = selectedHatData.icon;
		}
		else
		{
			t_hatName.text = localizedNoHat.GetLocalizedString() ?? "";
			i_hatIcon.texture = noHatTexture;
		}
		textSizer.Recalculate();
		textSizer.Refresh();
		textWrapper.Refresh();
	}

	private void OnSelectCharacter(MyButtonCharacter characterButton)
	{
		CheckInit(false);
		character = characterButton.characterData.eCharacter;
		EHat characterHat = SaveManager.Instance.config.preferences.GetCharacterHat(character);
		selectedHatData = DataManager.Instance.GetHat(characterHat);
		hatSelectionPopupWindow.FindStartButton(selectedHatData);
		UpdateHatText();
	}

	private int NumSongs()
	{
		return availableHats.Count;
	}
}
