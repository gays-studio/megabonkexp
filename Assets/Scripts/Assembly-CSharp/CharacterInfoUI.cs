using System;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop.Rank;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Inventory__Items__Pickups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterInfoUI : MonoBehaviour
{
	public CharacterMenu characterMenu;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_weaponName;

	public TextMeshProUGUI t_weaponDesc;

	public TextMeshProUGUI t_passiveName;

	public TextMeshProUGUI t_passiveDesc;

	public RawImage i_weapon;

	public RawImage i_passive;

	public SkinSelection skinSelection;

	public RequirementsContainer reqContainer;

	[Header("Ranks and runs")]
	public TextMeshProUGUI t_rank;

	public TextMeshProUGUI t_runs;

	public RawImage i_rankFrame;

	public RawImage i_rankIcon;

	public RawImage progressBar;

	public RawImage i_character;

	public RawImage i_runs;

	public GameObject star;

	private void Awake()
	{
		MyButtonCharacter.A_Select = (Action<MyButtonCharacter>)Delegate.Combine(MyButtonCharacter.A_Select, new Action<MyButtonCharacter>(OnCharacterSelected));
	}

	private void OnDestroy()
	{
		MyButtonCharacter.A_Select = (Action<MyButtonCharacter>)Delegate.Remove(MyButtonCharacter.A_Select, new Action<MyButtonCharacter>(OnCharacterSelected));
	}

	private void OnCharacterSelected(MyButtonCharacter btn)
	{
		CharacterData characterData = btn.characterData;
		if (!MyAchievements.IsUnlocked(characterData, out string _))
		{
			reqContainer.gameObject.SetActive(value: true);
			t_description.gameObject.SetActive(value: false);
			i_runs.enabled = false;
			reqContainer.Set(characterData);
			t_name.text = characterData.GetName();
			t_weaponName.text = "???";
			t_weaponDesc.text = "???";
			t_passiveName.text = "???";
			t_passiveDesc.text = "???";
			i_weapon.texture = IconManager.Instance.questionMark;
			i_passive.texture = IconManager.Instance.questionMark;
			skinSelection.SetNotUnlocked();
			i_character.texture = IconManager.Instance.questionMark;
			t_rank.text = "";
			t_runs.text = "";
			i_rankFrame.color = Color.clear;
			i_rankIcon.color = Color.clear;
			progressBar.transform.parent.gameObject.SetActive(value: false);
			if (characterData.IsBlackedOutInCharacterSelectionScreen())
			{
				t_name.text = "??";
				reqContainer.gameObject.SetActive(value: false);
			}
		}
		else if (MyAchievements.IsUnlocked(characterData, out string _))
		{
			if (MyAchievements.IsPurchased(characterData))
			{
				reqContainer.gameObject.SetActive(value: false);
				t_description.gameObject.SetActive(value: true);
			}
			else
			{
				reqContainer.gameObject.SetActive(value: true);
				t_description.gameObject.SetActive(value: false);
				reqContainer.Set(characterData);
			}
			t_name.text = characterData.GetName();
			t_description.text = characterData.GetDescription();
			i_character.texture = characterData.GetIcon();
			t_weaponName.text = characterData.weapon.GetName();
			t_weaponDesc.text = characterData.weapon.GetDescription();
			i_weapon.texture = characterData.weapon.GetIcon();
			i_runs.enabled = true;
			if (characterData.passive == null)
			{
				t_passiveName.text = "None";
				t_passiveDesc.text = "None";
				i_passive.gameObject.SetActive(value: false);
			}
			else
			{
				t_passiveName.text = characterData.passive.GetName();
				t_passiveDesc.text = characterData.passive.GetDescription();
				i_passive.texture = characterData.passive.icon;
				i_passive.gameObject.SetActive(value: true);
			}
			skinSelection.SetCharacter(btn);
			progressBar.transform.parent.gameObject.SetActive(value: true);
			int xp = SaveManager.Instance.progression.GetCharacterProgression(characterData.eCharacter).xp;
			int displayRank = characterData.GetDisplayRank();
			int numRuns = SaveManager.Instance.progression.GetCharacterProgression(characterData.eCharacter).numRuns;
			Ranks.GetRankTextures(displayRank, out Texture frame, out Texture rankIcon, out Color rankColor, out Color frameColor);
			t_rank.text = $"{LocalizationUtility.GetLocalizedString("Other", "RANK", "Rank", useEnglishDefaultIfAvailable: false)} {displayRank}";
			t_runs.text = $"{numRuns} {LocalizationUtility.GetLocalizedString("Other", "RUNS", "Runs", useEnglishDefaultIfAvailable: false)}";
			i_rankFrame.texture = frame;
			i_rankIcon.texture = rankIcon;
			i_rankFrame.color = frameColor;
			i_rankIcon.color = rankColor;
			progressBar.transform.localScale = new Vector3(XpUtility.CurrentLevelProgress(xp), 1f, 1f);
		}
		star.SetActive(SaveManager.Instance.progression.GetCharacterProgression(characterData.eCharacter).HasStar());
		characterMenu.FindAllButtonsInWindow();
	}
}
