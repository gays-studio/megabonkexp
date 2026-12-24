using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts._Data;
using UnityEngine;

public class CharacterDisplay : MonoBehaviour
{
	public PlayerRenderer playerRenderer;

	public LayerMask layerMask;

	private CharacterData currentCharacter;

	public Material lockedMaterial;

	private bool usingNonOwnedSkin;

	private void Start()
	{
		MyButtonCharacter.A_Select += OnCharacterSelected;
		SkinContainer.A_Hover += OnSkinSelected;
		SkinContainer.A_HoverMouse += OnSkinSelected;
		SkinSelection.A_ForceSkinDisplay += OnSkinSelected;
		MapSelectionUi.A_MapSelectionEnabled += OnMapSelectionEnabled;
		HatSelection.A_HatChanged += OnHatChanged;
		HatSelection.A_HatHover += OnHatHover;
	}

	private void OnCharacterSelected(CharacterData characterData)
	{
		if (characterData == null || currentCharacter == characterData)
		{
			return;
		}
		if (characterData == null || !characterData.isEnabled)
		{
			characterData = null;
		}
		currentCharacter = characterData;
		playerRenderer.SetCharacter(characterData, null, Vector3.zero);
		playerRenderer.SetIdle();
		playerRenderer.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		if (!MyAchievements.IsUnlocked(characterData, out _))
		{
			playerRenderer.SetMaterial(lockedMaterial);
		}
		Transform[] componentsInChildren = playerRenderer.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
		}
	}

	private void OnCharacterSelected(MyButtonCharacter btn)
	{
		OnCharacterSelected(btn.characterData);
	}

	private void OnSkinSelected(SkinContainer skinContainer)
	{
		if (MyAchievements.IsUnlocked(skinContainer.skin, out _))
		{
			usingNonOwnedSkin = !MyAchievements.IsPurchased(skinContainer.skin);
			playerRenderer.SetSkin(skinContainer.skin);
		}
	}

	private void OnMapSelectionEnabled()
	{
		if (!usingNonOwnedSkin)
		{
			return;
		}
		foreach (SkinData skin in DataManager.Instance.GetSkins(currentCharacter.eCharacter))
		{
			if (skin.skinType == ESkinType.Default)
			{
				playerRenderer.SetSkin(skin);
			}
		}
	}

	private void OnHatChanged()
	{
		playerRenderer.SetHat(DataManager.Instance.GetHat(SaveManager.Instance.config.preferences.GetCharacterHat(currentCharacter.eCharacter)));
	}

	private void OnHatHover(HatData hatData)
	{
		playerRenderer.SetHat(hatData);
	}

	private void OnDestroy()
	{
		MyButtonCharacter.A_Select -= OnCharacterSelected;
		SkinContainer.A_Hover -= OnSkinSelected;
		SkinContainer.A_HoverMouse -= OnSkinSelected;
		SkinSelection.A_ForceSkinDisplay -= OnSkinSelected;
		MapSelectionUi.A_MapSelectionEnabled -= OnMapSelectionEnabled;
		HatSelection.A_HatChanged -= OnHatChanged;
		HatSelection.A_HatHover -= OnHatHover;
	}
}
